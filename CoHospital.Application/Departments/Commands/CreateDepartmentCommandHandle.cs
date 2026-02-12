using CoHospital.Application.Common.Interfaces;
using CoHospital.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoHospital.Application.Departments.Commands;

public sealed class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand, int>
{
    private readonly ICoHospitalDbContext _db;

    public CreateDepartmentCommandHandler(ICoHospitalDbContext db)
    {
        _db = db;
    }

    public async Task<int> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();

        var exists = await _db.Departments
            .AsNoTracking()
            .AnyAsync(d => d.Name.ToLower() == name.ToLower(), cancellationToken);

        if (exists)
            throw new InvalidOperationException("Bu isimde bir departman zaten mevcut.");

        var entity = new Department { Name = name };

        _db.Departments.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
