using CoHospital.Application.Common.Interfaces;
using CoHospital.Domain.Entities;
using CoHospital.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BillingEntity = CoHospital.Domain.Entities.Billing;


namespace CoHospital.Application.Billing.Commands;

public sealed class CreateBillForAppointmentCommandHandler : IRequestHandler<CreateBillForAppointmentCommand, int>
{
    private readonly ICoHospitalDbContext _db;

    public CreateBillForAppointmentCommandHandler(ICoHospitalDbContext db)
    {
        _db = db;
    }

    public async Task<int> Handle(CreateBillForAppointmentCommand request, CancellationToken cancellationToken)
    {
        var apptExists = await _db.Appointments.AsNoTracking()
            .AnyAsync(a => a.Id == request.AppointmentId, cancellationToken);

        if (!apptExists)
            throw new InvalidOperationException("Randevu bulunamadı.");

        // Aynı randevuya ikinci fatura açılmasın (1-1)
        var already = await _db.Billings.AsNoTracking()
            .AnyAsync(b => b.AppointmentId == request.AppointmentId, cancellationToken);

        if (already)
            throw new InvalidOperationException("Bu randevu için fatura zaten mevcut.");

        var bill = new BillingEntity
        {
            AppointmentId = request.AppointmentId,
            TotalAmount = request.TotalAmount,
            PaymentStatus = PaymentStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };


        _db.Billings.Add(bill);
        await _db.SaveChangesAsync(cancellationToken);

        return bill.Id;
    }
}
