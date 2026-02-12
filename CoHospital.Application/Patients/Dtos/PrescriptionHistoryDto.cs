namespace CoHospital.Application.Patients.Dtos;

public sealed record PrescriptionHistoryDto(
    int PrescriptionId,
    DateTime PrescribedAt,
    IReadOnlyList<MedicineHistoryDto> Medicines
);
