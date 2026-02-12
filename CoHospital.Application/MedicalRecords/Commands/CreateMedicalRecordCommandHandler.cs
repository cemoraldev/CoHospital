using CoHospital.Application.Common.Interfaces;
using CoHospital.Domain.Entities;
using CoHospital.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BillingEntity = CoHospital.Domain.Entities.Billing;

namespace CoHospital.Application.MedicalRecords.Commands;

public sealed class CreateMedicalRecordCommandHandler : IRequestHandler<CreateMedicalRecordCommand, int>
{
    private readonly ICoHospitalDbContext _db;

    public CreateMedicalRecordCommandHandler(ICoHospitalDbContext db)
    {
        _db = db;
    }

    public async Task<int> Handle(CreateMedicalRecordCommand request, CancellationToken cancellationToken)
    {
        var appt = await _db.Appointments
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == request.AppointmentId, cancellationToken);

        if (appt is null)
            throw new InvalidOperationException("Randevu bulunamadı.");

        if (appt.IsCancelled)
            throw new InvalidOperationException("İptal edilmiş randevuya muayene kaydı açılamaz.");

        var already = await _db.MedicalRecords
            .AsNoTracking()
            .AnyAsync(mr => mr.AppointmentId == request.AppointmentId, cancellationToken);

        if (already)
            throw new InvalidOperationException("Bu randevu için zaten bir muayene kaydı var.");

        var mrEntity = new MedicalRecord
        {
            AppointmentId = request.AppointmentId,
            Diagnosis = request.Diagnosis.Trim(),
            TreatmentPlan = request.TreatmentPlan.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _db.MedicalRecords.Add(mrEntity);
        await _db.SaveChangesAsync(cancellationToken);


        var billingExists = await _db.Billings
            .AsNoTracking()
            .AnyAsync(b => b.AppointmentId == request.AppointmentId, cancellationToken);

        if (!billingExists)
        {
            var bill = new BillingEntity
            {
                AppointmentId = request.AppointmentId,
                TotalAmount = 750m,
                PaymentStatus = PaymentStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            _db.Billings.Add(bill);
            await _db.SaveChangesAsync(cancellationToken);
        }

        return mrEntity.Id;
    }
}
