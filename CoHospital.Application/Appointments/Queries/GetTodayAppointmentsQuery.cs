using CoHospital.Application.Appointments.Dtos;
using MediatR;

namespace CoHospital.Application.Appointments.Queries;

public sealed record GetTodayAppointmentsQuery() : IRequest<IReadOnlyList<AppointmentDto>>;
