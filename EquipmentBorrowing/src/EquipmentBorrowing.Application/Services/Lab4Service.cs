using EquipmentBorrowing.Domain;

namespace EquipmentBorrowing.Application.Services;

public sealed partial class Lab4Service
{
    private readonly ILab4Repository repository;

    private readonly TimeProvider clock;

    public Lab4Service(ILab4Repository repository, TimeProvider? clock = null)
    {
        this.repository = repository;
        this.clock = clock ?? TimeProvider.System;
    }
    public Task<IReadOnlyList<StudentRow>> StudentsAsync() => repository.StudentsAsync();
    public Task<IReadOnlyList<ItemRow>> EquipmentAsync(bool onlyAvailable = false) =>
        repository.EquipmentAsync(onlyAvailable);

    public async Task<string> SaveStudentAsync(StudentRow? selected, string? numberInput, string? nameInput,
        string? contactInput, bool? allowed = null) =>
        $"Saved student {(await SaveStudentRecordAsync(selected, numberInput, nameInput, contactInput, allowed)).StudentNumber}.";

    public Task<Student> SaveStudentRecordAsync(StudentRow? selected, string? numberInput,
        string? nameInput, string? contactInput, bool? allowed = null)
    {
        var number = Required(numberInput, "Student number");
        var name = Required(nameInput, "Full name");
        if (selected is null && contactInput is { Length: > 0 } &&
            string.IsNullOrWhiteSpace(contactInput))
            throw new Lab4Problem("Enter a nonblank contact or leave it empty.");
        var contact = Optional(contactInput);

        return repository.WriteAsync(async session =>
        {
            var student = selected is null ? null : await CurrentStudentAsync(session, selected);
            if (await session.NumberTakenAsync(number, selected?.Id))
                throw new Lab4Problem("That student number already exists.", kind: Lab4Error.Conflict);
            if (student is null)
            {
                student = new Student(number, name, contact);
                session.AddStudent(student);
            }
            else
            {
                student.ChangeDetails(number, name, contact);
                if (allowed is true)
                    student.Reinstate();
                else if (allowed is false)
                    student.Suspend();
            }

            return student;
        });
    }

    public async Task<string> SetEligibilityAsync(StudentRow? selected, bool allowed) =>
        (await SetEligibilityRecordAsync(selected, allowed)).IsAllowedToBorrow ? "Student is now eligible." : "Student is now restricted.";

    public Task<Student> SetEligibilityRecordAsync(StudentRow? selected, bool allowed)
    {
        if (selected is null)
            throw new Lab4Problem("Select a student first.");

        return repository.WriteAsync(async session =>
        {
            var student = await CurrentStudentAsync(session, selected);
            if (student.IsAllowedToBorrow == allowed)
                return student;
            if (allowed)
                student.Reinstate();
            else
                student.Suspend();
            return student;
        });
    }

    public async Task<string> SaveEquipmentAsync(ItemRow? selected, string? codeInput, string? nameInput,
        string? descriptionInput) =>
        $"Saved equipment {(await SaveEquipmentRecordAsync(selected, codeInput, nameInput, descriptionInput)).Identifier}.";

    public Task<Equipment> SaveEquipmentRecordAsync(ItemRow? selected, string? codeInput,
        string? nameInput, string? descriptionInput)
    {
        var code = Required(codeInput, "Equipment identifier");
        var name = Required(nameInput, "Equipment name");
        var description = Optional(descriptionInput);

        return repository.WriteAsync(async session =>
        {
            var item = selected is null ? null : await session.ItemAsync(selected.Id);
            if (selected is not null && item is null)
                throw new Lab4Problem("Equipment no longer exists.", kind: Lab4Error.Missing);
            if (selected is not null && item!.Version != selected.Version)
                throw new Lab4Problem("That item changed or is missing. Select it again.", refresh: true, kind: Lab4Error.Conflict);
            if (await session.CodeTakenAsync(code, selected?.Id))
                throw new Lab4Problem("That equipment identifier already exists.", kind: Lab4Error.Conflict);
            if (item is null)
            {
                item = new Equipment(code, name, description);
                session.AddItem(item);
            }
            else
                item.ChangeDetails(code, name, description);

            return item;
        });
    }

    private static async Task<Student> CurrentStudentAsync(ILab4WriteSession session, StudentRow selected)
    {
        var student = await session.StudentAsync(selected.Id);
        if (student is null)
            throw new Lab4Problem("Student no longer exists.", kind: Lab4Error.Missing);
        if (student.Version != selected.Version)
            throw new Lab4Problem("That student changed or is missing. Select again.", refresh: true, kind: Lab4Error.Conflict);
        return student;
    }

    private static string Required(string? input, string label) =>
        Optional(input) ?? throw new Lab4Problem($"{label} is required.");

    private static string? Optional(string? input) =>
        string.IsNullOrWhiteSpace(input) ? null : input.Trim();
}