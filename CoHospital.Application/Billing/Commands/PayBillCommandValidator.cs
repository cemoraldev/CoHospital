using FluentValidation;

namespace CoHospital.Application.Billing.Commands;

public sealed class PayBillCommandValidator : AbstractValidator<PayBillCommand>
{
    public PayBillCommandValidator()
    {
        RuleFor(x => x.BillId).GreaterThan(0);
    }
}
