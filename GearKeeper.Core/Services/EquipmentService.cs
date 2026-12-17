using GearKeeper.Core.DTOs;
using GearKeeper.Core.Interfaces;
using GearKeeper.Core.Models;
namespace GearKeeper.Core.Services;
public sealed class EquipmentService(IEquipmentRepository repository) : IEquipmentService
{
    public async Task<IReadOnlyList<EquipmentResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var items = await repository.GetAllAsync(cancellationToken);
        return items.Select(ToResponse).ToList();
    }

    public async Task<EquipmentResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var item = await repository.GetByIdAsync(id, cancellationToken);
        return item is null ? null : ToResponse(item);
    }

    public async Task<EquipmentResponse> CreateAsync(CreateEquipmentRequest request, CancellationToken cancellationToken)
    {
        var item = new Equipment
        {
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            Condition = request.Condition.Trim()
        };
        await repository.AddAsync(item, cancellationToken);
        return ToResponse(item);
    }

    public async Task<EquipmentResponse?> UpdateAsync(int id, UpdateEquipmentRequest request, CancellationToken cancellationToken)
    {
        var item = await repository.GetByIdAsync(id, cancellationToken);
        if (item is null) return null;

        item.Name = request.Name.Trim();
        item.Description = request.Description.Trim();
        item.Condition = request.Condition.Trim();
        await repository.SaveChangesAsync(cancellationToken);
        return ToResponse(item);
    }

    private static EquipmentResponse ToResponse(Equipment item) =>
        new(item.Id, item.Name, item.Description, item.Condition);
}
