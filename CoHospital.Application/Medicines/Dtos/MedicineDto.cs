namespace CoHospital.Application.Medicines.Dtos;

public sealed record MedicineDto(
    int Id,
    string Name,
    string Description,
    decimal Price
);
