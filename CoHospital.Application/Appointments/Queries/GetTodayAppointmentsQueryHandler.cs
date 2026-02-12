using CoHospital.Application.Appointments.Dtos;
using CoHospital.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoHospital.Application.Appointments.Queries;

public sealed class GetTodayAppointmentsQueryHandler
    : IRequestHandler<GetTodayAppointmentsQuery, IReadOnlyList<AppointmentDto>>
{
    private readonly ICoHospitalDbContext _db;

    public GetTodayAppointmentsQueryHandler(ICoHospitalDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<AppointmentDto>> Handle(GetTodayAppointmentsQuery request, CancellationToken cancellationToken)
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);

        var query =
            from a in _db.Appointments.AsNoTracking()
            join p in _db.Patients.AsNoTracking() on a.PatientId equals p.Id
            join d in _db.Doctors.AsNoTracking() on a.DoctorId equals d.Id
            where !a.IsCancelled
                  && a.AppointmentDate >= today
                  && a.AppointmentDate < tomorrow
            orderby a.AppointmentDate
            select new AppointmentDto(
                a.Id,
                p.Id,
                p.FullName,
                d.Id,
                d.FullName,
                a.AppointmentDate
            );

        return await query.ToListAsync(cancellationToken);
    }
}
