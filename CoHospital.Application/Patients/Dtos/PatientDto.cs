namespace CoHospital.Application.Patients.Dtos;

public sealed record PatientDto(
    int Id,
    string TcNo,
    string FullName,
    DateTime BirthDate,
    string Gender,
    string Phone,
    string Email,
    string Address
);
