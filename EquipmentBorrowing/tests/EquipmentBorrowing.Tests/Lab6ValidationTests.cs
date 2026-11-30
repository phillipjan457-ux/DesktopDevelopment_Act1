using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using EquipmentBorrowing.Api.Controllers;
using static EquipmentBorrowing.Tests.Lab6BorrowingWriteTests;

namespace EquipmentBorrowing.Tests;

public sealed class Lab6ValidationTests
{
    private const string Api = "/api/v1";

    [Theory]
    [InlineData("ST-300", false, 201, 3)]
    [InlineData("ST-100", true, 201, 3)]
    [InlineData("ST-300", true, 409, 2)]
    public async Task E02_CheckoutEnforcesThreeActiveItemLimit(
        string studentNumber, bool multiple, int expectedStatus, int expectedActive)
    {
        await using var scenario = await Lab6Scenario.StartAsync(DateOnly.FromDateTime(DateTime.Now));
        var students = await scenario.GetJsonAsync<StudentResponse[]>(Api + "/students");
        var student = Assert.Single(students, row => row.StudentNumber == studentNumber);
        var equipment = await scenario.GetCatalogAsync();
        var laptop = Assert.Single(equipment, item => item.EquipmentCode == "EQ-002");
        var tripod = Assert.Single(equipment, item => item.EquipmentCode == "EQ-006");
        var before = await SnapshotAsync(scenario);
        var due = scenario.Day.AddDays(2);

        using var response = multiple
            ? await scenario.Client.PostAsJsonAsync(Api + "/checkout-requests",
                new CheckoutWrite(student.Id, [laptop.Id, tripod.Id], due))
            : await scenario.Client.PostAsJsonAsync(Api + "/borrowings",
                new BorrowWrite(student.Id, laptop.Id, due));
        var after = await SnapshotAsync(scenario);
        if (expectedStatus == 409)
        {
            var error = await ReadAsync<ApiError>(response, HttpStatusCode.Conflict);
            Assert.Equal("checkout_conflict", error.Code);
            Assert.True(JsonElement.DeepEquals(before, after));
        }
        else
        {
            var loans = multiple
                ? (await ReadAsync<CheckoutResponse>(response, HttpStatusCode.Created)).Borrowings
                : [await ReadAsync<BorrowingResponse>(response, HttpStatusCode.Created)];
            Assert.Equal(multiple ? 2 : 1, loans.Length);
            Assert.All(loans, loan =>
            {
                Assert.Equal(student.Id, loan.StudentId);
                Assert.Equal("Active", loan.Status);
                var saved = Assert.Single(after[0].EnumerateArray(),
                    row => row.GetProperty("BorrowId").GetString() == loan.Id);
                Assert.Equal(loan.EquipmentCode, saved.GetProperty("EquipmentId").GetString());
                Assert.Equal(studentNumber, saved.GetProperty("StudentId").GetString());
                Assert.Equal(0, saved.GetProperty("Status").GetInt32());
            });
            Assert.Equal(before[0].GetArrayLength() + loans.Length, after[0].GetArrayLength());
        }

        Assert.Equal(expectedActive, after[0].EnumerateArray().Count(row =>
            row.GetProperty("StudentId").GetString() == studentNumber && row.GetProperty("Status").GetInt32() == 0));
        var current = await scenario.EquipmentAsync();
        Assert.Equal(equipment.Select(item => item with
        {
            IsAvailable = item.IsAvailable && (expectedStatus != 201 || item.Id != laptop.Id &&
                (!multiple || item.Id != tripod.Id))
        }), current);
        Assert.True(JsonElement.DeepEquals(before[2], after[2]));
    }

    [Fact]
    public async Task E03_InvalidRequestsReturnSafeErrorsAndPreserveDatabase()
    {
        await using var scenario = await Lab6Scenario.StartAsync(DateOnly.FromDateTime(DateTime.Now));
        var dani = Assert.Single(await scenario.GetJsonAsync<StudentResponse[]>(Api + "/students?search=ST-400"));
        var equipment = await scenario.GetCatalogAsync();
        var camera = Assert.Single(equipment, item => item.EquipmentCode == "EQ-001");
        var laptop = Assert.Single(equipment, item => item.EquipmentCode == "EQ-002");
        var due = scenario.Day.AddDays(2);
        var before = await scenario.BorrowingStateAsync();

        await Check(HttpMethod.Post, "/students", 400, "invalid_request", "{");
        await Check(HttpMethod.Post, "/equipment", 400, "invalid_request",
            JsonSerializer.Serialize(new EquipmentWrite(" ", "Test", null)));
        await Check(HttpMethod.Post, "/borrowings", 400, "invalid_request",
            JsonSerializer.Serialize(new BorrowWrite(dani.Id, laptop.Id, scenario.Day)));
        await Check(HttpMethod.Post, "/checkout-requests", 400, "invalid_request",
            JsonSerializer.Serialize(new CheckoutWrite(dani.Id, [laptop.Id, laptop.Id], due)));
        await Check(HttpMethod.Get, "/borrowings?status=invalid", 400, "invalid_query");
        await Check(HttpMethod.Post, "/borrowings", 404, "equipment_not_found",
            JsonSerializer.Serialize(new BorrowWrite(dani.Id, Guid.NewGuid(), due)));
        await Check(HttpMethod.Get, "/missing-test-route", 404, "not_found");
        await Check(HttpMethod.Delete, "/equipment", 405, "method_not_allowed");
        await Check(HttpMethod.Post, "/borrowings", 409, "checkout_conflict",
            JsonSerializer.Serialize(new BorrowWrite(dani.Id, camera.Id, due)));

        async Task Check(HttpMethod method, string path, int status, string code, string? json = null)
        {
            using var request = new HttpRequestMessage(method, Api + path);
            if (json is not null)
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await scenario.Client.SendAsync(request);
            await AssertErrorAsync(response, (HttpStatusCode)status, code);
            Assert.Equal(before, await scenario.BorrowingStateAsync());
        }
    }

