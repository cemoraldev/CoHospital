using CoHospital.Application.Appointments.Commands;
using CoHospital.Application.Appointments.Dtos;
using CoHospital.Application.Appointments.Queries;
using CoHospital.Application.Doctors.Queries;
using CoHospital.Application.Doctors.Dtos;
using CoHospital.Application.Patients.Queries;
using CoHospital.Application.Patients.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoHospital.Web.Pages.Appointments;

public class IndexModel : PageModel
{
    private readonly IMediator _mediator;

    public IndexModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    // Dropdown için (basit)
    public IReadOnlyList<DoctorListItemDto> Doctors { get; private set; } = Array.Empty<DoctorListItemDto>();
    public PatientDto? PatientFound { get; private set; }

    // Today listesi
    public IReadOnlyList<AppointmentDto> TodayAppointments { get; private set; } = Array.Empty<AppointmentDto>();

    // Patient search
    [BindProperty(SupportsGet = true)]
    public string? PatientTcNo { get; set; }

    // Create form
    [BindProperty]
    public CreateAppointmentInput Create { get; set; } = new();

    public async Task OnGetAsync()
    {
        TodayAppointments = await _mediator.Send(new GetTodayAppointmentsQuery());

        Doctors = await _mediator.Send(new GetDoctorsQuery()); // departman filtresi yok

        if (!string.IsNullOrWhiteSpace(PatientTcNo))
        {
            PatientFound = await _mediator.Send(new GetPatientByTcQuery(PatientTcNo));
            if (PatientFound is not null)
            {
                Create.PatientId = PatientFound.Id;
            }
        }

        // Default datetime: bugün + 1 saat
        if (Create.AppointmentDate == default)
            Create.AppointmentDate = DateTime.Now.AddHours(1);
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        var id = await _mediator.Send(new CreateAppointmentCommand(
            Create.PatientId,
            Create.DoctorId,
            Create.AppointmentDate
        ));

        return RedirectToPage(); // refresh
    }

    public async Task<IActionResult> OnPostCancelAsync(int id)
    {
        await _mediator.Send(new CancelAppointmentCommand(id));
        return RedirectToPage();
    }

    public sealed class CreateAppointmentInput
    {
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
    }
}
