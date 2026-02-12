using CoHospital.Application.Common.Interfaces;
using CoHospital.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoHospital.Application.Billing.Commands;

public sealed class PayBillCommandHandler : IRequestHandler<PayBillCommand>
{
    private readonly ICoHospitalDbContext _db;

    public PayBillCommandHandler(ICoHospitalDbContext db)
    {
        _db = db;
    }

    public async Task Handle(PayBillCommand request, CancellationToken cancellationToken)
    {
        var bill = await _db.Billings.FirstOrDefaultAsync(b => b.Id == request.BillId, cancellationToken);

        if (bill is null)
            throw new InvalidOperationException("Fatura bulunamadı.");

        if (bill.PaymentStatus == PaymentStatus.Paid)
            return;

        bill.PaymentStatus = PaymentStatus.Paid;
        await _db.SaveChangesAsync(cancellationToken);
    }
}
