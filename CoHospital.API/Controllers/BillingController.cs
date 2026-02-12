using CoHospital.Application.Billing.Commands;
using CoHospital.Application.Billing.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoHospital.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BillingController : ControllerBase
{
    private readonly IMediator _mediator;

    public BillingController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public sealed record CreateBillRequest(int AppointmentId, decimal TotalAmount);

    [HttpPost("create-for-appointment")]
    public async Task<IActionResult> CreateForAppointment([FromBody] CreateBillRequest request, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(new CreateBillForAppointmentCommand(request.AppointmentId, request.TotalAmount), cancellationToken);
        return CreatedAtAction(nameof(GetPending), new { id }, new { id });
    }

    [HttpGet("pending")]
    public async Task<IActionResult> GetPending(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetPendingBillsQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpPost("{id:int}/pay")]
    public async Task<IActionResult> Pay(int id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new PayBillCommand(id), cancellationToken);
        return NoContent();
    }
}
