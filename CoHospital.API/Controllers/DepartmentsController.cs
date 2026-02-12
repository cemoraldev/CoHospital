using CoHospital.Application.Departments.Queries;
using CoHospital.Application.Doctors.Queries;
using CoHospital.Application.Departments.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoHospital.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly IMediator _mediator;
    public sealed record CreateDepartmentRequest(string Name);
    public DepartmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetDepartmentsQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{departmentId:int}/doctors")]
    public async Task<IActionResult> GetDoctorsByDepartment(int departmentId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetDoctorsByDepartmentQuery(departmentId), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDepartmentRequest request, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(new CreateDepartmentCommand(request.Name), cancellationToken);
        return CreatedAtAction(nameof(Get), new { id }, new { id });
    }

}
