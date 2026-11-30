using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EquipmentBorrowing.Api.Controllers;

namespace EquipmentBorrowing.Tests;

public sealed class Lab6BorrowingWriteTests
{
    private const string Borrowings = "/api/v1/borrowings";

    [Fact]
    public async Task U03_SingleCheckoutPersistsLoanAndProvidesLocation()
    {
        await using var scenario = await StartWriteScenario();
        var student = await DaniAsync(scenario);
        var items = await scenario.GetCatalogAsync();
        var laptop = Assert.Single(items, item => item.EquipmentCode == "EQ-002");
        var due = scenario.Day.AddDays(2);
        var before = await SnapshotAsync(scenario);

        using var response = await scenario.Client.PostAsJsonAsync(Borrowings,
            new BorrowWrite(student.Id, laptop.Id, due));
        var created = await ReadAsync<BorrowingResponse>(response, HttpStatusCode.Created);
        AssertActive(created, student, laptop, scenario.Day, due);
        var location = response.Headers.Location;
        Assert.NotNull(location);
        Assert.Equal(Borrowings + "/" + created.Id, new Uri(scenario.Client.BaseAddress!, location).AbsolutePath);
        Assert.Equal(created, await scenario.GetJsonAsync<BorrowingResponse>(location.ToString()));
        await AssertCheckoutStateAsync(scenario, before, [created]);
    }

    [Fact]
    public async Task U05_ReturnKeepsIdentityAndRejectsRepeatWithoutChanges()
    {
        await using var scenario = await StartWriteScenario();
        var path = Borrowings + "/loan-01";
        var original = await scenario.GetJsonAsync<BorrowingResponse>(path);
        Assert.Equal("Active", original.Status);
        Assert.Null(original.ReturnedDate);
        var before = await SnapshotAsync(scenario);

        using var response = await scenario.Client.PostAsJsonAsync(path + "/return", new ReturnWrite());
        var returned = await ReadAsync<BorrowingResponse>(response, HttpStatusCode.OK);
        Assert.Equal(original with { Status = "Returned", ReturnedDate = scenario.Day }, returned);
        Assert.Equal(returned, await scenario.GetJsonAsync<BorrowingResponse>(path));
        var after = await SnapshotAsync(scenario);
        var row = Assert.Single(after[0].EnumerateArray(), loan => loan.GetProperty("BorrowId").GetString() == original.Id);
        Assert.Equal(1, row.GetProperty("Status").GetInt32());
        Assert.Equal(scenario.Day, DateOnly.FromDateTime(row.GetProperty("ReturnedAt").GetDateTimeOffset().LocalDateTime));
        Assert.True((await scenario.EquipmentAsync()).Single(item => item.Id == original.EquipmentId).IsAvailable);
        AssertUnchangedExcept(before, after, 0, "BorrowId", [original.Id]);
        AssertUnchangedExcept(before, after, 1, "EquipmentId", [original.EquipmentCode]);
        Assert.True(JsonElement.DeepEquals(before[2], after[2]));

        using var repeat = await scenario.Client.PostAsJsonAsync(path + "/return", new ReturnWrite());
        var error = await ReadAsync<ApiError>(repeat, HttpStatusCode.Conflict);
        Assert.Equal("return_conflict", error.Code);
        Assert.True(JsonElement.DeepEquals(after, await SnapshotAsync(scenario)));
    }

    [Fact]
    public async Task U06_MultiCheckoutPersistsTwoDistinctActiveLoans()
    {
        await using var scenario = await StartWriteScenario();
        var student = await DaniAsync(scenario);
        var items = await scenario.GetCatalogAsync();
        var laptop = Assert.Single(items, item => item.EquipmentCode == "EQ-002");
        var tripod = Assert.Single(items, item => item.EquipmentCode == "EQ-006");
        var due = scenario.Day.AddDays(2);
        var before = await SnapshotAsync(scenario);

        using var response = await scenario.Client.PostAsJsonAsync("/api/v1/checkout-requests",
            new CheckoutWrite(student.Id, [laptop.Id, tripod.Id], due));
        var created = await ReadAsync<CheckoutResponse>(response, HttpStatusCode.Created);
        Assert.Equal(2, created.Borrowings.Length);
        Assert.Equal(2, created.Borrowings.Select(row => row.Id).Distinct().Count());
        foreach (var item in new[] { laptop, tripod })
            AssertActive(Assert.Single(created.Borrowings, loan => loan.EquipmentId == item.Id),
                student, item, scenario.Day, due);
        await AssertCheckoutStateAsync(scenario, before, created.Borrowings);
    }

