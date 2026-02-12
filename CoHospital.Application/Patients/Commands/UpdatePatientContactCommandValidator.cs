using FluentValidation;

namespace CoHospital.Application.Patients.Commands;

public sealed class UpdatePatientContactCommandValidator : AbstractValidator<UpdatePatientContactCommand>
{
    public UpdatePatientContactCommandValidator()
    {
        RuleFor(x => x.PatientId).GreaterThan(0);

        RuleFor(x => x.Phone)
            .NotEmpty()
            .MaximumLength(30);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(200);

        RuleFor(x => x.Address)
            .NotEmpty()
            .MaximumLength(500);
    }
}
