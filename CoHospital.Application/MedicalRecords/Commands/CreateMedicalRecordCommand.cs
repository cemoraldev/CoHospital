using MediatR;

namespace CoHospital.Application.MedicalRecords.Commands;

public sealed record CreateMedicalRecordCommand(
    int AppointmentId,
    string Diagnosis,
    string TreatmentPlan,
    decimal? ExaminationFee = null
) : IRequest<int>;

