using GearKeeper.Core.DTOs;
using GearKeeper.Core.Interfaces;
using GearKeeper.Core.Models;

namespace GearKeeper.Core.Services;

public class EquipmentService : IEquipmentService
{
    public Task<EquipmentResponse> CreateAsync(CreateEquipmentRequest request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<EquipmentResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<EquipmentResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<EquipmentResponse?> UpdateAsync(int id, UpdateEquipmentRequest request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}