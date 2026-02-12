using CoHospital.Application.Common.Interfaces;
using CoHospital.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoHospital.Application.Appointments.Commands;

public sealed class CreateAppointmentCommandHandler : IRequestHandler<CreateAppointmentCommand, int>
{
    private readonly ICoHospitalDbContext _db;

    public CreateAppointmentCommandHandler(ICoHospitalDbContext db)
    {
        _db = db;
    }

    public async Task<int> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
    {
        var patientExists = await _db.Patients.AsNoTracking()
            .AnyAsync(p => p.Id == request.PatientId, cancellationToken);

        if (!patientExists)
            throw new InvalidOperationException("Hasta bulunamadı.");

        var doctorExists = await _db.Doctors.AsNoTracking()
            .AnyAsync(d => d.Id == request.DoctorId, cancellationToken);

        if (!doctorExists)
            throw new InvalidOperationException("Doktor bulunamadı.");

        var conflict = await _db.Appointments.AsNoTracking()
            .AnyAsync(a =>
                a.DoctorId == request.DoctorId &&
                a.AppointmentDate == request.AppointmentDate &&
                !a.IsCancelled,
                cancellationToken);

        if (conflict)
            throw new InvalidOperationException("Bu doktor için bu tarih/saatte zaten randevu var.");

        var appointment = new Appointment
        {
            PatientId = request.PatientId,
            DoctorId = request.DoctorId,
            AppointmentDate = request.AppointmentDate,
            IsCancelled = false
        };

        _db.Appointments.Add(appointment);
        await _db.SaveChangesAsync(cancellationToken);

        return appointment.Id;
    }
}
