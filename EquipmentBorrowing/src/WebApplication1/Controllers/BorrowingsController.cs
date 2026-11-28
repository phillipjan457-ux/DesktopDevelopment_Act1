using System.Text.Json.Serialization;
using EquipmentBorrowing.Application.Interfaces;
using EquipmentBorrowing.Application.Services;
using Npgsql;
using EquipmentBorrowing.Domain;
using EquipmentBorrowing.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquipmentBorrowing.Api.Controllers;

public sealed record BorrowingResponse(string Id, Guid StudentId, Guid EquipmentId,
    DateOnly BorrowedDate, DateOnly ExpectedReturnDate, DateOnly? ReturnedDate, string Status,
    string StudentNumber, string StudentName, string EquipmentCode, string EquipmentName);

[ApiController]
[Route("api/v1")]
[Produces("application/json")]
[ProducesResponseType<ApiError>(500)]
public sealed class BorrowingsController(EquipmentBorrowingDbContext db) : ControllerBase
{
    [HttpGet("borrowings/{id}", Name = "GetBorrowing")]
    [ProducesResponseType<BorrowingResponse>(200)]
    [ProducesResponseType<ApiError>(404)]
    public async Task<ActionResult<BorrowingResponse>> GetBorrowing(string id, CancellationToken token)
    {
        var borrowing = await Query().SingleOrDefaultAsync(b => b.BorrowId == id, token);
        return borrowing is null ? Missing("borrowing", "Borrowing record") : ToResponse(borrowing);
    }

    [HttpGet("borrowings")]
    [ProducesResponseType<BorrowingResponse[]>(200)]
    [ProducesResponseType<ApiError>(400)]
    public async Task<ActionResult<BorrowingResponse[]>> ListBorrowings(CancellationToken token,
        string? search = null, string status = "All", string sort = "borrowedDate", string direction = "asc")
    {
        if (status is not ("All" or "Active" or "Returned") ||
            sort is not ("borrowedDate" or "expectedReturnDate") ||
            direction is not ("asc" or "desc") ||
            new[] { "search", "status", "sort", "direction" }.Any(key => Request.Query[key].Count > 1))
            return BadRequest(new ApiError("invalid_query", "Check the search, status, sort and direction filters."));

        var query = Query();
        if (status != "All")
        {
            var filter = status == "Active" ? BorrowingStatus.Active : BorrowingStatus.Returned;
            query = query.Where(b => b.Status == filter);
        }
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(b => b.Student.Name.ToLower().Contains(term)
                || b.StudentId.ToLower().Contains(term)
                || b.Equipment.Name.ToLower().Contains(term));
        }

