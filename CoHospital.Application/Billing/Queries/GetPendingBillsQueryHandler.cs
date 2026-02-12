using CoHospital.Application.Billing.Dtos;
using CoHospital.Application.Common.Interfaces;
using CoHospital.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoHospital.Application.Billing.Queries;

public sealed class GetPendingBillsQueryHandler : IRequestHandler<GetPendingBillsQuery, IReadOnlyList<BillingDto>>
{
    private readonly ICoHospitalDbContext _db;

    public GetPendingBillsQueryHandler(ICoHospitalDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<BillingDto>> Handle(GetPendingBillsQuery request, CancellationToken cancellationToken)
    {
        return await _db.Billings.AsNoTracking()
            .Where(b => b.PaymentStatus == PaymentStatus.Pending)
            .OrderBy(b => b.CreatedAt)
            .Select(b => new BillingDto(b.Id, b.AppointmentId, b.TotalAmount, b.PaymentStatus, b.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
