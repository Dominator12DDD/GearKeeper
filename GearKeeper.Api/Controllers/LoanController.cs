using GearKeeper.Core.DTOs;
using GearKeeper.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GearKeeper.Api.Controllers;

[ApiController]
[Route("api/loans")]
public sealed class LoanController(ILoanService service) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("List loans and their status")]
    [ProducesResponseType<IReadOnlyList<LoanResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LoanResponse>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await service.GetAllAsync(cancellationToken));

    [HttpGet("{id:int}")]
    [EndpointSummary("Get one loan")]
    [ProducesResponseType<LoanResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LoanResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var loan = await service.GetByIdAsync(id, cancellationToken);
        if (loan is null) return NotFoundProblem(id);
        return Ok(loan);
    }

    [HttpPost]
    [EndpointSummary("Check out equipment to a borrower")]
    [ProducesResponseType<LoanResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoanResponse>> Create(
        CreateLoanRequest request, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPost("{id:int}/return")]
    [EndpointSummary("Return checked-out equipment")]
    [ProducesResponseType<LoanResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoanResponse>> Return(int id, CancellationToken cancellationToken)
    {
        var loan = await service.ReturnAsync(id, cancellationToken);
        if (loan is null) return NotFoundProblem(id);
        return Ok(loan);
    }

    private ObjectResult NotFoundProblem(int id) =>
        Problem(detail: $"Loan {id} was not found.", statusCode: StatusCodes.Status404NotFound);
}
