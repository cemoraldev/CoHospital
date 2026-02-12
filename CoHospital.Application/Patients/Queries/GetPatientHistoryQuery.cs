using CoHospital.Application.Patients.Dtos;
using MediatR;

namespace CoHospital.Application.Patients.Queries;

public sealed record GetPatientHistoryQuery(int PatientId)
    : IRequest<IReadOnlyList<MedicalRecordHistoryDto>>;
