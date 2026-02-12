using System;
using System.Collections.Generic;
using System.Text;

namespace CoHospital.Domain.Entities
{
    public class PrescriptionItem
    {
        public int Id { get; set; }

        public int PrescriptionId { get; set; }
        public Prescription Prescription { get; set; } = default!;

        public int MedicineId { get; set; }
        public Medicine Medicine { get; set; } = default!;

        public int Quantity { get; set; }
    }
}
