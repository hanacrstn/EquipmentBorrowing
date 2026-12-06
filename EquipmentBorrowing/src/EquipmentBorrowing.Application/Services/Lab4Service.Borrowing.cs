using EquipmentBorrowing.Domain;

namespace EquipmentBorrowing.Application.Services;

public sealed partial class Lab4Service
{
    public Task<IReadOnlyList<LoanRow>> LoansAsync(LoanCriteria criteria) =>
        repository.LoansAsync(criteria);

    public async Task<string> IssueAsync(int? studentId, IReadOnlyList<int> itemIds,
        DateOnly? due, bool multiple) => $"Issued {(await IssueRecordsAsync(studentId, itemIds, due, multiple)).Count} item(s).";

    public Task<List<Borrowing>> IssueRecordsAsync(int? studentId, IReadOnlyList<int> itemIds,
        DateOnly? due, bool multiple)
    {
        if (studentId is null)
            throw new Lab4Problem("Select a student.");
        if ((!multiple && itemIds.Count != 1) || (multiple && itemIds.Count < 2))
            throw new Lab4Problem(multiple ? "Select at least two items." : "Select one item.");
        if (itemIds.Distinct().Count() != itemIds.Count)
            throw new Lab4Problem("Choose each equipment item only once.");

        return repository.WriteAsync(async session =>
        {
            var checkout = DateOnly.FromDateTime(clock.GetLocalNow().Date);
            if (due is null || due.Value <= checkout)
                throw new Lab4Problem("Expected return must be later than checkout.");

            var student = await session.StudentAsync(studentId.Value)
                ?? throw new Lab4Problem("Student is missing. Select again.", refresh: true, kind: Lab4Error.Missing);
            if (!student.IsAllowedToBorrow)
                throw new Lab4Problem("This student is restricted from new borrowing.", refresh: true, kind: Lab4Error.Conflict);
            if (await session.ActiveCountAsync(student.Id) + itemIds.Count > 3)
                throw new Lab4Problem("The student may have at most three active items.", refresh: true, kind: Lab4Error.Conflict);

            var items = new List<Equipment>();
            foreach (var id in itemIds)
            {
                var item = await session.ItemAsync(id)
                    ?? throw new Lab4Problem("An item is missing. Select again.", refresh: true, kind: Lab4Error.Missing);
                if (!item.IsAvailable || await session.HasActiveItemAsync(id))
                    throw new Lab4Problem($"{item.Identifier} is unavailable.", refresh: true, kind: Lab4Error.Conflict);
                items.Add(item);
            }

            var results = new List<Borrowing>(items.Count);
            foreach (var item in items)
            {
                var loan = new Borrowing(Guid.NewGuid(), student.Id, item.Id, checkout, due.Value);
                session.AddBorrowing(loan);
                results.Add(loan);
                item.MarkAsBorrowed();
            }

            return results;
        });
    }

    public async Task<string> ReturnAsync(Guid? borrowingId)
    {
        await ReturnRecordAsync(borrowingId);
        return "Equipment returned.";
    }

    public Task<Borrowing> ReturnRecordAsync(Guid? borrowingId)
    {
        if (borrowingId is null)
            throw new Lab4Problem("Select an active borrowing to return.");

        return repository.WriteAsync(async session =>
        {
            var borrowing = await session.BorrowingAsync(borrowingId.Value)
                ?? throw new Lab4Problem("The borrowing is missing. Select again.", refresh: true, kind: Lab4Error.Missing);
            if (borrowing.Status != BorrowingStatus.Active)
                throw new Lab4Problem("This borrowing was already returned.", refresh: true, kind: Lab4Error.Conflict);
            var today = DateOnly.FromDateTime(clock.GetLocalNow().Date);
            if (today < borrowing.DateBorrowed)
                throw new Lab4Problem("Today's date precedes checkout. Check the system clock.");

            var item = await session.ItemAsync(borrowing.EquipmentId)
                ?? throw new Lab4Problem("The related equipment is missing.", refresh: true, kind: Lab4Error.Persistence);
            borrowing.MarkReturned(today);
            item.MarkAsAvailable();
            return borrowing;
        });
    }
}