    private static Task<Lab6Scenario> StartWriteScenario() =>
        Lab6Scenario.StartAsync(DateOnly.FromDateTime(DateTime.Now));

    private static async Task<StudentResponse> DaniAsync(Lab6Scenario scenario) =>
        Assert.Single(await scenario.GetJsonAsync<StudentResponse[]>("/api/v1/students"),
            student => student.StudentNumber == "ST-400");

    private static void AssertActive(BorrowingResponse loan, StudentResponse student, Lab6Equipment item,
        DateOnly borrowed, DateOnly due)
    {
        Assert.False(string.IsNullOrWhiteSpace(loan.Id));
        Assert.Equal(new BorrowingResponse(loan.Id, student.Id, item.Id, borrowed, due, null, "Active",
            student.StudentNumber, student.FullName, item.EquipmentCode, item.Name), loan);
    }

    private static async Task AssertCheckoutStateAsync(Lab6Scenario scenario, JsonElement before,
        BorrowingResponse[] created)
    {
        var after = await SnapshotAsync(scenario);
        foreach (var loan in created)
        {
            var row = Assert.Single(after[0].EnumerateArray(),
                record => record.GetProperty("BorrowId").GetString() == loan.Id);
            Assert.Equal(loan.StudentNumber, row.GetProperty("StudentId").GetString());
            Assert.Equal(loan.EquipmentCode, row.GetProperty("EquipmentId").GetString());
            Assert.Equal(loan.BorrowedDate,
                DateOnly.FromDateTime(row.GetProperty("BorrowDate").GetDateTimeOffset().LocalDateTime));
            Assert.Equal(loan.ExpectedReturnDate,
                DateOnly.FromDateTime(row.GetProperty("ReturnDate").GetDateTimeOffset().UtcDateTime));
            Assert.Equal(0, row.GetProperty("Status").GetInt32());
            Assert.Equal(JsonValueKind.Null, row.GetProperty("ReturnedAt").ValueKind);
        }

        var equipment = await scenario.EquipmentAsync();
        Assert.All(created, loan => Assert.False(equipment.Single(item => item.Id == loan.EquipmentId).IsAvailable));
        Assert.Equal(before[0].GetArrayLength() + created.Length, after[0].GetArrayLength());
        AssertUnchangedExcept(before, after, 0, "BorrowId", created.Select(loan => loan.Id).ToArray());
        AssertUnchangedExcept(before, after, 1, "EquipmentId", created.Select(loan => loan.EquipmentCode).ToArray());
        Assert.True(JsonElement.DeepEquals(before[2], after[2]));
    }

    private static void AssertUnchangedExcept(JsonElement before, JsonElement after, int table,
        string key, string[] changed)
    {
        var original = before[table].EnumerateArray().Where(row => !changed.Contains(row.GetProperty(key).GetString()));
        var current = after[table].EnumerateArray().Where(row => !changed.Contains(row.GetProperty(key).GetString()));
        Assert.Equal(original.Select(row => row.GetRawText()), current.Select(row => row.GetRawText()));
    }

    internal static async Task<JsonElement> SnapshotAsync(Lab6Scenario scenario)
    {
        using var snapshot = JsonDocument.Parse(await scenario.BorrowingStateAsync());
        return snapshot.RootElement.Clone();
    }

    internal static async Task<T> ReadAsync<T>(HttpResponseMessage response, HttpStatusCode expected) where T : class
    {
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadFromJsonAsync<T>();
        Assert.NotNull(body);
        return body;
    }
}