        var ordered = (sort, direction) switch
        {
            ("expectedReturnDate", "asc") => query.OrderBy(b => b.ReturnDate),
            ("expectedReturnDate", _) => query.OrderByDescending(b => b.ReturnDate),
            (_, "desc") => query.OrderByDescending(b => b.BorrowDate),
            _ => query.OrderBy(b => b.BorrowDate)
        };
        return await Read(ordered, token);
    }

    [HttpGet("students/{id}/borrowings")]
    [ProducesResponseType<BorrowingResponse[]>(200)]
    [ProducesResponseType<ApiError>(404)]
    public async Task<ActionResult<BorrowingResponse[]>> StudentHistory(string id, CancellationToken token)
    {
        if (!Guid.TryParse(id, out var publicId) ||
            !await db.Students.AnyAsync(s => s.PublicId == publicId, token))
            return Missing("student", "Student");

        return await Read(Query().Where(b => b.Student.PublicId == publicId).OrderBy(b => b.BorrowDate), token);
    }

    [HttpGet("equipment/{id}/borrowings")]
    [ProducesResponseType<BorrowingResponse[]>(200)]
    [ProducesResponseType<ApiError>(404)]
    public async Task<ActionResult<BorrowingResponse[]>> EquipmentHistory(string id, CancellationToken token)
    {
        if (!Guid.TryParse(id, out var publicId) ||
            !await db.Equipment.AnyAsync(e => e.PublicId == publicId, token))
            return Missing("equipment", "Equipment");

        return await Read(Query().Where(b => b.Equipment.PublicId == publicId).OrderBy(b => b.BorrowDate), token);
    }

    [HttpPost("borrowings")]
    [ProducesResponseType<BorrowingResponse>(201)]
    [ProducesResponseType<ApiError>(400)]
    [ProducesResponseType<ApiError>(404)]
    [ProducesResponseType<ApiError>(409)]
    public async Task<IActionResult> Borrow(BorrowWrite request, [FromServices] CheckoutEquipmentService service,
        CancellationToken token) =>
        await Checkout(request.StudentId, [request.EquipmentId], request.ExpectedReturnDate, false, service, token);

    [HttpPost("checkout-requests")]
    [ProducesResponseType<CheckoutResponse>(201)]
    [ProducesResponseType<ApiError>(400)]
    [ProducesResponseType<ApiError>(404)]
    [ProducesResponseType<ApiError>(409)]
    public async Task<IActionResult> CheckoutMultiple(CheckoutWrite request,
        [FromServices] CheckoutEquipmentService service, CancellationToken token) =>
        await Checkout(request.StudentId, request.EquipmentIds, request.ExpectedReturnDate, true, service, token);

    [HttpPost("borrowings/{id}/return")]
    [ProducesResponseType<BorrowingResponse>(200)]
    [ProducesResponseType<ApiError>(400)]
    [ProducesResponseType<ApiError>(404)]
    [ProducesResponseType<ApiError>(409)]
    public async Task<IActionResult> Return(string id, ReturnWrite request,
        [FromServices] ReturnEquipmentService service, [FromServices] IUnitOfWork unitOfWork,
        CancellationToken token)
    {
        EquipmentBorrowing.Application.ReturnResult? result = null;
        try
        {
            await unitOfWork.ExecuteInTransactionAsync(async ct =>
                result = await service.ReturnEquipmentAsync(id, ct), token);
        }
        catch (Exception ex) when (IsWriteConflict(ex))
        {
            return WriteConflict();
        }

        if (result!.IsSuccess) return Ok(ToResponse(result.Borrowing!));
        return await db.Borrowings.AnyAsync(b => b.BorrowId == id, token)
            ? Conflict(new ApiError("return_conflict", result.Message ?? "The return could not be completed."))
            : Missing("borrowing", "Borrowing record");
    }

    private async Task<IActionResult> Checkout(Guid studentId, Guid[]? equipmentIds, DateOnly expectedReturnDate,
        bool multiple, CheckoutEquipmentService service, CancellationToken token)
    {
        if (studentId == Guid.Empty || equipmentIds is null ||
            equipmentIds.Length < (multiple ? 2 : 1) || equipmentIds.Contains(Guid.Empty) ||
            equipmentIds.Distinct().Count() != equipmentIds.Length ||
            expectedReturnDate <= DateOnly.FromDateTime(DateTime.Now))
            return BadRequest(new ApiError("invalid_request", "Provide valid, distinct IDs and a future return date. Multi-item checkout needs at least two items."));

        var studentNumber = await db.Students.Where(s => s.PublicId == studentId)
            .Select(s => s.StudentId).SingleOrDefaultAsync(token);
        if (studentNumber is null) return Missing("student", "Student");

        var items = await db.Equipment.Where(e => equipmentIds.Contains(e.PublicId))
            .Select(e => new { e.PublicId, e.EquipmentId }).ToDictionaryAsync(e => e.PublicId, e => e.EquipmentId, token);
        if (items.Count != equipmentIds.Length) return Missing("equipment", "Equipment");

        var equipmentCodes = equipmentIds.Select(id => items[id]).ToArray();
        MultiCheckoutResult result;
        try
        {
            result = multiple
                ? await service.CheckoutAsync(studentNumber, equipmentCodes, expectedReturnDate, token)
                : await service.BorrowSingleAsync(studentNumber, equipmentCodes[0], expectedReturnDate, token);
        }
        catch (Exception ex) when (IsWriteConflict(ex))
        {
            return WriteConflict();
        }

        if (!result.IsSuccess)
            return Conflict(new ApiError("checkout_conflict", result.Message));

        var borrowings = result.Borrowings.Select(ToResponse).ToArray();
        return multiple
            ? StatusCode(201, new CheckoutResponse(borrowings))
            : CreatedAtRoute("GetBorrowing", new { id = borrowings[0].Id }, borrowings[0]);
    }

    private ConflictObjectResult WriteConflict() =>
        Conflict(new ApiError("write_conflict", "The data changed during this operation. Refresh and try again."));

    private static bool IsWriteConflict(Exception error) =>
        (error is DbUpdateException ? error.InnerException : error) is PostgresException
        { SqlState: PostgresErrorCodes.SerializationFailure or PostgresErrorCodes.UniqueViolation };

    private IQueryable<Borrowing> Query() =>
        db.Borrowings.AsNoTracking().Include(b => b.Student).Include(b => b.Equipment);

    private static async Task<BorrowingResponse[]> Read(IOrderedQueryable<Borrowing> query, CancellationToken token) =>
        (await query.ThenBy(b => b.BorrowId).ToListAsync(token)).Select(ToResponse).ToArray();

    private NotFoundObjectResult Missing(string code, string subject) =>
        NotFound(new ApiError(code + "_not_found", subject + " was not found."));

    private static BorrowingResponse ToResponse(Borrowing b) =>
        new(b.BorrowId, b.Student.PublicId, b.Equipment.PublicId,
            DateOnly.FromDateTime(b.BorrowDate.ToLocalTime()), DateOnly.FromDateTime(b.ReturnDate),
            b.ReturnedAt is { } returned ? DateOnly.FromDateTime(returned.ToLocalTime()) : null,
            b.Status.ToString(), b.StudentId, b.Student.Name, b.EquipmentId, b.Equipment.Name);
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record BorrowWrite(Guid StudentId, Guid EquipmentId, DateOnly ExpectedReturnDate);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CheckoutWrite(Guid StudentId, Guid[] EquipmentIds, DateOnly ExpectedReturnDate);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ReturnWrite;

public sealed record CheckoutResponse(BorrowingResponse[] Borrowings);
