namespace CoHospital.Application.Patients.Dtos;

public sealed record MedicalRecordHistoryDto(
    int MedicalRecordId,
    DateTime AppointmentDate,
    string DoctorName,
    string Diagnosis,
    string TreatmentPlan,
    IReadOnlyList<PrescriptionHistoryDto> Prescriptions
);
