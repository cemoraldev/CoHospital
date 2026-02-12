namespace CoHospital.Application.Appointments.Dtos;

public sealed record AppointmentDto(
    int Id,
    int PatientId,
    string PatientName,
    int DoctorId,
    string DoctorName,
    DateTime AppointmentDate
);
