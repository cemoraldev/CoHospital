using System;
using System.Collections.Generic;
using System.Text;

namespace CoHospital.Domain.Entities
{
    public class Doctor
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string Specialty { get; set; } = default!;
        public string Phone { get; set; } = default!;

        public int DepartmentId { get; set; }
        public Department Department { get; set; } = default!;

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
