using MediatR;

namespace CoHospital.Application.Appointments.Commands;

public sealed record CreateAppointmentCommand(
    int PatientId,
    int DoctorId,
    DateTime AppointmentDate
) : IRequest<int>;
