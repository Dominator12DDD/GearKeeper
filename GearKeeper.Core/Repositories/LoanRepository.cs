using GearKeeper.Core.Data;
using GearKeeper.Core.Interfaces;
using GearKeeper.Core.Models;
using Microsoft.EntityFrameworkCore;
namespace GearKeeper.Core.Repositories;
public sealed class LoanRepository(GearKeeperDbContext db) : ILoanRepository
{
    public Task<List<Loan>> GetAllAsync(CancellationToken cancellationToken) =>
        db.Loans.AsNoTracking().OrderBy(loan => loan.Id).ToListAsync(cancellationToken);
    public Task<Loan?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        db.Loans.FirstOrDefaultAsync(loan => loan.Id == id, cancellationToken);
    public Task<bool> HasActiveLoanAsync(int equipmentId, CancellationToken cancellationToken) =>
        db.Loans.AnyAsync(loan => loan.EquipmentId == equipmentId && loan.ReturnedAt == null, cancellationToken);
    public async Task AddAsync(Loan loan, CancellationToken cancellationToken)
    {
        db.Loans.Add(loan);
        await db.SaveChangesAsync(cancellationToken);
    }
    public async Task SaveChangesAsync(CancellationToken cancellationToken) =>
        await db.SaveChangesAsync(cancellationToken);
}
