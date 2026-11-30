using System.Net;
using EquipmentBorrowing.Api.Controllers;
using EquipmentBorrowing.Desktop.Services;
using static EquipmentBorrowing.Tests.Lab6BorrowingWriteTests;

namespace EquipmentBorrowing.Tests;

public sealed class Lab6TransportTests
{
    [Fact]
    public async Task E07a_UnreachableApiProducesNoResponseAndNoRetry()
    {
        using var handler = new ObservedTransport();
        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://127.0.0.1/api/v1/") };
        var operations = new HttpEquipmentBorrowingOperations(client);
        var failure = await Assert.ThrowsAsync<ApiFailure>(() => operations.BorrowAsync(
            Guid.NewGuid().ToString(), Guid.NewGuid().ToString()));
        Assert.Equal("No API response. Refresh to verify the outcome before retrying.", failure.Message);
        Assert.Equal(1, handler.Calls);
        Assert.Null(handler.ReceivedStatus);
    }

    [Fact]
    public async Task E07b_ReachableServerErrorProducesSafeFeedbackAndPreservesState()
    {
        await using var scenario = await Lab6Scenario.StartAsync(DateOnly.FromDateTime(DateTime.Now));
        var (student, items) = await GetInputsAsync(scenario);
        var before = await scenario.BorrowingStateAsync();
        await scenario.ExecuteAsync("""
            CREATE FUNCTION lab6_reject_write() RETURNS trigger LANGUAGE plpgsql AS $$
            BEGIN
                RAISE EXCEPTION 'Lab 6 intentional test fault';
            END;
            $$;
            CREATE CONSTRAINT TRIGGER lab6_reject_write
                AFTER INSERT ON "Borrowings" DEFERRABLE INITIALLY DEFERRED
                FOR EACH ROW EXECUTE FUNCTION lab6_reject_write();
            """);

        using var handler = new ObservedTransport(new HttpClientHandler());
        using var client = new HttpClient(handler) { BaseAddress = new Uri(scenario.Client.BaseAddress!, "/api/v1/") };
        var operations = new HttpEquipmentBorrowingOperations(client);
        var failure = await Assert.ThrowsAsync<ApiFailure>(() =>
            operations.CheckoutMultipleAsync(student, items, scenario.Day.AddDays(2)));
        Assert.Equal("The API returned a server error. Refresh to verify the outcome before retrying.", failure.Message);
        Assert.Equal(HttpStatusCode.InternalServerError, handler.ReceivedStatus);
        Assert.Equal(1, handler.Calls);
        Assert.Equal(before, await scenario.BorrowingStateAsync());
    }

    [Fact]
    public async Task E07c_LostCheckoutResponseRequiresReadbackWithoutRetry()
    {
        await using var scenario = await Lab6Scenario.StartAsync(DateOnly.FromDateTime(DateTime.Now));
        var (student, items) = await GetInputsAsync(scenario);
        var before = await SnapshotAsync(scenario);
        using var handler = new ObservedTransport(new HttpClientHandler(), discardResponse: true);
        using var client = new HttpClient(handler) { BaseAddress = new Uri(scenario.Client.BaseAddress!, "/api/v1/") };
        var operations = new HttpEquipmentBorrowingOperations(client);

        var failure = await Assert.ThrowsAsync<ApiFailure>(() =>
            operations.CheckoutMultipleAsync(student, items, scenario.Day.AddDays(2)));
        Assert.Equal("No API response. Refresh to verify the outcome before retrying.", failure.Message);
        Assert.Equal(HttpStatusCode.Created, handler.ReceivedStatus);
        Assert.Equal(1, handler.Calls);

        var after = await SnapshotAsync(scenario);
        Assert.Equal(before[0].GetArrayLength() + 2, after[0].GetArrayLength());
        foreach (var code in new[] { "EQ-002", "EQ-006" })
        {
            var saved = Assert.Single(after[0].EnumerateArray(),
                row => row.GetProperty("EquipmentId").GetString() == code);
            Assert.Equal("ST-400", saved.GetProperty("StudentId").GetString());
            Assert.Equal(0, saved.GetProperty("Status").GetInt32());
            Assert.False((await scenario.EquipmentAsync()).Single(item => item.EquipmentCode == code).IsAvailable);
        }
        Assert.Equal(1, handler.Calls);
    }

    private static async Task<(string Student, string[] Items)> GetInputsAsync(Lab6Scenario scenario)
    {
        var student = Assert.Single(await scenario.GetJsonAsync<StudentResponse[]>("/api/v1/students?search=ST-400"));
        var catalog = await scenario.GetCatalogAsync();
        return (student.Id.ToString(), [..catalog.Where(item => item.EquipmentCode is "EQ-002" or "EQ-006")
            .Select(item => item.Id.ToString())]);
    }

    private sealed class ObservedTransport : HttpMessageHandler
    {
        private readonly HttpMessageInvoker? upstream;
        private readonly bool discardResponse;
        internal int Calls { get; private set; }
        internal HttpStatusCode? ReceivedStatus { get; private set; }

        internal ObservedTransport(HttpMessageHandler? inner = null, bool discardResponse = false)
        {
            upstream = inner is null ? null : new HttpMessageInvoker(inner);
            this.discardResponse = discardResponse;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Calls++;
            if (upstream is null)
                throw new HttpRequestException(HttpRequestError.ConnectionError, "Simulated unreachable API");

            var response = await upstream.SendAsync(request, token);
            ReceivedStatus = response.StatusCode;
            if (!discardResponse)
                return response;
            response.Dispose();
            throw new HttpRequestException(HttpRequestError.ResponseEnded, "Simulated lost checkout response");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                upstream?.Dispose();
            base.Dispose(disposing);
        }
    }
}
