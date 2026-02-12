using CoHospital.Application.MedicalRecords.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoHospital.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicalRecordsController : ControllerBase
{
    private readonly IMediator _mediator;

    public MedicalRecordsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public sealed record CreateMedicalRecordRequest(int AppointmentId, string Diagnosis, string TreatmentPlan);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMedicalRecordRequest request, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(
            new CreateMedicalRecordCommand(request.AppointmentId, request.Diagnosis, request.TreatmentPlan),
            cancellationToken);

        return CreatedAtAction(nameof(Create), new { id }, new { id });
    }
}
