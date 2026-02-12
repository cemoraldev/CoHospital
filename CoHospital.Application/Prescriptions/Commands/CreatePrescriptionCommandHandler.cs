using CoHospital.Application.Common.Interfaces;
using CoHospital.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoHospital.Application.Prescriptions.Commands;

public sealed class CreatePrescriptionCommandHandler : IRequestHandler<CreatePrescriptionCommand, int>
{
    private readonly ICoHospitalDbContext _db;

    public CreatePrescriptionCommandHandler(ICoHospitalDbContext db)
    {
        _db = db;
    }

    public async Task<int> Handle(CreatePrescriptionCommand request, CancellationToken cancellationToken)
    {
        // MedicalRecord var mı?
        var mrExists = await _db.MedicalRecords.AsNoTracking()
            .AnyAsync(mr => mr.Id == request.MedicalRecordId, cancellationToken);

        if (!mrExists)
            throw new InvalidOperationException("Muayene kaydı bulunamadı.");

        // Medicine id'leri var mı?
        var medicineIds = request.Items.Select(i => i.MedicineId).Distinct().ToList();
        var existingCount = await _db.Medicines.AsNoTracking()
            .CountAsync(m => medicineIds.Contains(m.Id), cancellationToken);

        if (existingCount != medicineIds.Count)
            throw new InvalidOperationException("Seçilen ilaçlardan bazıları bulunamadı.");

        var prescription = new Prescription
        {
            MedicalRecordId = request.MedicalRecordId,
            PrescribedAt = DateTime.UtcNow
        };

        _db.Prescriptions.Add(prescription);
        await _db.SaveChangesAsync(cancellationToken); // Id almak için

        foreach (var item in request.Items)
        {
            _db.PrescriptionItems.Add(new PrescriptionItem
            {
                PrescriptionId = prescription.Id,
                MedicineId = item.MedicineId,
                Quantity = item.Quantity
            });
        }

        await _db.SaveChangesAsync(cancellationToken);

        return prescription.Id;
    }
}
