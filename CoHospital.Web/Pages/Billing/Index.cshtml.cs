using CoHospital.Application.Billing.Commands;
using CoHospital.Application.Billing.Dtos;
using CoHospital.Application.Billing.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoHospital.Web.Pages.Billing;

public class IndexModel : PageModel
{
    private readonly IMediator _mediator;

    public IndexModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    public IReadOnlyList<BillingDto> PendingBills { get; private set; } = Array.Empty<BillingDto>();

    public async Task OnGetAsync()
    {
        PendingBills = await _mediator.Send(new GetPendingBillsQuery());
    }

    public async Task<IActionResult> OnPostPayAsync(int id)
    {
        await _mediator.Send(new PayBillCommand(id));
        return RedirectToPage();
    }
}