    [Fact]
    public async Task E06_ClearOptionalFieldsAndRejectInvalidOrProtectedUpdates()
    {
        await using var scenario = await Lab6Scenario.StartAsync();
        var ada = Assert.Single(await scenario.GetJsonAsync<StudentResponse[]>(Api + "/students?search=ST-100"));
        var camera = Assert.Single(await scenario.GetCatalogAsync(), item => item.EquipmentCode == "EQ-001");
        var studentPath = $"{Api}/students/{ada.Id}";
        var equipmentPath = $"{Api}/equipment/{camera.Id}";
        using var setContact = await scenario.Client.PutAsJsonAsync(studentPath,
            new StudentWrite(ada.StudentNumber, ada.FullName, "ada@example.test"));
        Assert.Equal("ada@example.test", (await ReadAsync<StudentResponse>(setContact, HttpStatusCode.OK)).Contact);
        using var setDescription = await scenario.Client.PutAsJsonAsync(equipmentPath,
            new EquipmentWrite(camera.EquipmentCode, camera.Name, "Camera kit"));
        Assert.Equal("Camera kit", (await ReadAsync<EquipmentResponse>(setDescription, HttpStatusCode.OK)).Description);

        var before = await SnapshotAsync(scenario);
        using var clearContact = await scenario.Client.PutAsJsonAsync(studentPath,
            new StudentWrite(ada.StudentNumber, ada.FullName, null));
        Assert.Equal(ada, await ReadAsync<StudentResponse>(clearContact, HttpStatusCode.OK));
        using var clearDescription = await scenario.Client.PutAsJsonAsync(equipmentPath,
            new EquipmentWrite(camera.EquipmentCode, camera.Name, null));
        Assert.Equal(new EquipmentResponse(camera.Id, camera.EquipmentCode, camera.Name, null, false),
            await ReadAsync<EquipmentResponse>(clearDescription, HttpStatusCode.OK));

        var after = await SnapshotAsync(scenario);
        Assert.True(JsonElement.DeepEquals(before[0], after[0]));
        AssertOnlyCleared(before[1], after[1], camera.Id, "Description");
        AssertOnlyCleared(before[2], after[2], ada.Id, "Contact");
        var stable = after.GetRawText();

        await Reject(studentPath, new StudentWrite(ada.StudentNumber, " ", null), 400, "invalid_request");
        await Reject(equipmentPath, new EquipmentWrite(camera.EquipmentCode, " ", null), 400, "invalid_request");
        await Reject(studentPath, new StudentWrite("ST-200", ada.FullName, null), 409, "duplicate_identifier");
        await Reject(equipmentPath, new EquipmentWrite("EQ-002", camera.Name, null), 409, "duplicate_identifier");
        await Reject(equipmentPath, new { camera.EquipmentCode, camera.Name, isAvailable = true }, 400, "invalid_request");

        async Task Reject<T>(string path, T body, int status, string code)
        {
            using var response = await scenario.Client.PutAsJsonAsync(path, body);
            await AssertErrorAsync(response, (HttpStatusCode)status, code);
            Assert.Equal(stable, (await SnapshotAsync(scenario)).GetRawText());
        }
    }

    private static void AssertOnlyCleared(JsonElement before, JsonElement after, Guid id, string field)
    {
        var original = Assert.Single(before.EnumerateArray(), row => row.GetProperty("PublicId").GetGuid() == id);
        var updated = Assert.Single(after.EnumerateArray(), row => row.GetProperty("PublicId").GetGuid() == id);
        Assert.Equal(JsonValueKind.String, original.GetProperty(field).ValueKind);
        Assert.Equal(JsonValueKind.Null, updated.GetProperty(field).ValueKind);
        foreach (var property in original.EnumerateObject().Where(property => property.Name != field))
            Assert.True(JsonElement.DeepEquals(property.Value, updated.GetProperty(property.Name)), property.Name);
        Assert.Equal(before.EnumerateArray().Where(row => row.GetProperty("PublicId").GetGuid() != id)
                .Select(row => row.GetRawText()),
            after.EnumerateArray().Where(row => row.GetProperty("PublicId").GetGuid() != id)
                .Select(row => row.GetRawText()));
    }

    private static async Task AssertErrorAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        using var body = await ReadAsync<JsonDocument>(response, status);
        var error = body.RootElement;
        Assert.Equal(2, error.EnumerateObject().Count());
        Assert.Equal(code, error.GetProperty("code").GetString());
        var message = error.GetProperty("message").GetString();
        Assert.False(string.IsNullOrWhiteSpace(message));
        Assert.DoesNotContain("Exception", message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Password=", message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("SQLSTATE", message, StringComparison.OrdinalIgnoreCase);
    }
}
