using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Npgsql;
using Xunit.Abstractions;

namespace EquipmentBorrowing.Tests.Lab6;

[CollectionDefinition("Lab6", DisableParallelization = true)]
public class Lab6Collection : ICollectionFixture<ApiHost> { }

public sealed class ApiHost : IDisposable
{
    public readonly string Root = Environment.GetEnvironmentVariable("LAB6_ROOT")
        ?? throw new InvalidOperationException("Run python docs/lab6/run.py from the solution.");
    public readonly string Connection = Environment.GetEnvironmentVariable("EQUIPMENT_BORROWING_DB")!;
    public readonly HttpClient Http = new();
    private Process? process;
    public ApiHost()
    {
        var db = new NpgsqlConnectionStringBuilder(Connection);
        if (db.Database != "equipment_borrowing_lab5_test" || db.Host != "127.0.0.1" ||
            db.Username != "lab6" || db.Port.ToString() != Environment.GetEnvironmentVariable("LAB6_PORT"))
            throw new InvalidOperationException("Private runner database required.");
        Http.BaseAddress = new Uri($"http://127.0.0.1:{Environment.GetEnvironmentVariable("LAB6_API_PORT")}/api/v1/");
        Start();
    }
    private void Start()
    {
        var info = new ProcessStartInfo("dotnet") { UseShellExecute = false, CreateNoWindow = true };
        info.Environment["DOTNET_ENVIRONMENT"] = "Lab6Verification";
        info.ArgumentList.Add(Path.Combine(Root, "src/EquipmentBorrowing.Api/bin/Debug/net10.0/EquipmentBorrowing.Api.dll"));
        info.ArgumentList.Add("--urls");
        info.ArgumentList.Add(Http.BaseAddress!.GetLeftPart(UriPartial.Authority));
        process = Process.Start(info)!;
        for (int i = 0; i < 100 && !process.HasExited; i++)
        {
            try { using var r = Http.GetAsync("/openapi/v1.json").GetAwaiter().GetResult(); if (r.IsSuccessStatusCode) return; }
            catch (HttpRequestException) { }
            Thread.Sleep(100);
        }
        throw new InvalidOperationException("API did not start.");
    }
    private void Stop() { if (process is { HasExited: false }) { process.Kill(); process.WaitForExit(); } process?.Dispose(); }
    public void Restart() { Stop(); Start(); }
    public void Dispose()
    {
        Stop();
        Http.Dispose();
    }
    public string Sql(string sql)
    {
        using var db = new NpgsqlConnection(Connection);
        db.Open();
        using var cmd = new NpgsqlCommand(sql, db);
        return cmd.ExecuteScalar()?.ToString() ?? "";
    }
    public void Script(string name)
    {
        var lines = File.ReadAllLines(Path.Combine(Root, "docs/lab5", name));
        Sql(string.Join("\n", lines.Where(x => !x.StartsWith('\\'))).Replace("CURRENT_DATE", "DATE '2026-11-10'"));
    }
}

[Collection("Lab6")]
public sealed partial class Scenarios : IAsyncLifetime
{
    private readonly ApiHost host;
    private readonly ITestOutputHelper output;
    private readonly Dictionary<string, int> ids = new();
    private readonly DateOnly day = new(2026, 11, 10);
    private string due => day.AddDays(2).ToString("yyyy-MM-dd");
    public Scenarios(ApiHost host, ITestOutputHelper output) { this.host = host; this.output = output; }
    public async Task InitializeAsync()
    {
        host.Script("reset-test-data.sql");
        output.WriteLine($"Controlled application and fixture date D = {day:yyyy-MM-dd}");
        foreach (var x in (await Get("students")).AsArray()) ids[x!["studentNumber"]!.ToString()] = (int)x["id"]!;
        foreach (var x in (await Get("equipment")).AsArray()) ids[x!["equipmentCode"]!.ToString()] = (int)x["id"]!;
    }
    public Task DisposeAsync() => Task.CompletedTask;
    private int S(int n) => ids[$"ST-{n}00"];
    private int E(int n) => ids[$"EQ-{n:D3}"];
    private async Task<JsonNode> Call(string method, string path, int expected, object? body = null)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), path);
        if (body is string raw) request.Content = new StringContent(raw, System.Text.Encoding.UTF8, "application/json");
        else if (body != null) request.Content = JsonContent.Create(body);
        using var res = await host.Http.SendAsync(request);
        var text = await res.Content.ReadAsStringAsync();
        output.WriteLine($"{method} {path} => {(int)res.StatusCode} {text}");
        Assert.Equal(expected, (int)res.StatusCode);
        var node = JsonNode.Parse(text)!;
        if (expected >= 400)
        {
            Assert.False(string.IsNullOrWhiteSpace((string?)node["code"]));
            Assert.False(string.IsNullOrWhiteSpace((string?)node["message"]));
            Assert.Equal(2, node.AsObject().Count);
            Assert.DoesNotContain("Exception", text);
        }
        if (expected == 201 && path != "checkout-requests") Assert.Equal($"/api/v1/{path}/{node["id"]}", res.Headers.Location?.ToString());
        return node;
    }
    private Task<JsonNode> Get(string path, int code = 200) => Call("GET", path, code);
    private Task<JsonNode> Issue(int s, int e, int code = 201) => Call("POST", "borrowings", code, new { studentId = S(s), equipmentId = E(e), expectedReturnDate = due });
    private Task<JsonNode> Batch(int s, int[] items, int code = 201) => Call("POST", "checkout-requests", code, new { studentId = S(s), equipmentIds = items.Select(E), expectedReturnDate = due });
    private Task<JsonNode> Return(string id, int code = 200) => Call("POST", $"borrowings/{id}/return", code, new { });
    private string Snapshot() => string.Join("\n", new[] { "Students", "Equipment", "Borrowings" }.Select(t => host.Sql($"select json_agg(t order by t.\"Id\")::text from \"{t}\" t")));
    private bool Available(int n) => bool.Parse(host.Sql($"select \"IsAvailable\" from \"Equipment\" where \"Id\"={E(n)}"));
    private int Count(int s) => int.Parse(host.Sql($"select count(*) from \"Borrowings\" where \"StudentId\"={S(s)} and \"Status\"=0"));
    private static string[] Values(JsonNode rows, string key) => rows.AsArray().Select(x => x![key]!.ToString()).ToArray();
    private async Task<string> ActiveSeed() => (await Get($"equipment/{E(1)}/borrowings"))[0]!["id"]!.ToString();
}
