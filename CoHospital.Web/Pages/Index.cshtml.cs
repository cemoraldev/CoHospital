using CoHospital.Application.Appointments.Dtos;
using CoHospital.Application.Appointments.Queries;
using CoHospital.Application.Billing.Dtos;
using CoHospital.Application.Billing.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoHospital.Web.Pages;

public class IndexModel : PageModel
{
    private readonly IMediator _mediator;

    public IndexModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    public IReadOnlyList<AppointmentDto> TodayAppointments { get; private set; } = Array.Empty<AppointmentDto>();
    public IReadOnlyList<BillingDto> PendingBills { get; private set; } = Array.Empty<BillingDto>();

    public async Task OnGetAsync()
    {
        TodayAppointments = await _mediator.Send(new GetTodayAppointmentsQuery());
        PendingBills = await _mediator.Send(new GetPendingBillsQuery());
    }
}
