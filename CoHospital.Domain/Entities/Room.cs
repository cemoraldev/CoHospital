using System;
using System.Collections.Generic;
using System.Text;

namespace CoHospital.Domain.Entities
{
    public class Room
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; } = default!;
        public int Capacity { get; set; }
        public bool IsAvailable { get; set; } = true;
    }
}
