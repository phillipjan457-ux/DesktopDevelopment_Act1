using System.Net;
using System.Net.Http.Json;
using EquipmentBorrowing.Api.Controllers;
using Npgsql;
using static EquipmentBorrowing.Tests.Lab6BorrowingWriteTests;

namespace EquipmentBorrowing.Tests;

public sealed class Lab6TransactionTests
{
    private const string Api = "/api/v1";

    [Fact]
    public async Task E04_DeferredDatabaseFaultRollsBackBothItems()
    {
        await using var scenario = await StartScenarioAsync();
        var (dani, laptop, tripod) = await ReadCheckoutFixtureAsync(scenario);
        var before = await scenario.BorrowingStateAsync();
        await scenario.ExecuteAsync("""
            CREATE SEQUENCE lab6_fault_reached;
            CREATE FUNCTION lab6_reject_checkout() RETURNS trigger LANGUAGE plpgsql AS $$
            BEGIN
                IF NEW."EquipmentId" = 'EQ-002' THEN
                    PERFORM nextval('lab6_fault_reached');
                    RAISE EXCEPTION 'Lab 6 injected deferred write failure';
                END IF;
                RETURN NEW;
            END;
            $$;
            CREATE CONSTRAINT TRIGGER lab6_reject_checkout
                AFTER INSERT ON "Borrowings" DEFERRABLE INITIALLY DEFERRED
                FOR EACH ROW EXECUTE FUNCTION lab6_reject_checkout();
            """);

        using var response = await scenario.Client.PostAsJsonAsync(Api + "/checkout-requests",
            new CheckoutWrite(dani.Id, [laptop.Id, tripod.Id], scenario.Day.AddDays(2)));
        Assert.Equal(new ApiError("server_error", "The API could not complete the request."),
            await ReadAsync<ApiError>(response, HttpStatusCode.InternalServerError));

        // Sequence advances survive rollback and prove the deferred trigger ran.
        await scenario.ExecuteAsync("""
            DO $$
            BEGIN
                IF NOT (SELECT is_called AND last_value = 1 FROM lab6_fault_reached) THEN
                    RAISE EXCEPTION 'Expected exactly one call to the deferred fault';
                END IF;
            END;
            $$;
            """);
        Assert.Equal(before, await scenario.BorrowingStateAsync());
    }

    [Fact]
    public async Task E05_StaleCheckoutAndDuplicateActiveRowAreRejected()
    {
        await using var scenario = await StartScenarioAsync();
        var (dani, laptop, tripod) = await ReadCheckoutFixtureAsync(scenario);
        Assert.True(laptop.IsAvailable);
        Assert.True(tripod.IsAvailable);
        var ada = Assert.Single(await scenario.GetJsonAsync<StudentResponse[]>(Api + "/students?search=ST-100"));
        using var otherClient = new HttpClient { BaseAddress = scenario.Client.BaseAddress };
        var due = scenario.Day.AddDays(2);
        using var first = await otherClient.PostAsJsonAsync(Api + "/borrowings", new BorrowWrite(ada.Id, laptop.Id, due));
        var winner = await ReadAsync<BorrowingResponse>(first, HttpStatusCode.Created);
        Assert.Equal(laptop.Id, winner.EquipmentId);
        Assert.Equal(ada.Id, winner.StudentId);
        Assert.Equal("Active", winner.Status);
        var before = await scenario.BorrowingStateAsync();

        using var stale = await scenario.Client.PostAsJsonAsync(Api + "/checkout-requests",
            new CheckoutWrite(dani.Id, [tripod.Id, laptop.Id], due));
        Assert.Equal("checkout_conflict", (await ReadAsync<ApiError>(stale, HttpStatusCode.Conflict)).Code);
        Assert.Equal(before, await scenario.BorrowingStateAsync());

        var duplicate = await Assert.ThrowsAsync<PostgresException>(() => scenario.ExecuteAsync("""
            INSERT INTO "Borrowings" ("BorrowId", "StudentId", "EquipmentId", "BorrowDate", "ReturnDate", "Status")
            VALUES ('lab6-duplicate', 'ST-400', 'EQ-002', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP + INTERVAL '2 days', 0)
            """));
        Assert.Equal(PostgresErrorCodes.UniqueViolation, duplicate.SqlState);
        Assert.Equal("UX_Borrowings_EquipmentId_Active", duplicate.ConstraintName);
        Assert.Equal(before, await scenario.BorrowingStateAsync());

        var persisted = await SnapshotAsync(scenario);
        var active = Assert.Single(persisted[0].EnumerateArray(), row =>
            row.GetProperty("EquipmentId").GetString() == laptop.EquipmentCode && row.GetProperty("Status").GetInt32() == 0);
        Assert.Equal(winner.Id, active.GetProperty("BorrowId").GetString());
        Assert.Equal(ada.StudentNumber, active.GetProperty("StudentId").GetString());
        var items = await scenario.EquipmentAsync();
        Assert.False(items.Single(row => row.Id == laptop.Id).IsAvailable);
        Assert.True(items.Single(row => row.Id == tripod.Id).IsAvailable);
    }

    private static Task<Lab6Scenario> StartScenarioAsync() =>
        Lab6Scenario.StartAsync(DateOnly.FromDateTime(DateTime.Now));

    private static async Task<(StudentResponse Dani, Lab6Equipment Laptop, Lab6Equipment Tripod)>
        ReadCheckoutFixtureAsync(Lab6Scenario scenario)
    {
        var dani = Assert.Single(await scenario.GetJsonAsync<StudentResponse[]>(Api + "/students?search=ST-400"));
        var catalog = await scenario.GetCatalogAsync();
        return (dani, Assert.Single(catalog, item => item.EquipmentCode == "EQ-002"),
            Assert.Single(catalog, item => item.EquipmentCode == "EQ-006"));
    }
}
