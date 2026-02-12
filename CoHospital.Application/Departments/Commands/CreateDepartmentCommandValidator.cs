using FluentValidation;

namespace CoHospital.Application.Departments.Commands;

public sealed class CreateDepartmentCommandValidator : AbstractValidator<CreateDepartmentCommand>
{
    public CreateDepartmentCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Department name boş olamaz.")
            .MaximumLength(100).WithMessage("Department name 100 karakteri geçemez.");
    }
}
