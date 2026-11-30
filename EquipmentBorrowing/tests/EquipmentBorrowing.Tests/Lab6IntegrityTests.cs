using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EquipmentBorrowing.Api.Controllers;
using Npgsql;
using static EquipmentBorrowing.Tests.Lab6BorrowingWriteTests;

namespace EquipmentBorrowing.Tests;

public sealed class Lab6IntegrityTests
{
    private const string Students = "/api/v1/students";
    private const string Equipment = "/api/v1/equipment";
    private const string Borrowings = "/api/v1/borrowings";

    [Fact]
    public async Task E01_NormalizedDuplicatesAreRejectedByApiAndCanonicalKeysByDatabase()
    {
        await using var scenario = await Lab6Scenario.StartAsync();
        var dani = Assert.Single(await scenario.GetJsonAsync<StudentResponse[]>(Students + "?search=ST-400"));
        var tripod = Assert.Single(await scenario.GetCatalogAsync(), item => item.EquipmentCode == "EQ-006");
        var before = await scenario.BorrowingStateAsync();

        using var studentPost = await scenario.Client.PostAsJsonAsync(Students, new StudentWrite(" st-100 ", "Test", null));
        await RejectAsync(studentPost);
        using var studentPut = await scenario.Client.PutAsJsonAsync($"{Students}/{dani.Id}",
            new StudentWrite(" st-100 ", "Test", null));
        await RejectAsync(studentPut);
        using var equipmentPost = await scenario.Client.PostAsJsonAsync(Equipment, new EquipmentWrite(" eq-001 ", "Test", null));
        await RejectAsync(equipmentPost);
        using var equipmentPut = await scenario.Client.PutAsJsonAsync($"{Equipment}/{tripod.Id}",
            new EquipmentWrite(" eq-001 ", "Test", null));
        await RejectAsync(equipmentPut);

        await AssertConstraintAsync("""
            INSERT INTO "Students" ("StudentId", "Name", "PublicId")
            VALUES ('ST-100', 'Duplicate', gen_random_uuid())
            """, "PK_Students");
        await AssertConstraintAsync("""
            INSERT INTO "Equipment" ("EquipmentId", "Name", "PublicId")
            VALUES ('EQ-001', 'Duplicate', gen_random_uuid())
            """, "PK_Equipment");

        async Task RejectAsync(HttpResponseMessage response)
        {
            Assert.Equal("duplicate_identifier", (await ReadAsync<ApiError>(response, HttpStatusCode.Conflict)).Code);
            Assert.Equal(before, await scenario.BorrowingStateAsync());
        }

        async Task AssertConstraintAsync(string sql, string constraint)
        {
            var error = await Assert.ThrowsAsync<PostgresException>(() => scenario.ExecuteAsync(sql));
            Assert.Equal(PostgresErrorCodes.UniqueViolation, error.SqlState);
            Assert.Equal(constraint, error.ConstraintName);
            Assert.Equal(before, await scenario.BorrowingStateAsync());
        }
    }

    [Fact]
    public async Task E08_SavedRecordsAndReturnedHistorySurviveApiRestart()
    {
        await using var scenario = await Lab6Scenario.StartAsync(DateOnly.FromDateTime(DateTime.Now));
        using var studentPost = await scenario.Client.PostAsJsonAsync(Students, new StudentWrite("ST-500", "Eli", null));
        var student = await ReadAsync<StudentResponse>(studentPost, HttpStatusCode.Created);
        Assert.NotEqual(Guid.Empty, student.Id);
        Assert.Equal(new StudentResponse(student.Id, "ST-500", "Eli", null, true), student);

        using var equipmentPost = await scenario.Client.PostAsJsonAsync(Equipment, new EquipmentWrite("EQ-008", "Light", null));
        var item = await ReadAsync<EquipmentResponse>(equipmentPost, HttpStatusCode.Created);
        Assert.NotEqual(Guid.Empty, item.Id);
        Assert.Equal(new EquipmentResponse(item.Id, "EQ-008", "Light", null, true), item);

        var due = scenario.Day.AddDays(2);
        using var checkout = await scenario.Client.PostAsJsonAsync(Borrowings, new BorrowWrite(student.Id, item.Id, due));
        var loan = await ReadAsync<BorrowingResponse>(checkout, HttpStatusCode.Created);
        Assert.False(string.IsNullOrWhiteSpace(loan.Id));
        Assert.Equal(new BorrowingResponse(loan.Id, student.Id, item.Id, scenario.Day, due, null, "Active",
            student.StudentNumber, student.FullName, item.EquipmentCode, item.Name), loan);
        await AssertPersistedAsync(false);

        using var returned = await scenario.Client.PostAsJsonAsync($"{Borrowings}/{loan.Id}/return", new ReturnWrite());
        var history = await ReadAsync<BorrowingResponse>(returned, HttpStatusCode.OK);
        Assert.Equal(loan with { Status = "Returned", ReturnedDate = scenario.Day }, history);
        await AssertPersistedAsync(true);
        var beforeRestart = await scenario.BorrowingStateAsync();

        await scenario.RestartApiAsync();
        Assert.Equal(student, await scenario.GetJsonAsync<StudentResponse>($"{Students}/{student.Id}"));
        Assert.Equal(item, await scenario.GetJsonAsync<EquipmentResponse>($"{Equipment}/{item.Id}"));
        Assert.Equal(history, await scenario.GetJsonAsync<BorrowingResponse>($"{Borrowings}/{loan.Id}"));
        Assert.Equal(history, Assert.Single(await scenario.GetJsonAsync<BorrowingResponse[]>(
            $"{Equipment}/{item.Id}/borrowings")));
        Assert.Equal(beforeRestart, await scenario.BorrowingStateAsync());

        async Task AssertPersistedAsync(bool isReturned)
        {
            var state = await SnapshotAsync(scenario);
            var savedStudent = Find(state[2], "StudentId", student.StudentNumber);
            var savedItem = Find(state[1], "EquipmentId", item.EquipmentCode);
            var savedLoan = Find(state[0], "BorrowId", loan.Id);
            Assert.Equal(student.Id, savedStudent.GetProperty("PublicId").GetGuid());
            Assert.Equal(student.FullName, savedStudent.GetProperty("Name").GetString());
            Assert.True(savedStudent.GetProperty("IsAuthorized").GetBoolean());
            Assert.Equal(item.Id, savedItem.GetProperty("PublicId").GetGuid());
            Assert.Equal(item.Name, savedItem.GetProperty("Name").GetString());
            Assert.Equal(!isReturned, savedItem.GetProperty("IsActivelyBorrowed").GetBoolean());
            Assert.Equal(student.StudentNumber, savedLoan.GetProperty("StudentId").GetString());
            Assert.Equal(item.EquipmentCode, savedLoan.GetProperty("EquipmentId").GetString());
            Assert.Equal(due, DateOnly.FromDateTime(savedLoan.GetProperty("ReturnDate").GetDateTimeOffset().UtcDateTime));
            Assert.Equal(isReturned ? 1 : 0, savedLoan.GetProperty("Status").GetInt32());
            var returnedAt = savedLoan.GetProperty("ReturnedAt");
            if (isReturned)
                Assert.Equal(scenario.Day, DateOnly.FromDateTime(returnedAt.GetDateTimeOffset().LocalDateTime));
            else
                Assert.Equal(JsonValueKind.Null, returnedAt.ValueKind);
        }
    }

    private static JsonElement Find(JsonElement table, string column, string value) =>
        Assert.Single(table.EnumerateArray(), row => row.GetProperty(column).GetString() == value);
}
