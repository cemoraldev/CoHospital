using CoHospital.Application.Patients.Commands;
using CoHospital.Application.Patients.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoHospital.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PatientsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public sealed record CreatePatientRequest(
        string TcNo,
        string FullName,
        DateTime BirthDate,
        string Gender,
        string Phone,
        string Email,
        string Address
    );

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePatientRequest request, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(new CreatePatientCommand(
            request.TcNo,
            request.FullName,
            request.BirthDate,
            request.Gender,
            request.Phone,
            request.Email,
            request.Address
        ), cancellationToken);

        return CreatedAtAction(nameof(GetByTc), new { tcNo = request.TcNo }, new { id });
    }

    public sealed record UpdatePatientContactRequest(string Phone, string Email, string Address);

    [HttpPut("{id:int}/contact")]
    public async Task<IActionResult> UpdateContact(int id, [FromBody] UpdatePatientContactRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpdatePatientContactCommand(id, request.Phone, request.Email, request.Address), cancellationToken);
        return NoContent();
    }

    [HttpGet("by-tc/{tcNo}")]
    public async Task<IActionResult> GetByTc(string tcNo, CancellationToken cancellationToken)
    {
        var patient = await _mediator.Send(new GetPatientByTcQuery(tcNo), cancellationToken);
        return patient is null ? NotFound() : Ok(patient);
    }

    [HttpGet("{id:int}/history")]
    public async Task<IActionResult> GetHistory(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetPatientHistoryQuery(id), cancellationToken);
        return Ok(result);
    }

}
