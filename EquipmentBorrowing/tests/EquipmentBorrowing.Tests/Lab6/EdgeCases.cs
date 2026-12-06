using System.Net;
using EquipmentBorrowing.Desktop.Services;
using EquipmentBorrowing.Desktop.ViewModels;
using EquipmentBorrowing.Application.Services;
using Npgsql;

namespace EquipmentBorrowing.Tests.Lab6;

public sealed partial class Scenarios
{
    [Fact]
    public async Task E01_NormalizedUnique()
    {
        var before = Snapshot();
        var student = new { studentNumber = " st-100 ", fullName = "Duplicate" };
        var item = new { equipmentCode = " eq-001 ", name = "Duplicate" };
        await Call("POST", "students", 409, student);
        await Call("PUT", $"students/{S(2)}", 409, student);
        await Call("POST", "equipment", 409, item);
        await Call("PUT", $"equipment/{E(2)}", 409, item);
        foreach (var sql in new[]{
            """insert into "Students" ("StudentNumber","Name","IsAllowedToBorrow") values (' st-100 ','Duplicate',true)""",
            """insert into "Equipment" ("Identifier","Name","IsAvailable") values (' eq-001 ','Duplicate',true)"""})
            Assert.Equal(PostgresErrorCodes.UniqueViolation, Assert.Throws<PostgresException>(() => host.Sql(sql)).SqlState);
        Assert.Equal(before, Snapshot());
    }

    [Theory]
    [InlineData(3, false, 201)]
    [InlineData(1, true, 201)]
    [InlineData(3, true, 409)]
    public async Task E02_Limit(int s, bool batch, int status)
    {
        var before = Snapshot();
        if (batch) await Batch(s, [2, 6], status); else await Issue(s, 2, status);
        if (status == 409)
        {
            Assert.Equal(before, Snapshot());
            Assert.Equal(2, Count(s));
        }
        else
        {
            Assert.Equal(3, Count(s));
            Assert.False(Available(2));
            Assert.Equal(!batch, Available(6));
        }
    }

    [Fact]
    public async Task E03_Protocol()
    {
        var before = Snapshot();
        await Call("POST", "students", 400, "{");
        await Call("POST", "equipment", 400, new { name = "x", isAvailable = true });
        await Call("POST", "borrowings", 400, new { studentId = S(4), equipmentId = E(2), expectedReturnDate = day.ToString("yyyy-MM-dd") });
        await Call("POST", "checkout-requests", 400, new { studentId = S(4), equipmentIds = new[] { E(2), E(2) }, expectedReturnDate = due });
        await Get("borrowings?status=oops", 400);
        await Get("students/999999", 404);
        await Get("unknown", 404);
        await Call("DELETE", "students", 405);
        await Issue(2, 2, 409);
        Assert.Equal(before, Snapshot());
    }

    [Fact]
    public async Task E04_Rollback()
    {
        var before = Snapshot();
        host.Script("install-rollback-fault.sql");
        try
        {
            await Batch(4, [2, 6], 500);
            var witness = host.Sql("select last_value||':'||is_called from lab5_rollback_witness");
            output.WriteLine($"Second-insert witness={witness}; fresh active S4 loans={Count(4)}, E2 available={Available(2)}, E6 available={Available(6)}");
            Assert.Equal("1:true", witness);
            Assert.Equal(before, Snapshot());
            Assert.True(Available(2));
            Assert.True(Available(6));
            Assert.Equal(0, Count(4));
        }
        finally { host.Script("remove-rollback-fault.sql"); }
    }

    [Fact]
    public async Task E05_StaleActive()
    {
        Assert.True((bool)(await Get($"equipment/{E(2)}"))["isAvailable"]!);
        await Issue(4, 2);
        var before = Snapshot();
        await Batch(1, [2, 6], 409);
        var sql = $"""insert into "Borrowings" ("Id","StudentId","EquipmentId","DateBorrowed","ExpectedReturnDate","Status") values (gen_random_uuid(),{S(1)},{E(2)},current_date,current_date+2,0)""";
        Assert.Equal(PostgresErrorCodes.UniqueViolation, Assert.Throws<PostgresException>(() => host.Sql(sql)).SqlState);
        Assert.Equal("1", host.Sql($"select count(*) from \"Borrowings\" where \"EquipmentId\"={E(2)} and \"Status\"=0"));
        Assert.Equal(before, Snapshot());
        Assert.True(Available(6));
    }

    [Fact]
    public async Task E06_OptionalAndProtected()
    {
        var sp = $"students/{S(1)}";
        var ep = $"equipment/{E(1)}";
        await Call("PUT", sp, 200, new { studentNumber = "ST-100", fullName = "Ada", contact = "fixture" });
        await Call("PUT", ep, 200, new { equipmentCode = "EQ-001", name = "Camera", description = "fixture" });
        await Call("PUT", sp, 200, new { studentNumber = "ST-100", fullName = "Ada", contact = (string?)null });
        await Call("PUT", ep, 200, new { equipmentCode = "EQ-001", name = "Camera", description = (string?)null });
        Assert.True(bool.Parse(host.Sql($"select \"Contact\" is null from \"Students\" where \"Id\"={S(1)}")));
        Assert.True(bool.Parse(host.Sql($"select \"Description\" is null from \"Equipment\" where \"Id\"={E(1)}")));
        var before = Snapshot();
        await Call("PUT", sp, 400, new { studentNumber = "ST-100", fullName = " " });
        await Call("PUT", ep, 409, new { equipmentCode = "EQ-002", name = "Camera" });
        await Call("PUT", ep, 400, new { equipmentCode = "EQ-001", name = "Camera", isAvailable = true });
        Assert.False(Available(1));
        Assert.Equal(before, Snapshot());
    }

