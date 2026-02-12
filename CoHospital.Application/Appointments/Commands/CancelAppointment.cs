using MediatR;

namespace CoHospital.Application.Appointments.Commands;

public sealed record CancelAppointmentCommand(int AppointmentId) : IRequest;
