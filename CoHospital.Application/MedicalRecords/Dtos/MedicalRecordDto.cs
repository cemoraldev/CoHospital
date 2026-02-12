namespace CoHospital.Application.MedicalRecords.Dtos;

public sealed record MedicalRecordDto(
    int Id,
    int AppointmentId,
    string Diagnosis,
    string TreatmentPlan,
    DateTime CreatedAt
);
