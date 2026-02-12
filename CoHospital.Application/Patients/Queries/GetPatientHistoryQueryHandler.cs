using CoHospital.Application.Common.Interfaces;
using CoHospital.Application.Patients.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoHospital.Application.Patients.Queries;

public sealed class GetPatientHistoryQueryHandler
    : IRequestHandler<GetPatientHistoryQuery, IReadOnlyList<MedicalRecordHistoryDto>>
{
    private readonly ICoHospitalDbContext _db;

    public GetPatientHistoryQueryHandler(ICoHospitalDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<MedicalRecordHistoryDto>> Handle(
        GetPatientHistoryQuery request,
        CancellationToken cancellationToken)
    {
        var query =
            from mr in _db.MedicalRecords.AsNoTracking()
            join appt in _db.Appointments.AsNoTracking()
                on mr.AppointmentId equals appt.Id
            join doc in _db.Doctors.AsNoTracking()
                on appt.DoctorId equals doc.Id
            where appt.PatientId == request.PatientId
            orderby appt.AppointmentDate descending
            select new
            {
                MedicalRecord = mr,
                AppointmentDate = appt.AppointmentDate,
                DoctorName = doc.FullName
            };

        var medicalRecords = await query.ToListAsync(cancellationToken);

        var result = new List<MedicalRecordHistoryDto>();

        foreach (var item in medicalRecords)
        {
            var prescriptions =
                await (from p in _db.Prescriptions.AsNoTracking()
                       where p.MedicalRecordId == item.MedicalRecord.Id
                       select new PrescriptionHistoryDto(
                           p.Id,
                           p.PrescribedAt,
                           (from pi in _db.PrescriptionItems.AsNoTracking()
                            join m in _db.Medicines.AsNoTracking()
                                on pi.MedicineId equals m.Id
                            where pi.PrescriptionId == p.Id
                            select new MedicineHistoryDto(
                                m.Id,
                                m.Name,
                                pi.Quantity
                            )).ToList()
                       )).ToListAsync(cancellationToken);

            result.Add(new MedicalRecordHistoryDto(
                item.MedicalRecord.Id,
                item.AppointmentDate,
                item.DoctorName,
                item.MedicalRecord.Diagnosis,
                item.MedicalRecord.TreatmentPlan,
                prescriptions
            ));
        }

        return result;
    }
}
