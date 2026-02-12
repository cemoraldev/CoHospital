using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace CoHospital.Domain.Entities
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;

        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    }
}
