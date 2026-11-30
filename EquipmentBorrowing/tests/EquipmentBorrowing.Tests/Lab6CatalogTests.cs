using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using EquipmentBorrowing.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EquipmentBorrowing.Tests;

public sealed class Lab6CatalogTests
{
    [Fact]
    public async Task U01_CatalogContainsExactItemsAndReturnsEmptyArray()
    {
        await using var scenario = await Lab6Scenario.StartAsync();
        var before = await scenario.EquipmentAsync();

        Assert.Equal(7, before.Length);
        Assert.Equal(7, before.Select(row => row.Id).Distinct().Count());
        Assert.All(before, row => Assert.NotEqual(Guid.Empty, row.Id));
        Assert.Equal(before, await scenario.GetCatalogAsync());
        Assert.Equal(before, await scenario.EquipmentAsync());

        await scenario.ExecuteAsync("""TRUNCATE "Borrowings", "Equipment" """);
        Assert.Empty(await scenario.GetCatalogAsync());
        Assert.Empty(await scenario.EquipmentAsync());
    }

    [Fact]
    public async Task U02_AvailabilityFilterExcludesBorrowedItemsAndReturnsEmptyArray()
    {
        await using var scenario = await Lab6Scenario.StartAsync();
        var before = await scenario.EquipmentAsync();
        var available = await scenario.GetCatalogAsync("?available=true");

        Assert.Equal(new[] { "EQ-002", "EQ-003", "EQ-006", "EQ-007" },
            available.Select(row => row.EquipmentCode));
        Assert.Equal(before.Where(row => row.IsAvailable), available);
        Assert.Equal(before, await scenario.EquipmentAsync());

        await scenario.ExecuteAsync("""UPDATE "Equipment" SET "IsActivelyBorrowed" = true""");
        Assert.Empty(await scenario.GetCatalogAsync("?available=true"));
        Assert.All(await scenario.EquipmentAsync(), row => Assert.False(row.IsAvailable));
    }
}

internal sealed record Lab6Equipment(Guid Id, string EquipmentCode, string Name, bool IsAvailable);

internal sealed class Lab6Scenario : IAsyncDisposable
{
    private readonly string adminConnection;
    private readonly string database;
    private readonly string connection;
    private Process? api;

    private Lab6Scenario(string adminConnection, string database)
    {
        this.adminConnection = adminConnection;
        this.database = database;
        connection = new NpgsqlConnectionStringBuilder(adminConnection)
        {
            Database = database,
            Pooling = false
        }.ConnectionString;
    }

    internal DateOnly Day { get; private init; }

    internal HttpClient Client { get; private set; } = new() { Timeout = TimeSpan.FromSeconds(15) };

    internal static async Task<Lab6Scenario> StartAsync(DateOnly? fixtureDay = null)
    {
        var setting = Environment.GetEnvironmentVariable("LAB6_POSTGRES_ADMIN");
        if (string.IsNullOrWhiteSpace(setting))
            throw new InvalidOperationException("Set LAB6_POSTGRES_ADMIN to a disposable loopback PostgreSQL server.");

        var admin = new NpgsqlConnectionStringBuilder(setting) { Pooling = false };
        if (admin.Host != "127.0.0.1" || admin.Port == 5432 || admin.Database != "postgres")
            throw new InvalidOperationException("Use a disposable server at 127.0.0.1 on a dedicated port and the postgres maintenance database.");

        var scenario = new Lab6Scenario(admin.ConnectionString, $"lab6_test_{Guid.NewGuid():N}")
        {
            Day = fixtureDay ?? new DateOnly(2030, 1, 15)
        };
        await ExecuteOnAsync(scenario.adminConnection, $"CREATE DATABASE {scenario.database}");
        try
        {
            var options = new DbContextOptionsBuilder<EquipmentBorrowingDbContext>()
                .UseNpgsql(scenario.connection).Options;
            await using (var context = new EquipmentBorrowingDbContext(options))
                await context.Database.MigrateAsync();

            await scenario.ExecuteAsync(SeedSqlFor(scenario.Day));
            await scenario.StartApiAsync();
            return scenario;
        }
        catch
        {
            await scenario.DisposeAsync();
            throw;
        }
    }

