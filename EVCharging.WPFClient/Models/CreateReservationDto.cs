using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EVCharging.WPFClient.Models
{
    public class CreateReservationDto
    {
        public int VehicleId { get; set; }
        public int ChargingPostId { get; set; }
        public DateTime TimeSlotStart { get; set; }
        public int SlotCount { get; set; } // Số giờ đặt (1-4)
    }
}
