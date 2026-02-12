using CoHospital.Application.Prescriptions.Dtos;
using FluentValidation;

namespace CoHospital.Application.Prescriptions.Commands;

public sealed class CreatePrescriptionCommandValidator : AbstractValidator<CreatePrescriptionCommand>
{
    public CreatePrescriptionCommandValidator()
    {
        RuleFor(x => x.MedicalRecordId).GreaterThan(0);

        RuleFor(x => x.Items)
            .NotNull()
            .Must(x => x.Count > 0).WithMessage("En az 1 ilaç eklenmeli.");

        RuleForEach(x => x.Items).SetValidator(new PrescriptionItemDtoValidator());
    }

    private sealed class PrescriptionItemDtoValidator : AbstractValidator<PrescriptionItemDto>
    {
        public PrescriptionItemDtoValidator()
        {
            RuleFor(x => x.MedicineId).GreaterThan(0);
            RuleFor(x => x.Quantity).GreaterThan(0).LessThanOrEqualTo(1000);
        }
    }
}