    private async Task StartApiAsync()
    {
        var start = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        start.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory, "EquipmentBorrowing.Api.dll"));
        start.ArgumentList.Add("--urls");
        start.ArgumentList.Add("http://127.0.0.1:0");
        start.Environment["EQUIPMENT_BORROWING_CONNECTION"] = connection;
        start.Environment["ASPNETCORE_ENVIRONMENT"] = "Production";

        var ready = new TaskCompletionSource<Uri>(TaskCreationOptions.RunContinuationsAsynchronously);
        var errors = new System.Collections.Concurrent.ConcurrentQueue<string>();
        api = new Process { StartInfo = start, EnableRaisingEvents = true };
        api.OutputDataReceived += (_, args) =>
        {
            var match = Regex.Match(args.Data ?? "", @"Now listening on: (http://127\.0\.0\.1:\d+)");
            if (match.Success)
                ready.TrySetResult(new Uri(match.Groups[1].Value));
        };
        api.ErrorDataReceived += (_, args) =>
        {
            if (args.Data is not null)
                errors.Enqueue(args.Data);
        };
        api.Exited += (_, _) => ready.TrySetException(
            new InvalidOperationException("Lab 6 API exited before it started listening."));
        api.Start();
        api.BeginOutputReadLine();
        api.BeginErrorReadLine();
        try
        {
            Client.BaseAddress = await ready.Task.WaitAsync(TimeSpan.FromSeconds(20));
        }
        catch (Exception error)
        {
            if (api.HasExited)
                api.WaitForExit();
            throw new InvalidOperationException(string.Join(Environment.NewLine, errors), error);
        }
    }

    internal async Task<T> GetJsonAsync<T>(string path) where T : class
    {
        using var response = await Client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        var value = await response.Content.ReadFromJsonAsync<T>();
        Assert.NotNull(value);
        return value;
    }

    internal async Task<string> BorrowingStateAsync()
    {
        await using var db = new NpgsqlConnection(connection);
        await db.OpenAsync();
        await using var command = new NpgsqlCommand("""
            SELECT jsonb_build_array(
                (SELECT jsonb_agg(to_jsonb(b) ORDER BY "BorrowId") FROM "Borrowings" b),
                (SELECT jsonb_agg(to_jsonb(e) ORDER BY "EquipmentId") FROM "Equipment" e),
                (SELECT jsonb_agg(to_jsonb(s) ORDER BY "StudentId") FROM "Students" s)
            )::text
            """, db);
        return (string)(await command.ExecuteScalarAsync())!;
    }

    internal async Task<Lab6Equipment[]> GetCatalogAsync(string query = "")
    {
        using var response = await Client.GetAsync("/api/v1/equipment" + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        var rows = await response.Content.ReadFromJsonAsync<Lab6Equipment[]>();
        Assert.NotNull(rows);
        return rows.OrderBy(row => row.EquipmentCode, StringComparer.Ordinal).ToArray();
    }

    internal async Task<Lab6Equipment[]> EquipmentAsync()
    {
        await using var db = new NpgsqlConnection(connection);
        await db.OpenAsync();
        await using var command = new NpgsqlCommand(
            """SELECT "PublicId", "EquipmentId", "Name", NOT "IsActivelyBorrowed" FROM "Equipment" ORDER BY "EquipmentId" """,
            db);
        await using var reader = await command.ExecuteReaderAsync();
        var rows = new List<Lab6Equipment>();
        while (await reader.ReadAsync())
            rows.Add(new(reader.GetGuid(0), reader.GetString(1), reader.GetString(2), reader.GetBoolean(3)));
        return rows.ToArray();
    }

    internal Task ExecuteAsync(string sql) => ExecuteOnAsync(connection, sql);

    private static async Task ExecuteOnAsync(string connection, string sql)
    {
        await using var db = new NpgsqlConnection(connection);
        await db.OpenAsync();
        await using var command = new NpgsqlCommand(sql, db);
        await command.ExecuteNonQueryAsync();
    }

    internal async Task RestartApiAsync()
    {
        await StopApiAsync();
        Client.Dispose();
        Client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        await StartApiAsync();
    }

    private async Task StopApiAsync()
    {
        if (api is null)
            return;

        using (api)
        {
            if (!api.HasExited)
            {
                api.Kill(entireProcessTree: true);
                await api.WaitForExitAsync();
            }
        }
        api = null;
    }

    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await StopApiAsync();
        await ExecuteOnAsync(adminConnection, $"DROP DATABASE {database}");
    }

    private static string SeedSqlFor(DateOnly day)
    {
        var baseline = new DateOnly(2030, 1, 15);
        return Regex.Replace(SeedSql, @"2030-01-\d{2}(?=T12:00Z)", match =>
        {
            var date = DateOnly.ParseExact(match.Value, "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture);
            return day.AddDays(date.DayNumber - baseline.DayNumber)
                .ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        });
    }

    private const string SeedSql = """
        INSERT INTO "Students" ("StudentId", "Name", "IsAuthorized", "PublicId") VALUES
            ('ST-100', 'Ada', true, gen_random_uuid()),
            ('ST-200', 'Ben', false, gen_random_uuid()),
            ('ST-300', 'Cara', true, gen_random_uuid()),
            ('ST-400', 'Dani', true, gen_random_uuid());
        INSERT INTO "Equipment" ("EquipmentId", "Name", "IsActivelyBorrowed", "PublicId") VALUES
            ('EQ-001', 'Camera', true, gen_random_uuid()),
            ('EQ-002', 'Laptop', false, gen_random_uuid()),
            ('EQ-003', 'Projector', false, gen_random_uuid()),
            ('EQ-004', 'Tablet', true, gen_random_uuid()),
            ('EQ-005', 'Microphone', true, gen_random_uuid()),
            ('EQ-006', 'Tripod', false, gen_random_uuid()),
            ('EQ-007', 'Speaker', false, gen_random_uuid());
        INSERT INTO "Borrowings"
            ("BorrowId", "StudentId", "EquipmentId", "BorrowDate", "ReturnDate", "ReturnedAt", "Status") VALUES
            ('loan-01', 'ST-100', 'EQ-001', '2030-01-06T12:00Z', '2030-01-14T12:00Z', NULL, 0),
            ('loan-03', 'ST-100', 'EQ-003', '2030-01-07T12:00Z', '2030-01-17T12:00Z', '2030-01-13T12:00Z', 1),
            ('loan-04', 'ST-300', 'EQ-004', '2030-01-08T12:00Z', '2030-01-17T12:00Z', NULL, 0),
            ('loan-05', 'ST-300', 'EQ-005', '2030-01-08T12:00Z', '2030-01-17T12:00Z', NULL, 0);
        """;
}
