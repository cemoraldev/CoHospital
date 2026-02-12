using CoHospital.Application.Doctors.Dtos;
using MediatR;

namespace CoHospital.Application.Doctors.Queries;

public sealed record GetDoctorsQuery(string? DepartmentName = null) : IRequest<IReadOnlyList<DoctorListItemDto>>;
