using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EquipmentBorrowing.Api.Controllers;
using static EquipmentBorrowing.Tests.Lab6BorrowingWriteTests;

namespace EquipmentBorrowing.Tests;

public sealed class Lab6CatalogWriteTests
{
    private const string Students = "/api/v1/students";
    private const string Equipment = "/api/v1/equipment";
    private const string Borrowings = "/api/v1/borrowings";

    [Fact]
    public async Task U12_RegisterStudentReturnsLocationAndPersistsEligibleStudent()
    {
        await using var scenario = await Lab6Scenario.StartAsync();
        var before = await SnapshotAsync(scenario);

        using var response = await scenario.Client.PostAsJsonAsync(Students,
            new StudentWrite("ST-500", "Eli Test", "eli@example.test"));
        var created = await ReadAsync<StudentResponse>(response, HttpStatusCode.Created);
        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal(new StudentResponse(created.Id, "ST-500", "Eli Test", "eli@example.test", true), created);
        await AssertLocationAsync(scenario, response, Students, created.Id, created);

        var after = await SnapshotAsync(scenario);
        var row = AssertSingleNewRow(before[2], after[2], "StudentId", "ST-500");
        Assert.Equal(created.Id, row.GetProperty("PublicId").GetGuid());
        Assert.Equal(created.FullName, row.GetProperty("Name").GetString());
        Assert.Equal(created.Contact, row.GetProperty("Contact").GetString());
        Assert.True(row.GetProperty("IsAuthorized").GetBoolean());
        AssertTablesEqual(before, after, 0, 1);
    }

    [Fact]
    public async Task U13_UpdateStudentPreservesActiveAndReturnedRelationships()
    {
        await using var scenario = await Lab6Scenario.StartAsync();
        var before = await SnapshotAsync(scenario);
        var ada = await AdaAsync(scenario);
        Assert.Empty(await scenario.GetJsonAsync<StudentResponse[]>(Students + "?search=no-match"));
        AssertTablesEqual(before, await SnapshotAsync(scenario), 0, 1, 2);

        var path = $"{Students}/{ada.Id}";
        Assert.Equal(ada, await scenario.GetJsonAsync<StudentResponse>(path));
        var history = await scenario.GetJsonAsync<BorrowingResponse[]>(path + "/borrowings");
        Assert.Equal(new[] { "Active", "Returned" }, history.Select(loan => loan.Status));
        var edited = ada with { FullName = "Ada Updated", Contact = "ada@example.test" };

        using var response = await scenario.Client.PutAsJsonAsync(path,
            new StudentWrite(edited.StudentNumber, edited.FullName, edited.Contact));
        Assert.Equal(edited, await ReadAsync<StudentResponse>(response, HttpStatusCode.OK));
        Assert.Equal(edited, await scenario.GetJsonAsync<StudentResponse>(path));
        Assert.Equal(history.Select(loan => loan with { StudentName = edited.FullName }),
            await scenario.GetJsonAsync<BorrowingResponse[]>(path + "/borrowings"));

        var after = await SnapshotAsync(scenario);
        AssertTablesEqual(before, after, 0, 1);
        AssertSingleEditedRow(before[2], after[2], "StudentId", ada.StudentNumber,
            ("Name", edited.FullName), ("Contact", edited.Contact));
    }

