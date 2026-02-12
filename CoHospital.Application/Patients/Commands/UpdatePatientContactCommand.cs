using MediatR;

namespace CoHospital.Application.Patients.Commands;

public sealed record UpdatePatientContactCommand(
    int PatientId,
    string Phone,
    string Email,
    string Address
) : IRequest;
