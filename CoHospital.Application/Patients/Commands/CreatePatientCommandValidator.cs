using FluentValidation;

namespace CoHospital.Application.Patients.Commands;

public sealed class CreatePatientCommandValidator : AbstractValidator<CreatePatientCommand>
{
    public CreatePatientCommandValidator()
    {
        RuleFor(x => x.TcNo)
            .NotEmpty()
            .Length(11).WithMessage("TCNo 11 haneli olmalı.");

        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Gender)
            .NotEmpty()
            .MaximumLength(20);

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

        RuleFor(x => x.BirthDate)
            .LessThan(DateTime.Today).WithMessage("BirthDate bugünden küçük olmalı.");
    }
}
