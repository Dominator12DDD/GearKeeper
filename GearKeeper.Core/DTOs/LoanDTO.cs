using System.ComponentModel.DataAnnotations;
namespace GearKeeper.Core.DTOs;
public static class LoanStatus
{
    public const string Active = "Active";
    public const string Overdue = "Overdue";
    public const string Returned = "Returned";
}
public sealed record LoanResponse(int Id, int EquipmentId, int BorrowerId,
    DateTimeOffset CheckedOutAt, DateTimeOffset DueAt, DateTimeOffset? ReturnedAt,
    string Status);
public sealed record CreateLoanRequest
{
    [Range(1, int.MaxValue)]
    public required int EquipmentId { get; init; }
    [Range(1, int.MaxValue)]
    public required int BorrowerId { get; init; }
    public required DateTimeOffset DueAt { get; init; }
}