    [Fact]
    public async Task U14_RestrictedStudentCanReturnAndBorrowAgainAfterReenablement()
    {
        await using var scenario = await Lab6Scenario.StartAsync(DateOnly.FromDateTime(DateTime.Now));
        var ada = await AdaAsync(scenario);
        var path = $"{Students}/{ada.Id}";
        var catalog = await scenario.GetCatalogAsync();
        var laptop = Assert.Single(catalog, row => row.EquipmentCode == "EQ-002");
        var before = await SnapshotAsync(scenario);

        using var restricted = await scenario.Client.PatchAsJsonAsync(path + "/eligibility", new EligibilityWrite(false));
        Assert.Equal(ada with { IsEligible = false }, await ReadAsync<StudentResponse>(restricted, HttpStatusCode.OK));
        var restrictedState = await SnapshotAsync(scenario);
        AssertTablesEqual(before, restrictedState, 0, 1);
        var student = Assert.Single(restrictedState[2].EnumerateArray(),
            row => row.GetProperty("PublicId").GetGuid() == ada.Id);
        Assert.False(student.GetProperty("IsAuthorized").GetBoolean());

        var request = new BorrowWrite(ada.Id, laptop.Id, scenario.Day.AddDays(2));
        using var denied = await scenario.Client.PostAsJsonAsync(Borrowings, request);
        Assert.Equal("checkout_conflict", (await ReadAsync<ApiError>(denied, HttpStatusCode.Conflict)).Code);
        AssertTablesEqual(restrictedState, await SnapshotAsync(scenario), 0, 1, 2);

        using var returned = await scenario.Client.PostAsJsonAsync(Borrowings + "/loan-01/return", new ReturnWrite());
        var originalLoan = await ReadAsync<BorrowingResponse>(returned, HttpStatusCode.OK);
        Assert.Equal("loan-01", originalLoan.Id);
        Assert.Equal("Returned", originalLoan.Status);
        Assert.Equal(scenario.Day, originalLoan.ReturnedDate);

        using var enabled = await scenario.Client.PatchAsJsonAsync(path + "/eligibility", new EligibilityWrite(true));
        Assert.Equal(ada, await ReadAsync<StudentResponse>(enabled, HttpStatusCode.OK));
        using var issued = await scenario.Client.PostAsJsonAsync(Borrowings, request);
        var newLoan = await ReadAsync<BorrowingResponse>(issued, HttpStatusCode.Created);
        Assert.Equal(ada.Id, newLoan.StudentId);
        Assert.Equal(laptop.Id, newLoan.EquipmentId);
        Assert.Equal("Active", newLoan.Status);

        var history = await scenario.GetJsonAsync<BorrowingResponse[]>(path + "/borrowings");
        Assert.Equal(new[] { "loan-01", "loan-03", newLoan.Id }, history.Select(loan => loan.Id));
        var after = await SnapshotAsync(scenario);
        AssertTablesEqual(before, after, 2);
        var saved = Assert.Single(after[0].EnumerateArray(), row => row.GetProperty("BorrowId").GetString() == newLoan.Id);
        Assert.Equal(ada.StudentNumber, saved.GetProperty("StudentId").GetString());
        Assert.Equal(laptop.EquipmentCode, saved.GetProperty("EquipmentId").GetString());
        Assert.Equal(0, saved.GetProperty("Status").GetInt32());
        var savedReturn = Assert.Single(after[0].EnumerateArray(), row => row.GetProperty("BorrowId").GetString() == originalLoan.Id);
        Assert.Equal(1, savedReturn.GetProperty("Status").GetInt32());
        var items = await scenario.EquipmentAsync();
        Assert.True(items.Single(item => item.Id == originalLoan.EquipmentId).IsAvailable);
        Assert.False(items.Single(item => item.Id == laptop.Id).IsAvailable);
    }

    [Fact]
    public async Task U15_RegisterEquipmentPersistsAvailableItemAndRejectsDuplicate()
    {
        await using var scenario = await Lab6Scenario.StartAsync();
        var before = await SnapshotAsync(scenario);

        using var response = await scenario.Client.PostAsJsonAsync(Equipment,
            new EquipmentWrite("EQ-008", "Light", "LED panel"));
        var created = await ReadAsync<EquipmentResponse>(response, HttpStatusCode.Created);
        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal(new EquipmentResponse(created.Id, "EQ-008", "Light", "LED panel", true), created);
        await AssertLocationAsync(scenario, response, Equipment, created.Id, created);

        var after = await SnapshotAsync(scenario);
        var row = AssertSingleNewRow(before[1], after[1], "EquipmentId", created.EquipmentCode);
        Assert.Equal(created.Id, row.GetProperty("PublicId").GetGuid());
        Assert.Equal(created.Name, row.GetProperty("Name").GetString());
        Assert.Equal(created.Description, row.GetProperty("Description").GetString());
        Assert.False(row.GetProperty("IsActivelyBorrowed").GetBoolean());
        AssertTablesEqual(before, after, 0, 2);

        using var duplicate = await scenario.Client.PostAsJsonAsync(Equipment,
            new EquipmentWrite("EQ-001", "Duplicate", null));
        Assert.Equal("duplicate_identifier", (await ReadAsync<ApiError>(duplicate, HttpStatusCode.Conflict)).Code);
        AssertTablesEqual(after, await SnapshotAsync(scenario), 0, 1, 2);
    }

