using CoHospital.Application.Medicines.Commands;
using CoHospital.Application.Medicines.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoHospital.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicinesController : ControllerBase
{
    private readonly IMediator _mediator;

    public MedicinesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public sealed record CreateMedicineRequest(string Name, string Description, decimal Price);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMedicineRequest request, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(
            new CreateMedicineCommand(request.Name, request.Description, request.Price),
            cancellationToken);

        return CreatedAtAction(nameof(Get), new { id }, new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetMedicinesQuery(), cancellationToken);
        return Ok(result);
    }
}
