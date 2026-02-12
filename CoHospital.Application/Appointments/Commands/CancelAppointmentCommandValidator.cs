using FluentValidation;

namespace CoHospital.Application.Appointments.Commands;

public sealed class CancelAppointmentCommandValidator : AbstractValidator<CancelAppointmentCommand>
{
    public CancelAppointmentCommandValidator()
    {
        RuleFor(x => x.AppointmentId).GreaterThan(0);
    }
}
