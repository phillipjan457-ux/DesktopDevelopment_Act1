using System.Text.Json.Serialization;
using EquipmentBorrowing.Application.Services;
using Npgsql;
using EquipmentBorrowing.Domain;
using EquipmentBorrowing.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquipmentBorrowing.Api.Controllers;

public sealed record ApiError(string Code, string Message);
public sealed record EquipmentResponse(Guid Id, string EquipmentCode, string Name, string? Description, bool IsAvailable);
public sealed record StudentResponse(Guid Id, string StudentNumber, string FullName, string? Contact, bool IsEligible);

[ApiController]
[Route("api/v1")]
[Produces("application/json")]
[ProducesResponseType<ApiError>(500)]
public sealed class CatalogController(EquipmentBorrowingDbContext db) : ControllerBase
{
    [HttpGet("equipment")]
    [ProducesResponseType<EquipmentResponse[]>(200)]
    [ProducesResponseType<ApiError>(400)]
    public async Task<ActionResult<EquipmentResponse[]>> ListEquipment(
        [FromQuery] bool? available, CancellationToken cancellationToken)
    {
        var query = db.Equipment.AsNoTracking();
        if (available.HasValue)
            query = query.Where(item => item.IsActivelyBorrowed != available.Value);

        var items = await query.OrderBy(item => item.Name).ThenBy(item => item.EquipmentId)
            .ToListAsync(cancellationToken);
        return items.Select(ToResponse).ToArray();
    }

    [HttpGet("equipment/{id}", Name = "GetEquipment")]
    [ProducesResponseType<EquipmentResponse>(200)]
    [ProducesResponseType<ApiError>(404)]
    public async Task<ActionResult<EquipmentResponse>> GetEquipment(string id, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(id, out var publicId))
            return NotFound(new ApiError("equipment_not_found", "Equipment was not found."));

