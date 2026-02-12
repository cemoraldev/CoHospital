using CoHospital.Application.Doctors.Commands;
using CoHospital.Application.Doctors.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoHospital.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorsController : ControllerBase
{
    private readonly IMediator _mediator;

    public DoctorsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public sealed record CreateDoctorRequest(string FullName, string Specialty, string Phone, int DepartmentId);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDoctorRequest request, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(
            new CreateDoctorCommand(request.FullName, request.Specialty, request.Phone, request.DepartmentId),
            cancellationToken);

        return CreatedAtAction(nameof(Get), new { id }, new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? departmentName, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetDoctorsQuery(departmentName), cancellationToken);
        return Ok(result);
    }
}
