using MediatR;

namespace CoHospital.Application.Patients.Commands;

public sealed record CreatePatientCommand(
    string TcNo,
    string FullName,
    DateTime BirthDate,
    string Gender,
    string Phone,
    string Email,
    string Address
) : IRequest<int>;
