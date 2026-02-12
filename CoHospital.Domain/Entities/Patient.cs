using System;
using System.Collections.Generic;
using System.Text;

namespace CoHospital.Domain.Entities
{
    public class Patient
    {
        public int Id { get; set; }
        public string TcNo { get; set; } = default!;
        public string FullName { get; set; } = default!;
        public DateTime BirthDate { get; set; }
        public string Gender { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Address { get; set; } = default!;

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
