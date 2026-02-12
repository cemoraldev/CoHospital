using FluentValidation;

namespace CoHospital.Application.Billing.Commands;

public sealed class CreateBillForAppointmentCommandValidator : AbstractValidator<CreateBillForAppointmentCommand>
{
    public CreateBillForAppointmentCommandValidator()
    {
        RuleFor(x => x.AppointmentId).GreaterThan(0);
        RuleFor(x => x.TotalAmount).GreaterThan(0).LessThanOrEqualTo(1_000_000);
    }
}
