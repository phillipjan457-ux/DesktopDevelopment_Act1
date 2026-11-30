using System.Net;
using System.Net.Http.Json;
using EquipmentBorrowing.Api.Controllers;

namespace EquipmentBorrowing.Tests;

public sealed class Lab6BorrowingReadTests
{
    private const string Borrowings = "/api/v1/borrowings";

    [Fact]
    public async Task U04_ActiveBorrowingsContainOnlyTheThreeActiveLoans()
    {
        await using var scenario = await Lab6Scenario.StartAsync();
        var expected = await ExpectedLoansAsync(scenario);
        var before = await scenario.BorrowingStateAsync();

        Assert.Equal(new[] { expected.E1, expected.E4, expected.E5 },
            await scenario.GetJsonAsync<BorrowingResponse[]>(Borrowings + "?status=Active"));
        Assert.Equal(before, await scenario.BorrowingStateAsync());
    }

    [Fact]
    public async Task U07_StudentHistoryReturnsRelatedLoansEmptyAndMissing()
    {
        await using var scenario = await Lab6Scenario.StartAsync();
        var expected = await ExpectedLoansAsync(scenario);
        var before = await scenario.BorrowingStateAsync();
        var dani = await StudentAsync(scenario, "ST-400");
        var ada = await StudentAsync(scenario, "ST-100");
        Assert.Equal("Ada", ada.FullName);

        var history = $"/api/v1/students/{ada.Id}/borrowings";
        Assert.Equal(new[] { expected.E1, expected.E3 },
            await scenario.GetJsonAsync<BorrowingResponse[]>(history));
        Assert.Empty(await scenario.GetJsonAsync<BorrowingResponse[]>(
            $"/api/v1/students/{dani.Id}/borrowings"));
        await AssertMissingAsync(scenario, $"/api/v1/students/{Guid.Empty}/borrowings", "student_not_found");
        Assert.Equal(before, await scenario.BorrowingStateAsync());
    }

    [Fact]
    public async Task U08_EquipmentHistoryReturnsRelatedLoansEmptyAndMissing()
    {
        await using var scenario = await Lab6Scenario.StartAsync();
        var expected = await ExpectedLoansAsync(scenario);
        var before = await scenario.BorrowingStateAsync();
        var catalog = await scenario.GetCatalogAsync();

        foreach (var loan in new[] { expected.E1, expected.E3 })
        {
            var item = await scenario.GetJsonAsync<EquipmentResponse>($"/api/v1/equipment/{loan.EquipmentId}");
            Assert.Equal(loan.EquipmentCode, item.EquipmentCode);
            Assert.Equal(loan.EquipmentName, item.Name);
            Assert.Equal(loan, Assert.Single(await scenario.GetJsonAsync<BorrowingResponse[]>(
                $"/api/v1/equipment/{item.Id}/borrowings")));
        }

        var laptop = Assert.Single(catalog, item => item.EquipmentCode == "EQ-002");
        Assert.Empty(await scenario.GetJsonAsync<BorrowingResponse[]>(
            $"/api/v1/equipment/{laptop.Id}/borrowings"));
        await AssertMissingAsync(scenario, $"/api/v1/equipment/{Guid.Empty}/borrowings", "equipment_not_found");
        Assert.Equal(before, await scenario.BorrowingStateAsync());
    }

    [Fact]
    public async Task U09_SearchStatusSortingAndTiesReturnExactOrder()
    {
        await using var scenario = await Lab6Scenario.StartAsync();
        var before = await scenario.BorrowingStateAsync();

        await AssertOrder("search=aD", "loan-01", "loan-03");
        await AssertOrder("search=t-30", "loan-04", "loan-05");
        await AssertOrder("search=JeCt", "loan-03");
        await AssertOrder("search=no-match");
        await AssertOrder("status=Returned", "loan-03");
        await AssertOrder("status=Active", "loan-01", "loan-04", "loan-05");
        await AssertOrder("search=ADA&status=Active&sort=expectedReturnDate&direction=desc", "loan-01");
        await AssertOrder("sort=borrowedDate&direction=asc", "loan-01", "loan-03", "loan-04", "loan-05");
        await AssertOrder("sort=borrowedDate&direction=desc", "loan-04", "loan-05", "loan-03", "loan-01");
        await AssertOrder("sort=expectedReturnDate&direction=asc", "loan-01", "loan-03", "loan-04", "loan-05");
        await AssertOrder("sort=expectedReturnDate&direction=desc", "loan-03", "loan-04", "loan-05", "loan-01");
        await AssertOrder("status=All", "loan-01", "loan-03", "loan-04", "loan-05");
        await AssertOrder("", "loan-01", "loan-03", "loan-04", "loan-05");
        Assert.Equal(before, await scenario.BorrowingStateAsync());

        async Task AssertOrder(string query, params string[] ids)
        {
            var rows = await scenario.GetJsonAsync<BorrowingResponse[]>(Borrowings + "?" + query);
            Assert.Equal(ids, rows.Select(row => row.Id));
        }
    }

    private static async Task<StudentResponse> StudentAsync(Lab6Scenario scenario, string number)
    {
        var students = await scenario.GetJsonAsync<StudentResponse[]>("/api/v1/students");
        var student = Assert.Single(students, row => row.StudentNumber == number);
        var detail = await scenario.GetJsonAsync<StudentResponse>($"/api/v1/students/{student.Id}");
        Assert.Equal(student, detail);
        return detail;
    }

    private static async Task<(BorrowingResponse E1, BorrowingResponse E3, BorrowingResponse E4, BorrowingResponse E5)>
        ExpectedLoansAsync(Lab6Scenario scenario)
    {
        var catalog = await scenario.GetCatalogAsync();
        var ada = await StudentAsync(scenario, "ST-100");
        var cara = await StudentAsync(scenario, "ST-300");
        return (Loan("01", ada, "Ada", 6, 14, null, "Camera"),
            Loan("03", ada, "Ada", 7, 17, 13, "Projector"),
            Loan("04", cara, "Cara", 8, 17, null, "Tablet"),
            Loan("05", cara, "Cara", 8, 17, null, "Microphone"));

        BorrowingResponse Loan(string suffix, StudentResponse student, string studentName,
            int borrowed, int due, int? returned, string equipmentName)
        {
            var code = "EQ-0" + suffix;
            var item = Assert.Single(catalog, row => row.EquipmentCode == code);
            return new("loan-" + suffix, student.Id, item.Id, LocalDate(borrowed), new(2030, 1, due),
                returned is int day ? LocalDate(day) : null, returned is null ? "Active" : "Returned",
                student.StudentNumber, studentName, code, equipmentName);
        }
    }

    private static DateOnly LocalDate(int day) =>
        DateOnly.FromDateTime(new DateTime(2030, 1, day, 12, 0, 0, DateTimeKind.Utc).ToLocalTime());

    private static async Task AssertMissingAsync(Lab6Scenario scenario, string path, string code)
    {
        using var response = await scenario.Client.GetAsync(path);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        var error = await response.Content.ReadFromJsonAsync<ApiError>();
        Assert.Equal(code, error?.Code);
        Assert.False(string.IsNullOrWhiteSpace(error?.Message));
    }
}
