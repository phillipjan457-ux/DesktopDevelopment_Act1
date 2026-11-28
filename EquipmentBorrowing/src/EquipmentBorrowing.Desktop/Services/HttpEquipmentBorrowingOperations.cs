using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using EquipmentBorrowing.Application;
using EquipmentBorrowing.Application.Interfaces;
using EquipmentBorrowing.Application.Services;
using EquipmentBorrowing.Domain;

namespace EquipmentBorrowing.Desktop.Services;

internal sealed class HttpEquipmentBorrowingOperations(HttpClient client) : IEquipmentBorrowingOperations
{
    private sealed record StudentDto(Guid Id, string StudentNumber, string FullName, string? Contact, bool IsEligible);
    private sealed record EquipmentDto(Guid Id, string EquipmentCode, string Name, string? Description, bool IsAvailable);
    private sealed record LoanDto(string Id, Guid StudentId, Guid EquipmentId, DateOnly BorrowedDate,
        DateOnly ExpectedReturnDate, DateOnly? ReturnedDate, string Status, string StudentNumber,
        string StudentName, string EquipmentCode, string EquipmentName);
    private sealed record CheckoutDto(LoanDto[] Borrowings);
    private sealed record ErrorDto(string Message);

    private async Task<T> Send<T>(HttpMethod method, string route, object? body, CancellationToken token)
    {
        using var request = new HttpRequestMessage(method, route);
        if (body is not null) request.Content = JsonContent.Create(body);
        bool mutation = method != HttpMethod.Get;
        try
        {
            using var response = await client.SendAsync(request, token);
            if (!response.IsSuccessStatusCode)
            {
                if ((int)response.StatusCode >= 500)
                    throw new ApiFailure(mutation
                        ? "The API returned a server error. Refresh to verify the outcome before retrying."
                        : "The API returned a server error. Try refreshing later.");
                var error = await response.Content.ReadFromJsonAsync<ErrorDto>(cancellationToken: token);
                throw new ApiFailure(error?.Message ?? $"The API rejected the request ({(int)response.StatusCode}).");
            }
            return await response.Content.ReadFromJsonAsync<T>(cancellationToken: token)
                ?? throw new ApiFailure("The API returned an empty response.");
        }
        catch (HttpRequestException)
        {
            throw new ApiFailure(mutation
                ? "No API response. Refresh to verify the outcome before retrying."
                : "Could not connect to the API. Check that it is running.");
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested)
        {
            throw new ApiFailure(mutation
                ? "The API request timed out. Refresh to verify the outcome before retrying."
                : "The API request timed out.");
        }
    }

    private Task<T> Get<T>(string route, CancellationToken token) => Send<T>(HttpMethod.Get, route, null, token);
    private static string Id(string value) => Uri.EscapeDataString(value);
    private static Student Map(StudentDto s) => new()
    {
        PublicId = s.Id, StudentId = s.StudentNumber, Name = s.FullName, Contact = s.Contact, IsAuthorized = s.IsEligible
    };
    private static Equipment Map(EquipmentDto e)
    {
        var item = new Equipment { PublicId = e.Id, EquipmentId = e.EquipmentCode, Name = e.Name, Description = e.Description };
        if (!e.IsAvailable) item.MarkAsBorrowed();
        return item;
    }
    private static Borrowing Map(LoanDto b) => new()
    {
        BorrowId = b.Id, StudentId = b.StudentNumber, EquipmentId = b.EquipmentCode,
        Student = new Student { PublicId = b.StudentId, StudentId = b.StudentNumber, Name = b.StudentName },
        Equipment = new Equipment { PublicId = b.EquipmentId, EquipmentId = b.EquipmentCode, Name = b.EquipmentName },
        BorrowDate = b.BorrowedDate.ToDateTime(TimeOnly.MinValue),
        ReturnDate = b.ExpectedReturnDate.ToDateTime(TimeOnly.MinValue),
        ReturnedAt = b.ReturnedDate?.ToDateTime(TimeOnly.MinValue),
        Status = Enum.Parse<BorrowingStatus>(b.Status)
    };

