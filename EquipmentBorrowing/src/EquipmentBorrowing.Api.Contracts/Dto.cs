namespace EquipmentBorrowing.Api.Contracts;

public sealed record StudentDto(int Id, string StudentNumber, string FullName, string? Contact, bool IsEligible);
public sealed record EquipmentDto(int Id, string EquipmentCode, string Name, string? Description, bool IsAvailable);
public sealed record BorrowingDto(Guid Id, int StudentId, int EquipmentId, DateOnly BorrowedDate,
    DateOnly ExpectedReturnDate, DateOnly? ReturnedDate, string Status,
    string? StudentName = null, string? StudentNumber = null,
    string? EquipmentName = null, string? EquipmentCode = null);
public sealed record StudentInput(string? StudentNumber, string? FullName, string? Contact);
public sealed record EquipmentInput(string? EquipmentCode, string? Name, string? Description);
public sealed record EligibilityInput(bool? IsEligible);
public sealed record IssueInput(int? StudentId, int? EquipmentId, DateOnly? ExpectedReturnDate);
public sealed record CheckoutInput(int? StudentId, int[]? EquipmentIds, DateOnly? ExpectedReturnDate);
public sealed record ReturnInput;
public sealed record CheckoutDto(BorrowingDto[] Borrowings);
public sealed record ApiError(string Code, string Message);
