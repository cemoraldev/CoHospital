using CoHospital.Application.Prescriptions.Dtos;
using MediatR;

namespace CoHospital.Application.Prescriptions.Commands;

public sealed record CreatePrescriptionCommand(
    int MedicalRecordId,
    IReadOnlyList<PrescriptionItemDto> Items
) : IRequest<int>;
