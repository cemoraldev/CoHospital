using CoHospital.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoHospital.Application.Common.Interfaces;

public interface ICoHospitalDbContext
{
    DbSet<Department> Departments { get; }
    DbSet<Doctor> Doctors { get; }
    DbSet<Patient> Patients { get; }
    DbSet<Room> Rooms { get; }
    DbSet<Appointment> Appointments { get; }
    DbSet<MedicalRecord> MedicalRecords { get; }
    DbSet<Medicine> Medicines { get; }
    DbSet<Prescription> Prescriptions { get; }
    DbSet<PrescriptionItem> PrescriptionItems { get; }
    DbSet<CoHospital.Domain.Entities.Billing> Billings { get; }


    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
