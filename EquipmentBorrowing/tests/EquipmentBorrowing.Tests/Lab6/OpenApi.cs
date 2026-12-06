using System.Text.Json.Nodes;
namespace EquipmentBorrowing.Tests.Lab6;

public sealed partial class Scenarios
{
    [Fact]
    public async Task OpenApiMatchesLab5Catalog()
    {
        var doc = await Get("/openapi/v1.json");
        Assert.Equal("/api/v1", (string?)doc["servers"]![0]!["url"]);
        var contracts = new (string method, string route, string input, string output, string statuses)[]{
            ("get","/equipment","","Equipment[]","200 400"),("get","/students","","Student[]","200 400"),
            ("get","/students/{id}","","Student","200 404"),("post","/students","StudentInput","Student","201 400 409"),
            ("put","/students/{id}","StudentInput","Student","200 400 404 409"),("patch","/students/{id}/eligibility","EligibilityInput","Student","200 400 404"),
            ("get","/equipment/{id}","","Equipment","200 404"),("post","/equipment","EquipmentInput","Equipment","201 400 409"),
            ("put","/equipment/{id}","EquipmentInput","Equipment","200 400 404 409"),("post","/borrowings","IssueInput","Borrowing","201 400 404 409"),
            ("post","/checkout-requests","CheckoutInput","Checkout","201 400 404 409"),("post","/borrowings/{id}/return","ReturnInput","Borrowing","200 404 409"),
            ("get","/borrowings/{id}","","Borrowing","200 404"),("get","/borrowings","","Borrowing[]","200 400"),
            ("get","/students/{id}/borrowings","","Borrowing[]","200 404"),("get","/equipment/{id}/borrowings","","Borrowing[]","200 404")};
        static string Schema(JsonNode schema) => schema["items"] is { } items ? Schema(items) + "[]" : schema["$ref"]!.ToString().Split('/').Last();
        Assert.Equal(16, doc["paths"]!.AsObject().Sum(p => p.Value!.AsObject().Count));
        for (int i = 0; i < contracts.Length; i++)
        {
            var (method, path, input, result, statuses) = contracts[i];
            var op = doc["paths"]![path]![method]!;
            Assert.Equal($"API-{i + 1:D2}", (string?)op["operationId"]);
            if (input != "") Assert.Equal(input, Schema(op["requestBody"]!["content"]!["application/json"]!["schema"]!));
            foreach (var status in (statuses + " 500").Split(' '))
            {
                var resp = op["responses"]![status]!;
                Assert.Equal(status[0] == '2' ? result : "Error", Schema(resp["content"]!["application/json"]!["schema"]!));
            }
            if (i is 3 or 7 or 9) Assert.NotNull(op["responses"]!["201"]!["headers"]!["Location"]);
        }
    }
}
