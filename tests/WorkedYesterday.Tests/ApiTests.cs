using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.MsSql;

namespace WorkedYesterday.Tests;

public sealed class SqlHost : IAsyncLifetime
{
    readonly string database = "WYTests_" + Guid.NewGuid().ToString("N");
    MsSqlContainer? container;
    WebApplicationFactory<Timeline>? server;
    const string Local = @"Server=(localdb)\MSSQLLocalDB;Integrated Security=True;TrustServerCertificate=True;Pooling=False";

    public async Task InitializeAsync()
    {
        var mode = Environment.GetEnvironmentVariable("WY_SQL") ??
            (OperatingSystem.IsWindows() ? "localdb" : "container");
        string connection;
        if (mode == "container")
        {
            container = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-CU14-ubuntu-22.04").Build();
            await container.StartAsync();
            connection = container.GetConnectionString();
        }
        else if (mode == "localdb" && OperatingSystem.IsWindows()) connection = Local;
        else throw new InvalidOperationException("Set WY_SQL to container or localdb (Windows only).");

        var sql = new SqlConnectionStringBuilder(connection) { InitialCatalog = database };
        server = new WebApplicationFactory<Timeline>().WithWebHostBuilder(builder =>
            builder.UseEnvironment("Development").UseSetting("ConnectionStrings:Journal", sql.ConnectionString));
        Assert.Equal(sql.ConnectionString, server.Services.GetRequiredService<IConfiguration>().GetConnectionString("Journal"));
    }

    public async Task<HttpClient> Session()
    {
        var client = server!.CreateClient();
        client.DefaultRequestHeaders.Add("X-Journal", "1");
        var response = await client.PostAsync("/api/session", null);
        response.EnsureSuccessStatusCode();
        client.DefaultRequestHeaders.Add("X-WY-CSRF", response.Headers.GetValues("X-WY-CSRF").Single());
        var cases = await response.Content.ReadFromJsonAsync<JsonElement[]>();
        Assert.NotNull(cases);
        Assert.Empty(cases);
        return client;
    }

    public async Task DisposeAsync()
    {
        if (server != null) await server.DisposeAsync();
        if (container != null) await container.DisposeAsync();
        else if (OperatingSystem.IsWindows())
        {
            // Only the fresh GUID database allocated by this fixture.
            await using var master = new SqlConnection(Local + ";Database=master");
            await master.OpenAsync();
            await using var drop = new SqlCommand($"DROP DATABASE IF EXISTS [{database}]", master);
            await drop.ExecuteNonQueryAsync();
        }
    }
}

public class ApiTests(SqlHost host) : IClassFixture<SqlHost>
{
    static async Task<JsonElement> Send(HttpClient client, object body, HttpStatusCode expected = HttpStatusCode.OK)
    {
        using var response = await client.PostAsJsonAsync("/api/case", body);
        Assert.Equal(expected, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore);
        var text = await response.Content.ReadAsStringAsync();
        return text.Length == 0 ? default : JsonSerializer.Deserialize<JsonElement>(text);
    }

    [Theory]
    [InlineData("live")]
    [InlineData("ready")]
    public async Task HealthChecksDoNotRequireJournalHeaders(string status)
    {
        using var client = await host.Session();
        client.DefaultRequestHeaders.Clear();
        using var response = await client.GetAsync("/health/" + status);
        response.EnsureSuccessStatusCode();
        Assert.Equal(status, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("status").GetString());
        Assert.True(response.Headers.CacheControl?.NoStore);
    }

    [Fact]
    public async Task BrowserRequestsRequireSameOriginAndSessionAntiforgeryToken()
    {
        using var c = await host.Session();
        c.DefaultRequestHeaders.Add("Origin", "https://other.invalid");
        using var rejected = await c.PostAsync("/api/session", null);
        Assert.Equal(HttpStatusCode.Forbidden, rejected.StatusCode);
        Assert.Contains("frame-ancestors 'none'", rejected.Headers.GetValues("Content-Security-Policy").Single());
        c.DefaultRequestHeaders.Remove("Origin");
        c.DefaultRequestHeaders.Remove("X-WY-CSRF");
        await Send(c, new { op = "demo", id = Guid.NewGuid() }, HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task SessionsCannotReadModifyOrDeleteEachOthersCases()
    {
        using var a = await host.Session();
        using var b = await host.Session();
        var id = Guid.NewGuid();
        await Send(a, new { op = "demo", id });
        foreach (var op in new[] { "read", "stop", "delete" })
            await Send(b, new { op, id, version = 1 }, HttpStatusCode.NotFound);
        await Send(b, new { op = "erase", id });
        await Send(b, new { op = "read", id }, HttpStatusCode.Unauthorized);
        Assert.Equal(1, (await Send(a, new { op = "read", id })).GetProperty("version").GetInt32());
    }

    [Fact]
    public async Task DuplicateCreateAndStaleWritesCannotDuplicateAnObservation()
    {
        using var c = await host.Session();
        var id = Guid.NewGuid();
        await Send(c, new { op = "demo", id });
        await Send(c, new { op = "demo", id });
        var undo = new { op = "undo", id, version = 1, ids = new[] { 2 } };
        await Send(c, undo);
        await Send(c, undo, HttpStatusCode.Conflict);
        await Send(c, new { op = "check", id, version = 2 });
        var done = await Send(c, new { op = "check", id, version = 3 });
        Assert.Equal(2, done.GetProperty("plan").GetProperty("winner").GetInt32());
        Assert.Equal(4, done.GetProperty("checks").GetArrayLength());
        await Send(c, new { op = "delete", id, version = 4 });
        await Send(c, new { op = "read", id }, HttpStatusCode.NotFound);
    }

    [Theory]
    [InlineData("gas smell")]
    [InlineData("sparking")]
    [InlineData("burning")]
    [InlineData("brakes")]
    [InlineData("steering")]
    [InlineData("medical symptoms")]
    [InlineData("breaker tripping")]
    public async Task HazardIsTerminal(string name)
    {
        using var c = await host.Session();
        var id = Guid.NewGuid();
        var t = await Send(c, new { op = "create", name, id, kind = "Other" });
        Assert.Equal("blocked", t.GetProperty("screen").GetString());
        Assert.Empty(t.GetProperty("plan").GetProperty("next").EnumerateArray());
        await Send(c, new { op = "safe", id, version = 1 }, HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task PendingAndStoppedCasesRejectActions()
    {
        using var c = await host.Session();
        var id = Guid.NewGuid();
        await Send(c, new { op = "create", name = "Printer", kind = "Printer", id });
        await Send(c, new { op = "check", version = 1, id }, HttpStatusCode.Conflict);
        await Send(c, new { op = "stop", version = 1, id });
        await Send(c, new { op = "undo", ids = new[] { 1 }, version = 2, id }, HttpStatusCode.Conflict);
        c.DefaultRequestHeaders.Remove("X-Journal");
        await Send(c, new { op = "read", id }, HttpStatusCode.Forbidden);
    }
}
