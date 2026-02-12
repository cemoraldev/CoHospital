using CoHospital.Application.Doctors.Dtos;
using MediatR;

namespace CoHospital.Application.Doctors.Queries;

public sealed record GetDoctorsByDepartmentQuery(int DepartmentId) : IRequest<IReadOnlyList<DoctorDto>>;
