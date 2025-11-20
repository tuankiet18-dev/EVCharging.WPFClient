using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EVCharging.WPFClient.Models
{
    public class CreateChargingSessionDto
    {
        public int PostId { get; set; }
        public int? ReservationId { get; set; }
        public int? VehicleId { get; set; }
        public string VehiclePlate { get; set; } = string.Empty; // Dành cho vãng lai (optional)
    }
}
