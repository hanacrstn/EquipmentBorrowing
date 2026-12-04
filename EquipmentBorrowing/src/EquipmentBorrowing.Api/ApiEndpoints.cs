using EquipmentBorrowing.Api.Contracts;
using EquipmentBorrowing.Application.Services;
using EquipmentBorrowing.Domain;

namespace EquipmentBorrowing.Api;

internal static class ApiEndpoints
{
    public static void Map(RouteGroupBuilder api)
    {
        api.MapGet("/equipment", async (string? available, Lab4Service s) =>
        {
            if (available is not null && !bool.TryParse(available, out _))
                throw new Lab4Problem("The available filter must be true or false.");
            return (await s.EquipmentAsync(bool.TryParse(available, out var only) && only)).Select(Item);
        });
        api.MapGet("/students", async (string? search, Lab4Service s) =>
        {
            var term = search?.Trim();
            return (await s.StudentsAsync()).Where(row => string.IsNullOrEmpty(term) ||
                row.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                row.Number.Contains(term, StringComparison.OrdinalIgnoreCase)).Select(StudentRowDto);
        });
        api.MapGet("/students/{id}", async (int id, Lab4Service s) => StudentRowDto(await FindStudent(s, id)));
        api.MapPost("/students", async (StudentInput body, Lab4Service s) =>
        {
            var result = StudentEntity(await s.SaveStudentRecordAsync(null, body.StudentNumber, body.FullName, body.Contact));
            return Results.Created($"/api/v1/students/{result.Id}", result);
        });
        api.MapPut("/students/{id}", async (int id, StudentInput body, Lab4Service s) =>
            StudentEntity(await s.SaveStudentRecordAsync(await FindStudent(s, id), body.StudentNumber, body.FullName, body.Contact)));
        api.MapPatch("/students/{id}/eligibility", async (int id, EligibilityInput body, Lab4Service s) =>
            StudentEntity(await s.SetEligibilityRecordAsync(await FindStudent(s, id),
                body.IsEligible ?? throw new Lab4Problem("isEligible is required."))));
        api.MapGet("/equipment/{id}", async (int id, Lab4Service s) => Item(await FindItem(s, id)));
        api.MapPost("/equipment", async (EquipmentInput body, Lab4Service s) =>
        {
            var result = ItemEntity(await s.SaveEquipmentRecordAsync(null, body.EquipmentCode, body.Name, body.Description));
            return Results.Created($"/api/v1/equipment/{result.Id}", result);
        });
        api.MapPut("/equipment/{id}", async (int id, EquipmentInput body, Lab4Service s) =>
            ItemEntity(await s.SaveEquipmentRecordAsync(await FindItem(s, id), body.EquipmentCode, body.Name, body.Description)));
        api.MapPost("/borrowings", async (IssueInput body, Lab4Service s) =>
        {
            var equipmentId = body.EquipmentId ?? throw new Lab4Problem("equipmentId is required.");
            var result = LoanEntity((await s.IssueRecordsAsync(body.StudentId, [equipmentId], body.ExpectedReturnDate, false)).Single());
            return Results.Created($"/api/v1/borrowings/{result.Id}", result);
        });
        api.MapPost("/checkout-requests", async (CheckoutInput body, Lab4Service s) =>
        {
            var result = await s.IssueRecordsAsync(body.StudentId, body.EquipmentIds ?? [],
                body.ExpectedReturnDate, true);
            return Results.Json(new CheckoutDto(result.Select(LoanEntity).ToArray()), statusCode: 201);
        });
        api.MapPost("/borrowings/{id}/return", async (Guid id, ReturnInput body, Lab4Service s) =>
            LoanEntity(await s.ReturnRecordAsync(id)));
        api.MapGet("/borrowings/{id}", async (Guid id, Lab4Service s) =>
            Loan((await s.LoansAsync(new(BorrowingId: id))).SingleOrDefault()
                ?? throw Missing("Borrowing")));
        api.MapGet("/borrowings", async (string? search, string? status, string? sort, string? direction, Lab4Service s) =>
        {
            var statusFilter = status switch
            {
                null or "All" => LoanStatusFilter.All,
                "Active" => LoanStatusFilter.Active,
                "Returned" => LoanStatusFilter.Returned,
                _ => throw new Lab4Problem("Unsupported status.")
            };
            var order = sort switch
            {
                null or "borrowedDate" => LoanSort.Checkout,
                "expectedReturnDate" => LoanSort.Due,
                _ => throw new Lab4Problem("Unsupported sort field.")
            };
            var descending = direction switch
            {
                null or "asc" => false,
                "desc" => true,
                _ => throw new Lab4Problem("Unsupported sort direction.")
            };
            return (await s.LoansAsync(new(search, statusFilter, order, descending))).Select(Loan);
        });
        api.MapGet("/students/{id}/borrowings", async (int id, Lab4Service s) =>
            (await s.LoansAsync(new(Descending: false, StudentId: id))).Select(Loan));
        api.MapGet("/equipment/{id}/borrowings", async (int id, Lab4Service s) =>
            (await s.LoansAsync(new(Descending: false, EquipmentId: id))).Select(Loan));
    }

    private static async Task<StudentRow> FindStudent(Lab4Service s, int id) =>
        (await s.StudentsAsync()).SingleOrDefault(row => row.Id == id) ?? throw Missing("Student");
    private static async Task<ItemRow> FindItem(Lab4Service s, int id) =>
        (await s.EquipmentAsync()).SingleOrDefault(row => row.Id == id) ?? throw Missing("Equipment");
    private static Lab4Problem Missing(string resource) =>
        new($"{resource} was not found.", kind: Lab4Error.Missing);

    private static StudentDto StudentRowDto(StudentRow row) =>
        new(row.Id, row.Number, row.Name, row.Contact, row.Allowed);
    private static StudentDto StudentEntity(Student student) =>
        new(student.Id, student.StudentNumber, student.Name, student.Contact, student.IsAllowedToBorrow);
    private static EquipmentDto Item(ItemRow row) =>
        new(row.Id, row.Code, row.Name, row.Description, row.Available);
    private static EquipmentDto ItemEntity(Equipment item) =>
        new(item.Id, item.Identifier, item.Name, item.Description, item.IsAvailable);
    private static BorrowingDto Loan(LoanRow row) =>
        new(row.Id, row.StudentId, row.EquipmentId, row.Checkout, row.Due, row.Returned,
            row.Status.ToString(), row.Student, row.Number, row.Item, row.Code);
    private static BorrowingDto LoanEntity(Borrowing row) =>
        new(row.Id, row.StudentId, row.EquipmentId, row.DateBorrowed, row.ExpectedReturnDate,
            row.ActualReturnDate, row.Status.ToString());
}
