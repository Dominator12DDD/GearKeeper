using GearKeeper.Core.DTOs;
namespace GearKeeper.Core.Interfaces;
public interface IBorrowerService
{
    Task<IReadOnlyList<BorrowerResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<BorrowerResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<BorrowerResponse> CreateAsync(CreateBorrowerRequest request, CancellationToken cancellationToken);
}
