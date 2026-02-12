using CoHospital.Application.Patients.Dtos;
using CoHospital.Application.Patients.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoHospital.Web.Pages.Patients;

public class HistoryModel : PageModel
{
    private readonly IMediator _mediator;

    public HistoryModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    [BindProperty(SupportsGet = true)]
    public int Id { get; set; }

    public IReadOnlyList<MedicalRecordHistoryDto> History { get; private set; } = Array.Empty<MedicalRecordHistoryDto>();

    public async Task<IActionResult> OnGetAsync()
    {
        if (Id <= 0)
            return RedirectToPage("/Patients/Index");

        History = await _mediator.Send(new GetPatientHistoryQuery(Id));
        return Page();
    }
}
