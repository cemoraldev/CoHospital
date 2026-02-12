using CoHospital.Application.Common.Interfaces;
using CoHospital.Application.Doctors.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoHospital.Application.Doctors.Queries;

public sealed class GetDoctorsQueryHandler : IRequestHandler<GetDoctorsQuery, IReadOnlyList<DoctorListItemDto>>
{
    private readonly ICoHospitalDbContext _db;

    public GetDoctorsQueryHandler(ICoHospitalDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<DoctorListItemDto>> Handle(GetDoctorsQuery request, CancellationToken cancellationToken)
    {
        var query =
            from d in _db.Doctors.AsNoTracking()
            join dep in _db.Departments.AsNoTracking() on d.DepartmentId equals dep.Id
            select new
            {
                Doctor = d,
                Department = dep
            };

        if (!string.IsNullOrWhiteSpace(request.DepartmentName))
        {
            var depName = request.DepartmentName.Trim().ToLower();
            query = query.Where(x => x.Department.Name.ToLower().Contains(depName));
        }

        return await query
            .OrderBy(x => x.Department.Name)
            .ThenBy(x => x.Doctor.FullName)
            .Select(x => new DoctorListItemDto(
                x.Doctor.Id,
                x.Doctor.FullName,
                x.Doctor.Specialty,
                x.Doctor.Phone,
                x.Department.Id,
                x.Department.Name
            ))
            .ToListAsync(cancellationToken);
    }
}
