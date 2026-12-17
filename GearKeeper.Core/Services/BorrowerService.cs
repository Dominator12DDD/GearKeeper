using GearKeeper.Core.DTOs;
using GearKeeper.Core.Interfaces;
using GearKeeper.Core.Models;
namespace GearKeeper.Core.Services;
public sealed class BorrowerService(IBorrowerRepository repository) : IBorrowerService
{
    public async Task<IReadOnlyList<BorrowerResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var borrowers = await repository.GetAllAsync(cancellationToken);
        return borrowers.Select(ToResponse).ToList();
    }

    public async Task<BorrowerResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var borrower = await repository.GetByIdAsync(id, cancellationToken);
        return borrower is null ? null : ToResponse(borrower);
    }

    public async Task<BorrowerResponse> CreateAsync(CreateBorrowerRequest request, CancellationToken cancellationToken)
    {
        var borrower = new Borrower
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim()
        };
        await repository.AddAsync(borrower, cancellationToken);
        return ToResponse(borrower);
    }

    private static BorrowerResponse ToResponse(Borrower borrower) =>
        new(borrower.Id, borrower.Name, borrower.Email);
}