    public async Task<IEnumerable<Student>> GetStudentsAsync(CancellationToken cancellationToken = default) =>
        (await Get<StudentDto[]>("students", cancellationToken)).Select(Map).ToArray();
    public async Task<IEnumerable<Equipment>> GetEquipmentAsync(CancellationToken cancellationToken = default) =>
        (await Get<EquipmentDto[]>("equipment?available=true", cancellationToken)).Select(Map).ToArray();
    public async Task<IEnumerable<Equipment>> GetAllEquipmentAsync(CancellationToken cancellationToken = default) =>
        (await Get<EquipmentDto[]>("equipment", cancellationToken)).Select(Map).ToArray();
    private async Task<IEnumerable<Borrowing>> Loans(string route, CancellationToken token) =>
        (await Get<LoanDto[]>(route, token)).Select(Map).ToArray();
    public Task<IEnumerable<Borrowing>> GetAllBorrowingsAsync(CancellationToken cancellationToken = default) =>
        Loans("borrowings", cancellationToken);
    public Task<IEnumerable<Borrowing>> GetActiveBorrowingsAsync(CancellationToken cancellationToken = default) =>
        Loans("borrowings?status=Active", cancellationToken);
    public Task<IEnumerable<Borrowing>> GetStudentBorrowingHistoryAsync(string studentId, CancellationToken cancellationToken = default) =>
        Loans($"students/{Id(studentId)}/borrowings", cancellationToken);
    public Task<IEnumerable<Borrowing>> GetEquipmentBorrowingHistoryAsync(string equipmentId, CancellationToken cancellationToken = default) =>
        Loans($"equipment/{Id(equipmentId)}/borrowings", cancellationToken);

    public async Task<BorrowResult> BorrowAsync(string studentId, string equipmentId, CancellationToken cancellationToken = default)
    {
        var loan = await Send<LoanDto>(HttpMethod.Post, "borrowings", new
        {
            studentId, equipmentId, expectedReturnDate = DateOnly.FromDateTime(DateTime.Today.AddDays(14))
        }, cancellationToken);
        return new() { IsSuccess = true, Borrowing = Map(loan), Message = "Equipment borrowed successfully." };
    }
    public async Task<MultiCheckoutResult> CheckoutMultipleAsync(string studentId, IReadOnlyCollection<string> equipmentIds,
        DateOnly expectedReturnDate, CancellationToken cancellationToken = default)
    {
        var result = await Send<CheckoutDto>(HttpMethod.Post, "checkout-requests",
            new { studentId, equipmentIds, expectedReturnDate }, cancellationToken);
        return new() { IsSuccess = true, Borrowings = result.Borrowings.Select(Map).ToArray(), Message = "Checkout completed." };
    }
    public async Task<ReturnResult> ReturnAsync(string borrowId, CancellationToken cancellationToken = default)
    {
        var loan = await Send<LoanDto>(HttpMethod.Post, $"borrowings/{Id(borrowId)}/return",
            new Dictionary<string, object>(), cancellationToken);
        return new() { IsSuccess = true, Borrowing = Map(loan), Message = "Equipment returned successfully." };
    }
    public async Task<StudentRegistrationResult> RegisterStudentAsync(string studentId, string name, string? contact,
        CancellationToken cancellationToken = default)
    {
        var result = await Send<StudentDto>(HttpMethod.Post, "students", new { studentNumber = studentId, fullName = name, contact }, cancellationToken);
        return new() { IsSuccess = true, Student = Map(result), Message = "Student registered." };
    }
    public async Task<EquipmentRegistrationResult> RegisterEquipmentAsync(string equipmentId, string name, string? description,
        CancellationToken cancellationToken = default)
    {
        var result = await Send<EquipmentDto>(HttpMethod.Post, "equipment", new { equipmentCode = equipmentId, name, description }, cancellationToken);
        return new() { IsSuccess = true, Equipment = Map(result), Message = "Equipment registered." };
    }
    public async Task<EquipmentUpdateResult> UpdateEquipmentAsync(string equipmentId, string newEquipmentId, string name,
        string? description, CancellationToken cancellationToken = default)
    {
        await Send<EquipmentDto>(HttpMethod.Put, $"equipment/{Id(equipmentId)}",
            new { equipmentCode = newEquipmentId, name, description }, cancellationToken);
        return new() { IsSuccess = true, Message = "Equipment updated." };
    }
    public async Task<StudentUpdateResult> UpdateStudentAsync(string studentId, string newStudentId, string name,
        string? program, string? contact, bool isAuthorized, CancellationToken cancellationToken = default)
    {
        var route = $"students/{Id(studentId)}";
        var updated = await Send<StudentDto>(HttpMethod.Put, route,
            new { studentNumber = newStudentId, fullName = name, contact }, cancellationToken);
        if (updated.IsEligible != isAuthorized)
        {
            try
            {
                await Send<StudentDto>(HttpMethod.Patch, $"{route}/eligibility", new { isEligible = isAuthorized }, cancellationToken);
            }
            catch (ApiFailure ex)
            {
                throw new ApiFailure($"Student profile saved. Eligibility update: {ex.Message}");
            }
        }
        return new() { IsSuccess = true, Message = "Student updated." };
    }
}

internal sealed class ApiFailure(string message) : Exception(message);
