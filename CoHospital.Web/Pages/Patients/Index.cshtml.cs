using CoHospital.Application.Patients.Commands;
using CoHospital.Application.Patients.Dtos;
using CoHospital.Application.Patients.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoHospital.Web.Pages.Patients;

public class IndexModel : PageModel
{
    private readonly IMediator _mediator;

    public IndexModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    [BindProperty(SupportsGet = true)]
    public string? TcNo { get; set; }

    public PatientDto? FoundPatient { get; private set; }

    [BindProperty]
    public CreatePatientInput Create { get; set; } = new();

    public string? Message { get; private set; }

    public async Task OnGetAsync()
    {
        if (!string.IsNullOrWhiteSpace(TcNo))
        {
            FoundPatient = await _mediator.Send(new GetPatientByTcQuery(TcNo));
        }
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        var id = await _mediator.Send(new CreatePatientCommand(
            Create.TcNo,
            Create.FullName,
            Create.BirthDate,
            Create.Gender,
            Create.Phone,
            Create.Email,
            Create.Address
        ));

        Message = $"Hasta oluşturuldu. Id = {id}";
        TcNo = Create.TcNo;
        return RedirectToPage(new { TcNo });
    }

    public sealed class CreatePatientInput
    {
        public string TcNo { get; set; } = "";
        public string FullName { get; set; } = "";
        public DateTime BirthDate { get; set; } = DateTime.Today.AddYears(-25);
        public string Gender { get; set; } = "Male";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public string Address { get; set; } = "";
    }
}
