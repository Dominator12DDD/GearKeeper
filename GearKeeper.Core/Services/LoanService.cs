using GearKeeper.Core.DTOs;
using GearKeeper.Core.Exceptions;
using GearKeeper.Core.Interfaces;
using GearKeeper.Core.Models;
using Microsoft.EntityFrameworkCore;
namespace GearKeeper.Core.Services;
public sealed class LoanService(
    ILoanRepository loans,
    IEquipmentRepository equipment,
    IBorrowerRepository borrowers,
    TimeProvider clock) : ILoanService
{
    private const string AlreadyCheckedOut = "This equipment is already checked out.";

    public async Task<IReadOnlyList<LoanResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow();
        var items = await loans.GetAllAsync(cancellationToken);
        return items.Select(loan => ToResponse(loan, now)).ToList();
    }

    public async Task<LoanResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var loan = await loans.GetByIdAsync(id, cancellationToken);
        return loan is null ? null : ToResponse(loan, clock.GetUtcNow());
    }

    public async Task<LoanResponse> CreateAsync(CreateLoanRequest request, CancellationToken cancellationToken)
    {
        var checkedOutAt = clock.GetUtcNow();
        if (request.DueAt <= checkedOutAt)
            throw new InvalidRequestException("The due date must be after checkout.");

        if (await equipment.GetByIdAsync(request.EquipmentId, cancellationToken) is null)
            throw new ResourceNotFoundException($"Equipment {request.EquipmentId} was not found.");
        if (await borrowers.GetByIdAsync(request.BorrowerId, cancellationToken) is null)
            throw new ResourceNotFoundException($"Borrower {request.BorrowerId} was not found.");

        if (await loans.HasActiveLoanAsync(request.EquipmentId, cancellationToken))
            throw new ResourceConflictException(AlreadyCheckedOut);

        var loan = new Loan
        {
            EquipmentId = request.EquipmentId,
            BorrowerId = request.BorrowerId,
            CheckedOutAt = checkedOutAt,
            DueAt = request.DueAt
        };

        try
        {
            await loans.AddAsync(loan, cancellationToken);
        }
        catch (DbUpdateException)
        {
            // Two checkouts can pass the check above at the same time; the unique index on
            // active loans (see GearKeeperDbContext) lets only one win. Report the loser as a conflict.
            if (await loans.HasActiveLoanAsync(request.EquipmentId, cancellationToken))
                throw new ResourceConflictException(AlreadyCheckedOut);
            throw;
        }

        return ToResponse(loan, checkedOutAt);
    }

    public async Task<LoanResponse?> ReturnAsync(int id, CancellationToken cancellationToken)
    {
        var loan = await loans.GetByIdAsync(id, cancellationToken);
        if (loan is null) return null;
        if (loan.ReturnedAt is not null)
            throw new ResourceConflictException("This loan has already been returned.");

        var now = clock.GetUtcNow();
        loan.ReturnedAt = now;
        await loans.SaveChangesAsync(cancellationToken);
        return ToResponse(loan, now);
    }

    private static LoanResponse ToResponse(Loan loan, DateTimeOffset now) => new(
        loan.Id, loan.EquipmentId, loan.BorrowerId,
        loan.CheckedOutAt, loan.DueAt, loan.ReturnedAt,
        StatusOf(loan, now));

    private static string StatusOf(Loan loan, DateTimeOffset now) =>
        loan.ReturnedAt is not null ? LoanStatus.Returned
        : now > loan.DueAt ? LoanStatus.Overdue
        : LoanStatus.Active;
}
