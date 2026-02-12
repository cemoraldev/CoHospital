using System;
using System.Collections.Generic;
using System.Text;

namespace CoHospital.Domain.Entities
{
    public class Appointment
    {
        public int Id { get; set; }

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = default!;

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = default!;

        public DateTime AppointmentDate { get; set; }
        public bool IsCancelled { get; set; } = false;

        public MedicalRecord? MedicalRecord { get; set; }

        public Billing? Billing { get; set; }
    }
}
