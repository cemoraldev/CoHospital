using CoHospital.Application.Appointments.Commands;
using CoHospital.Application.Appointments.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoHospital.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AppointmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public sealed record CreateAppointmentRequest(int PatientId, int DoctorId, DateTime AppointmentDate);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAppointmentRequest request, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(
            new CreateAppointmentCommand(request.PatientId, request.DoctorId, request.AppointmentDate),
            cancellationToken);

        return CreatedAtAction(nameof(GetToday), new { id }, new { id });
    }

    [HttpPut("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new CancelAppointmentCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpGet("today")]
    public async Task<IActionResult> GetToday(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetTodayAppointmentsQuery(), cancellationToken);
        return Ok(result);
    }
}
