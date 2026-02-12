using FluentValidation;

namespace CoHospital.Application.MedicalRecords.Commands;

public sealed class CreateMedicalRecordCommandValidator : AbstractValidator<CreateMedicalRecordCommand>
{
    public CreateMedicalRecordCommandValidator()
    {
        RuleFor(x => x.AppointmentId).GreaterThan(0);
        RuleFor(x => x.Diagnosis).NotEmpty().MaximumLength(500);
        RuleFor(x => x.TreatmentPlan).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.ExaminationFee)
        .GreaterThan(0).When(x => x.ExaminationFee.HasValue);


    }
}
