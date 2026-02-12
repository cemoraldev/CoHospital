using CoHospital.Application.Common.Interfaces;
using CoHospital.Application.Departments.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoHospital.Application.Departments.Queries;

public sealed class GetDepartmentsQueryHandler : IRequestHandler<GetDepartmentsQuery, IReadOnlyList<DepartmentDto>>
{
    private readonly ICoHospitalDbContext _db;

    public GetDepartmentsQueryHandler(ICoHospitalDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<DepartmentDto>> Handle(GetDepartmentsQuery request, CancellationToken cancellationToken)
    {
        return await _db.Departments
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new DepartmentDto(x.Id, x.Name))
            .ToListAsync(cancellationToken);
    }
}
