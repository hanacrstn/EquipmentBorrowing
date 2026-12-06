using System.Text.Json.Nodes;
namespace EquipmentBorrowing.Tests.Lab6;

public sealed partial class Scenarios
{
    [Fact]
    public async Task U01_Catalog()
    {
        var before = Snapshot();
        var rows = (await Get("equipment")).AsArray();
        string[] names = ["Camera", "Laptop", "Projector", "Tablet", "Microphone", "Tripod", "Speaker"];
        Assert.Equal(7, rows.Count);
        for (int i = 1; i <= 7; i++)
        {
            var row = rows.Single(x => (int)x!["id"]! == E(i))!;
            Assert.Equal(names[i - 1], (string?)row["name"]);
            Assert.Equal(i is 2 or 3 or 6 or 7, (bool)row["isAvailable"]!);
        }
        Assert.Equal(before, Snapshot());
        host.Sql("delete from \"Borrowings\"; delete from \"Equipment\"");
        Assert.Empty((await Get("equipment")).AsArray());
    }

    [Fact]
    public async Task U02_Available()
    {
        Assert.Equal(new[] { "EQ-002", "EQ-003", "EQ-006", "EQ-007" }, Values(await Get("equipment?available=true"), "equipmentCode").Order());
        host.Sql("update \"Equipment\" set \"IsAvailable\"=false");
        Assert.Empty((await Get("equipment?available=true")).AsArray());
    }

    [Fact]
    public async Task U03_Issue()
    {
        var loan = await Issue(4, 2);
        var row = await Get($"borrowings/{loan["id"]}");
        Assert.Equal((string?)loan["id"], (string?)row["id"]);
        Assert.Equal(day.ToString("yyyy-MM-dd"), (string?)row["borrowedDate"]);
        Assert.Equal(due, (string?)row["expectedReturnDate"]);
        Assert.Equal("Active", (string?)row["status"]);
        Assert.Equal(S(4), (int)row["studentId"]!);
        Assert.Equal(E(2), (int)row["equipmentId"]!);
        Assert.Equal(1, Count(4));
        Assert.False(Available(2));
    }

    [Fact]
    public async Task U04_Active()
    {
        var before = Snapshot();
        var rows = (await Get("borrowings?status=Active")).AsArray();
        Assert.Equal(new[] { "ST-100/EQ-001", "ST-300/EQ-004", "ST-300/EQ-005" },
            rows.Select(x => $"{x!["studentNumber"]}/{x["equipmentCode"]}").Order());
        Assert.All(rows, x => Assert.Equal("Active", (string?)x!["status"]));
        var activeIds = host.Sql("""select string_agg("Id"::text, ',' order by "Id") from "Borrowings" where "Status"=0""");
        Assert.Equal(activeIds.Split(','), Values(rows, "id").Order());
        Assert.Equal(before, Snapshot());
    }

    [Fact]
    public async Task U05_Return()
    {
        var id = await ActiveSeed();
        await Return(id);
        var row = await Get($"borrowings/{id}");
        Assert.Equal("Returned", (string?)row["status"]);
        Assert.Equal(id, (string?)row["id"]);
        Assert.Equal(day.ToString("yyyy-MM-dd"), (string?)row["returnedDate"]);
        Assert.True(Available(1));
        var before = Snapshot();
        await Return(id, 409);
        Assert.Equal(before, Snapshot());
    }

    [Fact]
    public async Task U06_Batch()
    {
        var rows = (await Batch(4, [2, 6]))["borrowings"]!;
        Assert.Equal(2, Values(rows, "id").Distinct().Count());
        Assert.Equal(new[] { E(2), E(6) }.Order(), rows.AsArray().Select(x => (int)x!["equipmentId"]!).Order());
        foreach (var row in rows.AsArray())
        {
            Assert.Equal(S(4), (int)row!["studentId"]!);
            Assert.Equal("1", host.Sql($"select count(*) from \"Borrowings\" where \"Id\"='{Guid.Parse((string)row["id"]!)}' and \"StudentId\"={S(4)} and \"EquipmentId\"={(int)row["equipmentId"]!} and \"Status\"=0"));
        }
        Assert.False(Available(2));
        Assert.False(Available(6));
    }

    [Fact]
    public async Task U07_StudentHistory()
    {
        await Get($"students/{S(1)}");
        var rows = (await Get($"students/{S(1)}/borrowings")).AsArray();
        Assert.Equal(2, rows.Count);
        Assert.All(rows, r => Assert.Equal(S(1), (int)r!["studentId"]!));
        var a = rows.Single(r => (int)r!["equipmentId"]! == E(1))!;
        var b = rows.Single(r => (int)r!["equipmentId"]! == E(3))!;
        Assert.Equal("Active", (string?)a["status"]);
        Assert.Equal(day.AddDays(-1).ToString("yyyy-MM-dd"), (string?)a["expectedReturnDate"]);
        Assert.Equal("Returned", (string?)b["status"]);
        Assert.Equal(day.AddDays(-2).ToString("yyyy-MM-dd"), (string?)b["returnedDate"]);
        Assert.Empty((await Get($"students/{S(4)}/borrowings")).AsArray());
        await Get("students/999999/borrowings", 404);
    }