    [Fact]
    public async Task U16_UpdateEquipmentPreservesUnavailableStateAndHistory()
    {
        await using var scenario = await Lab6Scenario.StartAsync();
        var camera = Assert.Single(await scenario.GetCatalogAsync(), item => item.EquipmentCode == "EQ-001");
        var path = $"{Equipment}/{camera.Id}";
        var original = await scenario.GetJsonAsync<EquipmentResponse>(path);
        Assert.False(original.IsAvailable);
        var history = await scenario.GetJsonAsync<BorrowingResponse[]>(path + "/borrowings");
        Assert.Equal("Active", Assert.Single(history).Status);
        var before = await SnapshotAsync(scenario);
        var edited = original with { Description = "Camera kit with battery" };

        using var response = await scenario.Client.PutAsJsonAsync(path,
            new EquipmentWrite(edited.EquipmentCode, edited.Name, edited.Description));
        Assert.Equal(edited, await ReadAsync<EquipmentResponse>(response, HttpStatusCode.OK));
        Assert.Equal(edited, await scenario.GetJsonAsync<EquipmentResponse>(path));
        Assert.Equal(history, await scenario.GetJsonAsync<BorrowingResponse[]>(path + "/borrowings"));

        var after = await SnapshotAsync(scenario);
        AssertTablesEqual(before, after, 0, 2);
        AssertSingleEditedRow(before[1], after[1], "EquipmentId", camera.EquipmentCode,
            ("Description", edited.Description));
    }

    private static async Task<StudentResponse> AdaAsync(Lab6Scenario scenario)
    {
        var ada = Assert.Single(await scenario.GetJsonAsync<StudentResponse[]>(Students + "?search=ST-100"));
        Assert.Equal("ST-100", ada.StudentNumber);
        Assert.Equal("Ada", ada.FullName);
        Assert.True(ada.IsEligible);
        return ada;
    }

    private static async Task AssertLocationAsync<T>(Lab6Scenario scenario, HttpResponseMessage response,
        string path, Guid id, T expected) where T : class
    {
        var location = response.Headers.Location;
        Assert.NotNull(location);
        Assert.Equal($"{path}/{id}", new Uri(scenario.Client.BaseAddress!, location).AbsolutePath);
        Assert.Equal(expected, await scenario.GetJsonAsync<T>(location.ToString()));
    }

    private static void AssertTablesEqual(JsonElement before, JsonElement after, params int[] tables)
    {
        foreach (var table in tables)
            Assert.True(JsonElement.DeepEquals(before[table], after[table]), $"Database table {table} changed.");
    }

    private static JsonElement AssertSingleNewRow(JsonElement before, JsonElement after, string key, string value)
    {
        Assert.Equal(before.GetArrayLength() + 1, after.GetArrayLength());
        var row = Assert.Single(after.EnumerateArray(), item => item.GetProperty(key).GetString() == value);
        Assert.Equal(before.EnumerateArray().Select(item => item.GetRawText()),
            after.EnumerateArray().Where(item => item.GetProperty(key).GetString() != value)
                .Select(item => item.GetRawText()));
        return row;
    }

    private static void AssertSingleEditedRow(JsonElement before, JsonElement after, string key, string value,
        params (string Name, string? Value)[] edits)
    {
        var original = Assert.Single(before.EnumerateArray(), row => row.GetProperty(key).GetString() == value);
        var edited = Assert.Single(after.EnumerateArray(), row => row.GetProperty(key).GetString() == value);
        foreach (var (name, expected) in edits)
            Assert.Equal(expected, edited.GetProperty(name).GetString());
        foreach (var property in original.EnumerateObject().Where(property => edits.All(edit => edit.Name != property.Name)))
            Assert.True(JsonElement.DeepEquals(property.Value, edited.GetProperty(property.Name)),
                $"Unexpected change to {property.Name}.");
        Assert.Equal(before.EnumerateArray().Where(row => row.GetProperty(key).GetString() != value)
                .Select(row => row.GetRawText()),
            after.EnumerateArray().Where(row => row.GetProperty(key).GetString() != value)
                .Select(row => row.GetRawText()));
    }
}
