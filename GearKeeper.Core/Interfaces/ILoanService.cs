using GearKeeper.Core.DTOs;
namespace GearKeeper.Core.Interfaces;
public interface ILoanService
{
    Task<IReadOnlyList<LoanResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<LoanResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);
    /// <exception cref="Exceptions.InvalidRequestException">The due date is not in the future.</exception>
    /// <exception cref="Exceptions.ResourceNotFoundException">The equipment or borrower does not exist.</exception>
    /// <exception cref="Exceptions.ResourceConflictException">The equipment is already checked out.</exception>
    Task<LoanResponse> CreateAsync(CreateLoanRequest request, CancellationToken cancellationToken);
    /// <returns>The updated loan, or null if no loan has that id.</returns>
    /// <exception cref="Exceptions.ResourceConflictException">The loan was already returned.</exception>
    Task<LoanResponse?> ReturnAsync(int id, CancellationToken cancellationToken);
}
