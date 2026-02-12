namespace CoHospital.Application.Doctors.Dtos;

public sealed record DoctorListItemDto(
    int Id,
    string FullName,
    string Specialty,
    string Phone,
    int DepartmentId,
    string DepartmentName
);
