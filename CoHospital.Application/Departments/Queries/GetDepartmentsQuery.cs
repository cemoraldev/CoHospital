using CoHospital.Application.Departments.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CoHospital.Application.Departments.Queries
{
    public sealed record GetDepartmentsQuery() : IRequest<IReadOnlyList<DepartmentDto>>;
}
