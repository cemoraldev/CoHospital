using CoHospital.Application.Common.Interfaces;
using CoHospital.Application.Doctors.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoHospital.Application.Doctors.Queries;

public sealed class GetDoctorsByDepartmentQueryHandler
    : IRequestHandler<GetDoctorsByDepartmentQuery, IReadOnlyList<DoctorDto>>
{
    private readonly ICoHospitalDbContext _db;

    public GetDoctorsByDepartmentQueryHandler(ICoHospitalDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<DoctorDto>> Handle(GetDoctorsByDepartmentQuery request, CancellationToken cancellationToken)
    {
        return await _db.Doctors
            .AsNoTracking()
            .Where(d => d.DepartmentId == request.DepartmentId)
            .OrderBy(d => d.FullName)
            .Select(d => new DoctorDto(d.Id, d.FullName, d.Specialty, d.Phone))
            .ToListAsync(cancellationToken);
    }
}
