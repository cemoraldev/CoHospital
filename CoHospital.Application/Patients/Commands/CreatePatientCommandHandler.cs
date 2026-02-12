using CoHospital.Application.Common.Interfaces;
using CoHospital.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoHospital.Application.Patients.Commands;

public sealed class CreatePatientCommandHandler : IRequestHandler<CreatePatientCommand, int>
{
    private readonly ICoHospitalDbContext _db;

    public CreatePatientCommandHandler(ICoHospitalDbContext db)
    {
        _db = db;
    }

    public async Task<int> Handle(CreatePatientCommand request, CancellationToken cancellationToken)
    {
        var tc = request.TcNo.Trim();

        var exists = await _db.Patients
            .AsNoTracking()
            .AnyAsync(p => p.TcNo == tc, cancellationToken);

        if (exists)
            throw new InvalidOperationException("Bu TCNo ile kayıtlı hasta zaten var.");

        var patient = new Patient
        {
            TcNo = tc,
            FullName = request.FullName.Trim(),
            BirthDate = request.BirthDate,
            Gender = request.Gender.Trim(),
            Phone = request.Phone.Trim(),
            Email = request.Email.Trim(),
            Address = request.Address.Trim()
        };

        _db.Patients.Add(patient);
        await _db.SaveChangesAsync(cancellationToken);

        return patient.Id;
    }
}
