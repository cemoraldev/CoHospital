using MediatR;

namespace CoHospital.Application.Departments.Commands;

public sealed record CreateDepartmentCommand(string Name) : IRequest<int>;
