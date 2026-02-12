using MediatR;

namespace CoHospital.Application.Doctors.Commands;

public sealed record CreateDoctorCommand(
    string FullName,
    string Specialty,
    string Phone,
    int DepartmentId
) : IRequest<int>;
