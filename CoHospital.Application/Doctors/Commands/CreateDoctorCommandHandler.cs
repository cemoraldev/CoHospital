using CoHospital.Application.Common.Interfaces;
using CoHospital.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoHospital.Application.Doctors.Commands;

public sealed class CreateDoctorCommandHandler : IRequestHandler<CreateDoctorCommand, int>
{
    private readonly ICoHospitalDbContext _db;

    public CreateDoctorCommandHandler(ICoHospitalDbContext db)
    {
        _db = db;
    }

    public async Task<int> Handle(CreateDoctorCommand request, CancellationToken cancellationToken)
    {
        var depExists = await _db.Departments
            .AsNoTracking()
            .AnyAsync(d => d.Id == request.DepartmentId, cancellationToken);

        if (!depExists)
            throw new InvalidOperationException("Department bulunamadı.");

        var doctor = new Doctor
        {
            FullName = request.FullName.Trim(),
            Specialty = request.Specialty.Trim(),
            Phone = request.Phone.Trim(),
            DepartmentId = request.DepartmentId
        };

        _db.Doctors.Add(doctor);
        await _db.SaveChangesAsync(cancellationToken);

        return doctor.Id;
    }
}
