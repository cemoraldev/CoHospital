using CoHospital.Application.Prescriptions.Commands;
using CoHospital.Application.Prescriptions.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoHospital.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PrescriptionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PrescriptionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public sealed record CreatePrescriptionRequest(int MedicalRecordId, List<PrescriptionItemDto> Items);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePrescriptionRequest request, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(new CreatePrescriptionCommand(request.MedicalRecordId, request.Items), cancellationToken);
        return CreatedAtAction(nameof(Create), new { id }, new { id });
    }
}
