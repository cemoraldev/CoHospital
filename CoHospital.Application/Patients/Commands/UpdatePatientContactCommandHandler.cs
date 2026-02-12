using CoHospital.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoHospital.Application.Patients.Commands;

public sealed class UpdatePatientContactCommandHandler : IRequestHandler<UpdatePatientContactCommand>
{
    private readonly ICoHospitalDbContext _db;

    public UpdatePatientContactCommandHandler(ICoHospitalDbContext db)
    {
        _db = db;
    }

    public async Task Handle(UpdatePatientContactCommand request, CancellationToken cancellationToken)
    {
        var patient = await _db.Patients
            .FirstOrDefaultAsync(p => p.Id == request.PatientId, cancellationToken);

        if (patient is null)
            throw new InvalidOperationException("Hasta bulunamadı.");

        patient.Phone = request.Phone.Trim();
        patient.Email = request.Email.Trim();
        patient.Address = request.Address.Trim();

        await _db.SaveChangesAsync(cancellationToken);
    }
}