    [Fact]
    public async Task U08_ItemHistory()
    {
        foreach (var n in new[] { 1, 3 })
        {
            await Get($"equipment/{E(n)}");
            var row = Assert.Single((await Get($"equipment/{E(n)}/borrowings")).AsArray())!;
            Assert.Equal(S(1), (int)row["studentId"]!);
            Assert.Equal(E(n), (int)row["equipmentId"]!);
            Assert.Equal(n == 1 ? "Active" : "Returned", (string?)row["status"]);
        }
        Assert.Empty((await Get($"equipment/{E(2)}/borrowings")).AsArray());
        await Get("equipment/999999/borrowings", 404);
    }

    [Fact]
    public async Task U09_SearchSort()
    {
        var before = Snapshot();
        var seed = (await Get("borrowings")).AsArray();
        Assert.Equal(4, seed.Count);
        foreach (var (q, codes) in new (string, string[])[]{
            ("search=dA",["EQ-001","EQ-003"]),("search=t-30",["EQ-004","EQ-005"]),("search=oJeC",["EQ-003"]),
            ("status=Active",["EQ-001","EQ-004","EQ-005"]),("status=Returned",["EQ-003"]),
            ("search=ada&status=Returned&sort=expectedReturnDate&direction=desc",["EQ-003"]),("search=zzzz",[])})
            Assert.Equal(codes, Values(await Get("borrowings?" + q), "equipmentCode").Order());
        foreach (var key in new[] { "borrowedDate", "expectedReturnDate" })
            foreach (var direction in new[] { "asc", "desc" })
            {
                var sorted = direction == "asc" ? seed.OrderBy(x => (string?)x![key]) : seed.OrderByDescending(x => (string?)x![key]);
                Assert.Equal(sorted.ThenBy(x => (string?)x!["id"], StringComparer.Ordinal).Select(x => (string?)x!["id"]),
                    Values(await Get($"borrowings?sort={key}&direction={direction}"), "id"));
            }
        Assert.Equal(seed.ToJsonString(), (await Get("borrowings?status=All&sort=borrowedDate&direction=asc")).ToJsonString());
        Assert.Equal(before, Snapshot());
    }

    [Fact]
    public async Task U12_RegisterStudent()
    {
        var data = new { studentNumber = "ST-500", fullName = "Test Student", contact = (string?)null };
        var row = await Call("POST", "students", 201, data);
        Assert.True((int)row["id"]! > 0);
        Assert.True((bool)row["isEligible"]!);
        Assert.Null(row["contact"]);
        Assert.Equal(row.ToJsonString(), (await Get($"students/{row["id"]}")).ToJsonString());
        Assert.Equal("Test Student", host.Sql("select \"Name\" from \"Students\" where \"StudentNumber\"='ST-500'"));
    }

    [Fact]
    public async Task U13_EditStudent()
    {
        var path = $"students/{S(1)}";
        Assert.Equal(S(1), (int)Assert.Single((await Get("students?search=ST-100")).AsArray())!["id"]!);
        Assert.Empty((await Get("students?search=ZZZZ")).AsArray());
        await Get(path);
        var history = Values(await Get(path + "/borrowings"), "id");
        var row = await Call("PUT", path, 200, new { studentNumber = "ST-100", fullName = "Ada Edited", contact = "fixture@example.test" });
        Assert.Equal("Ada Edited", (string?)row["fullName"]);
        Assert.Equal(S(1), (int)row["id"]!);
        Assert.Equal(history, Values(await Get(path + "/borrowings"), "id"));
        Assert.Equal("fixture@example.test", host.Sql($"select \"Contact\" from \"Students\" where \"Id\"={S(1)}"));
    }

    [Fact]
    public async Task U14_Eligibility()
    {
        var id = await ActiveSeed();
        var path = $"students/{S(1)}/eligibility";
        await Call("PATCH", path, 200, new { isEligible = false });
        var before = Snapshot();
        await Issue(1, 2, 409);
        Assert.Equal(before, Snapshot());
        Assert.Equal("Active", (string?)(await Get("borrowings/" + id))["status"]);
        await Return(id);
        await Call("PATCH", path, 200, new { isEligible = true });
        await Issue(1, 2);
        Assert.Equal("Returned", (string?)(await Get("borrowings/" + id))["status"]);
        Assert.Equal(1, Count(1));
    }

    [Fact]
    public async Task U15_RegisterEquipment()
    {
        var row = await Call("POST", "equipment", 201, new { equipmentCode = "EQ-008", name = "Stand" });
        Assert.True((bool)row["isAvailable"]!);
        Assert.Equal(row.ToJsonString(), (await Get($"equipment/{row["id"]}")).ToJsonString());
        var before = Snapshot();
        await Call("POST", "equipment", 409, new { equipmentCode = "EQ-001", name = "Other" });
        Assert.Equal(before, Snapshot());
        Assert.Equal("1", host.Sql("select count(*) from \"Equipment\" where \"Identifier\"='EQ-008' and \"IsAvailable\""));
    }

    [Fact]
    public async Task U16_EditEquipment()
    {
        var id = await ActiveSeed();
        var path = $"equipment/{E(1)}";
        await Call("PUT", path, 200, new { equipmentCode = "EQ-001", name = "Edited camera", description = "Fixture" });
        var row = await Get(path);
        Assert.Equal(E(1), (int)row["id"]!);
        Assert.Equal("Edited camera", (string?)row["name"]);
        Assert.False(Available(1));
        Assert.Equal(id, (string?)(await Get(path + "/borrowings"))[0]!["id"]);
    }
}
