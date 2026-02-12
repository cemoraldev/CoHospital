namespace CoHospital.Application.Patients.Dtos;

public sealed record MedicineHistoryDto(
    int MedicineId,
    string MedicineName,
    int Quantity
);