        var item = await db.Equipment.AsNoTracking()
            .SingleOrDefaultAsync(item => item.PublicId == publicId, cancellationToken);
        return item is null
            ? NotFound(new ApiError("equipment_not_found", "Equipment was not found."))
            : ToResponse(item);
    }

    [HttpGet("students")]
    [ProducesResponseType<StudentResponse[]>(200)]
    [ProducesResponseType<ApiError>(400)]
    public async Task<ActionResult<StudentResponse[]>> ListStudents(
        [FromQuery] string? search, CancellationToken cancellationToken)
    {
        if (Request.Query["search"].Count > 1)
            return BadRequest(new ApiError("invalid_query", "Provide only one search value."));

        var query = db.Students.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(student => student.Name.ToLower().Contains(term)
                || student.StudentId.ToLower().Contains(term));
        }

        var students = await query.OrderBy(student => student.Name).ThenBy(student => student.StudentId)
            .ToListAsync(cancellationToken);
        return students.Select(ToResponse).ToArray();
    }

    [HttpGet("students/{id}", Name = "GetStudent")]
    [ProducesResponseType<StudentResponse>(200)]
    [ProducesResponseType<ApiError>(404)]
    public async Task<ActionResult<StudentResponse>> GetStudent(string id, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(id, out var publicId))
            return NotFound(new ApiError("student_not_found", "Student was not found."));

        var student = await db.Students.AsNoTracking()
            .SingleOrDefaultAsync(student => student.PublicId == publicId, cancellationToken);
        return student is null
            ? NotFound(new ApiError("student_not_found", "Student was not found."))
            : ToResponse(student);
    }

    [HttpPost("students")]
    [ProducesResponseType<StudentResponse>(201)]
    [ProducesResponseType<ApiError>(400)]
    [ProducesResponseType<ApiError>(409)]
    public async Task<ActionResult<StudentResponse>> CreateStudent(StudentWrite request,
        [FromServices] RegisterStudentService service, CancellationToken token)
    {
        if (Blank(request.StudentNumber, request.FullName)) return InvalidFields();
        try
        {
            var result = await service.RegisterAsync(request.StudentNumber, request.FullName, request.Contact, token);
            if (!result.IsSuccess) return Duplicate(result.Message);
            var student = ToResponse(result.Student!);
            return CreatedAtRoute("GetStudent", new { id = student.Id }, student);
        }
        catch (DbUpdateException ex) when (UniqueViolation(ex))
        {
            return Duplicate("That student number is already in use.");
        }
    }

    [HttpPut("students/{id}")]
    [ProducesResponseType<StudentResponse>(200)]
    [ProducesResponseType<ApiError>(400)]
    [ProducesResponseType<ApiError>(404)]
    [ProducesResponseType<ApiError>(409)]
    public async Task<ActionResult<StudentResponse>> UpdateStudent(string id, StudentWrite request,
        [FromServices] UpdateStudentService service, CancellationToken token)
    {
        if (Blank(request.StudentNumber, request.FullName)) return InvalidFields();
        var current = Guid.TryParse(id, out var publicId)
            ? await db.Students.AsNoTracking().SingleOrDefaultAsync(s => s.PublicId == publicId, token)
            : null;
        if (current is null) return MissingStudent();
        try
        {
            var result = await service.UpdateAsync(current.StudentId, request.StudentNumber,
                request.FullName, current.Program, request.Contact, current.IsAuthorized, token);
            if (!result.IsSuccess)
                return await db.Students.AsNoTracking().AnyAsync(s => s.PublicId == publicId, token)
                    ? Duplicate(result.Message) : MissingStudent();
            return await GetStudent(id, token);
        }
        catch (DbUpdateException ex) when (UniqueViolation(ex))
        {
            return Duplicate("That student number is already in use.");
        }
    }

    [HttpPatch("students/{id}/eligibility")]
    [ProducesResponseType<StudentResponse>(200)]
    [ProducesResponseType<ApiError>(400)]
    [ProducesResponseType<ApiError>(404)]
    public async Task<ActionResult<StudentResponse>> SetEligibility(string id, EligibilityWrite request,
        CancellationToken token)
    {
        if (!Guid.TryParse(id, out var publicId)) return MissingStudent();
        await db.Students.Where(s => s.PublicId == publicId && s.IsAuthorized != request.IsEligible)
            .ExecuteUpdateAsync(setters => setters.SetProperty(s => s.IsAuthorized, request.IsEligible), token);
        return await GetStudent(id, token);
    }

    [HttpPost("equipment")]
    [ProducesResponseType<EquipmentResponse>(201)]
    [ProducesResponseType<ApiError>(400)]
    [ProducesResponseType<ApiError>(409)]
    public async Task<ActionResult<EquipmentResponse>> CreateEquipment(EquipmentWrite request,
        [FromServices] RegisterEquipmentService service, CancellationToken token)
    {
        if (Blank(request.EquipmentCode, request.Name)) return InvalidFields();
        try
        {
            var result = await service.RegisterAsync(request.EquipmentCode, request.Name, request.Description, token);
            if (!result.IsSuccess) return Duplicate(result.Message);
            var item = ToResponse(result.Equipment!);
            return CreatedAtRoute("GetEquipment", new { id = item.Id }, item);
        }
        catch (DbUpdateException ex) when (UniqueViolation(ex))
        {
            return Duplicate("That equipment code is already in use.");
        }
    }

    [HttpPut("equipment/{id}")]
    [ProducesResponseType<EquipmentResponse>(200)]
    [ProducesResponseType<ApiError>(400)]
    [ProducesResponseType<ApiError>(404)]
    [ProducesResponseType<ApiError>(409)]
    public async Task<ActionResult<EquipmentResponse>> UpdateEquipment(string id, EquipmentWrite request,
        [FromServices] UpdateEquipmentService service, CancellationToken token)
    {
        if (Blank(request.EquipmentCode, request.Name)) return InvalidFields();
        var current = Guid.TryParse(id, out var publicId)
            ? await db.Equipment.AsNoTracking().SingleOrDefaultAsync(e => e.PublicId == publicId, token)
            : null;
        if (current is null) return MissingEquipment();
        try
        {
            var result = await service.UpdateAsync(current.EquipmentId, request.EquipmentCode,
                request.Name, request.Description, token);
            if (!result.IsSuccess)
                return await db.Equipment.AsNoTracking().AnyAsync(e => e.PublicId == publicId, token)
                    ? Duplicate(result.Message) : MissingEquipment();
            return await GetEquipment(id, token);
        }
        catch (DbUpdateException ex) when (UniqueViolation(ex))
        {
            return Duplicate("That equipment code is already in use.");
        }
    }

    private static bool Blank(string first, string second) =>
        string.IsNullOrWhiteSpace(first) || string.IsNullOrWhiteSpace(second);

    private static bool UniqueViolation(DbUpdateException exception) =>
        exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };

    private BadRequestObjectResult InvalidFields() =>
        BadRequest(new ApiError("invalid_request", "The identifier and name are required."));

    private ConflictObjectResult Duplicate(string message) =>
        Conflict(new ApiError("duplicate_identifier", message));

    private NotFoundObjectResult MissingStudent() =>
        NotFound(new ApiError("student_not_found", "Student was not found."));

    private NotFoundObjectResult MissingEquipment() =>
        NotFound(new ApiError("equipment_not_found", "Equipment was not found."));

    private static EquipmentResponse ToResponse(Equipment item) =>
        new(item.PublicId, item.EquipmentId, item.Name, item.Description, !item.IsActivelyBorrowed);

    private static StudentResponse ToResponse(Student student) =>
        new(student.PublicId, student.StudentId, student.Name, student.Contact, student.IsAuthorized);
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record StudentWrite(string StudentNumber, string FullName, string? Contact);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record EquipmentWrite(string EquipmentCode, string Name, string? Description);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record EligibilityWrite([property: JsonRequired] bool IsEligible);
