using CoHospital.Application.Appointments.Dtos;
using CoHospital.Application.Appointments.Queries;
using CoHospital.Application.MedicalRecords.Commands;
using CoHospital.Application.Medicines.Dtos;
using CoHospital.Application.Medicines.Queries;
using CoHospital.Application.Prescriptions.Commands;
using CoHospital.Application.Prescriptions.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoHospital.Web.Pages.Examination;

public class IndexModel : PageModel
{
    private readonly IMediator _mediator;

    public IndexModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    public IReadOnlyList<AppointmentDto> TodayAppointments { get; private set; } = Array.Empty<AppointmentDto>();
    public IReadOnlyList<MedicineDto> Medicines { get; private set; } = Array.Empty<MedicineDto>();

    [BindProperty]
    public CreateMedicalRecordInput MedicalRecord { get; set; } = new();

    [BindProperty]
    public CreatePrescriptionInput Prescription { get; set; } = new();

    public int? CreatedMedicalRecordId { get; private set; }
    public int? CreatedPrescriptionId { get; private set; }

    private async Task LoadAsync()
    {
        TodayAppointments = await _mediator.Send(new GetTodayAppointmentsQuery());
        Medicines = await _mediator.Send(new GetMedicinesQuery());
    }

    public async Task OnGetAsync()
    {
        await LoadAsync();
    }

    public async Task<IActionResult> OnPostCreateMedicalRecordAsync()
    {
        await LoadAsync();

        var id = await _mediator.Send(new CreateMedicalRecordCommand(
            MedicalRecord.AppointmentId,
            MedicalRecord.Diagnosis,
            MedicalRecord.TreatmentPlan
        ));

        CreatedMedicalRecordId = id;
        Prescription.MedicalRecordId = id;

        return Page();
    }

    public async Task<IActionResult> OnPostCreatePrescriptionAsync()
    {
        await LoadAsync();

        var items = new List<PrescriptionItemDto>
        {
            new(Prescription.MedicineId, Prescription.Quantity)
        };

        var id = await _mediator.Send(new CreatePrescriptionCommand(Prescription.MedicalRecordId, items));
        CreatedPrescriptionId = id;

        return Page();
    }

    public sealed class CreateMedicalRecordInput
    {
        public int AppointmentId { get; set; }
        public string Diagnosis { get; set; } = "";
        public string TreatmentPlan { get; set; } = "";
    }

    public sealed class CreatePrescriptionInput
    {
        public int MedicalRecordId { get; set; }
        public int MedicineId { get; set; }
        public int Quantity { get; set; } = 1;
    }
}
