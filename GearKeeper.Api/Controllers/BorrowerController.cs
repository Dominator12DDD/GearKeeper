using GearKeeper.Core.DTOs;
using GearKeeper.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GearKeeper.Api.Controllers;

[ApiController]
[Route("api/borrowers")]
public sealed class BorrowerController(IBorrowerService service) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("List all borrowers")]
    [ProducesResponseType<IReadOnlyList<BorrowerResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<BorrowerResponse>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await service.GetAllAsync(cancellationToken));

    [HttpGet("{id:int}")]
    [EndpointSummary("Get one borrower")]
    [ProducesResponseType<BorrowerResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BorrowerResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var borrower = await service.GetByIdAsync(id, cancellationToken);
        if (borrower is null)
            return Problem(detail: $"Borrower {id} was not found.", statusCode: StatusCodes.Status404NotFound);
        return Ok(borrower);
    }

    [HttpPost]
    [EndpointSummary("Add a borrower")]
    [ProducesResponseType<BorrowerResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BorrowerResponse>> Create(
        CreateBorrowerRequest request, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
