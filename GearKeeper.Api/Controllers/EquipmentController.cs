using GearKeeper.Core.DTOs;
using GearKeeper.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GearKeeper.Api.Controllers;

[ApiController]
[Route("api/equipment")]
public sealed class EquipmentController(IEquipmentService service) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("List all equipment")]
    [ProducesResponseType<IReadOnlyList<EquipmentResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<EquipmentResponse>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await service.GetAllAsync(cancellationToken));

    [HttpGet("{id:int}")]
    [EndpointSummary("Get one equipment item")]
    [ProducesResponseType<EquipmentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EquipmentResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var item = await service.GetByIdAsync(id, cancellationToken);
        if (item is null) return NotFoundProblem(id);
        return Ok(item);
    }

    [HttpPost]
    [EndpointSummary("Add equipment")]
    [ProducesResponseType<EquipmentResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EquipmentResponse>> Create(
        CreateEquipmentRequest request, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Update an equipment item")]
    [ProducesResponseType<EquipmentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EquipmentResponse>> Update(
        int id, UpdateEquipmentRequest request, CancellationToken cancellationToken)
    {
        var updated = await service.UpdateAsync(id, request, cancellationToken);
        if (updated is null) return NotFoundProblem(id);
        return Ok(updated);
    }

    private ObjectResult NotFoundProblem(int id) =>
        Problem(detail: $"Equipment {id} was not found.", statusCode: StatusCodes.Status404NotFound);
}
