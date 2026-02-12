using MediatR;

namespace CoHospital.Application.Billing.Commands;

public sealed record CreateBillForAppointmentCommand(int AppointmentId, decimal TotalAmount) : IRequest<int>;
