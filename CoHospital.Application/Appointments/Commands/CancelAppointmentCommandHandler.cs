using CoHospital.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoHospital.Application.Appointments.Commands;

public sealed class CancelAppointmentCommandHandler : IRequestHandler<CancelAppointmentCommand>
{
    private readonly ICoHospitalDbContext _db;

    public CancelAppointmentCommandHandler(ICoHospitalDbContext db)
    {
        _db = db;
    }

    public async Task Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
    {
        var appt = await _db.Appointments
            .FirstOrDefaultAsync(a => a.Id == request.AppointmentId, cancellationToken);

        if (appt is null)
            throw new InvalidOperationException("Randevu bulunamadı.");

        if (appt.IsCancelled)
            return;

        appt.IsCancelled = true;
        await _db.SaveChangesAsync(cancellationToken);
    }
}