    private sealed class NetworkFault(bool forward) : DelegatingHandler(new HttpClientHandler())
    {
        public int Writes;
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            if (!forward) throw new HttpRequestException("Simulated disconnected transport");
            if (request.Method == HttpMethod.Get) return await base.SendAsync(request, token);
            Writes++;
            using var response = await base.SendAsync(request, token);
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            throw new HttpRequestException("Simulated lost acknowledgement after real commit");
        }
    }

    [Fact]
    public async Task E07_TransportAndCommitOutcome()
    {
        using var offline = new HttpClient(new NetworkFault(false)) { BaseAddress = host.Http.BaseAddress };
        var lost = await Assert.ThrowsAsync<Lab4Problem>(() => new EquipmentBorrowingApiClient(offline).StudentsAsync());
        output.WriteLine($"Unreachable API: {lost.Message}");
        Assert.Contains("No HTTP response", lost.Message);
        Assert.False(lost.Unknown);
        var before = Snapshot();
        host.Script("install-rollback-fault.sql");
        try
        {
            var failure = await Assert.ThrowsAsync<Lab4Problem>(() => new EquipmentBorrowingApiClient(host.Http).IssueAsync(S(4), [E(2), E(6)], day.AddDays(2), true));
            output.WriteLine($"Reachable failure: {failure.Message}");
            Assert.Contains("HTTP 500", failure.Message);
            Assert.False(failure.Unknown);
            Assert.DoesNotContain("Exception", failure.Message);
            Assert.Equal(before, Snapshot());
        }
        finally { host.Script("remove-rollback-fault.sql"); }
        var ack = new NetworkFault(true);
        using var http = new HttpClient(ack) { BaseAddress = host.Http.BaseAddress };
        var vm = new Lab4ViewModel(new EquipmentBorrowingApiClient(http));
        await vm.RefreshCommand.ExecuteAsync(null);
        vm.Borrower = vm.Students.Single(s => s.Id == S(4));
        vm.FirstItem = vm.Items.Single(e => e.Id == E(2));
        vm.DueDate = new DateTimeOffset(day.AddDays(2).ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
        await vm.IssueOneCommand.ExecuteAsync(null);
        output.WriteLine(vm.Feedback);
        Assert.Contains("unknown", vm.Feedback, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(1, ack.Writes);
        await vm.IssueOneCommand.ExecuteAsync(null);
        Assert.Equal(1, ack.Writes);
        output.WriteLine($"Fresh read after acknowledgement loss: active S4 loans={Count(4)}, E2 available={Available(2)}, transmitted writes={ack.Writes}");
        Assert.Equal(1, Count(4));
        Assert.False(Available(2));
        await vm.RefreshCommand.ExecuteAsync(null);
        Assert.False(vm.FeedbackFailure);
        Assert.True(vm.FeedbackSuccess);
        Assert.False(vm.Items.Single(e => e.Id == E(2)).Available);
        Assert.Equal(1, ack.Writes);
    }

    [Fact]
    public async Task E08_FreshStateAndRestart()
    {
        var s = (int)(await Call("POST", "students", 201, new { studentNumber = "ST-500", fullName = "Persistence Student" }))["id"]!;
        var e = (int)(await Call("POST", "equipment", 201, new { equipmentCode = "EQ-008", name = "Persistence Item" }))["id"]!;
        var l = await Call("POST", "borrowings", 201, new { studentId = s, equipmentId = e, expectedReturnDate = due });
        var id = Guid.Parse((string)l["id"]!);
        string Read() => host.Sql($"""select concat_ws('|',s."StudentNumber",e."Identifier",b."Status",e."IsAvailable",b."ActualReturnDate") from "Borrowings" b join "Students" s on s."Id"=b."StudentId" join "Equipment" e on e."Id"=b."EquipmentId" where b."Id"='{id}'""");
        output.WriteLine("Fresh issued row: " + Read());
        Assert.Equal("ST-500|EQ-008|0|f", Read());
        await Return(id.ToString());
        output.WriteLine("Fresh returned row: " + Read());
        Assert.Equal($"ST-500|EQ-008|1|t|{day:yyyy-MM-dd}", Read());
        var before = Snapshot();
        host.Restart();
        Assert.Equal("Persistence Student", (string?)(await Get($"students/{s}"))["fullName"]);
        Assert.True((bool)(await Get($"equipment/{e}"))["isAvailable"]!);
        Assert.Equal("Returned", (string?)(await Get($"borrowings/{id}"))["status"]);
        Assert.Equal(before, Snapshot());
    }
}
