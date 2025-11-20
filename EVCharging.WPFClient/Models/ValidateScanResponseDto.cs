using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EVCharging.WPFClient.Models
{
    public class ValidateScanResponseDto
    {
        public string Message { get; set; }
        public int PostId { get; set; }
        public int? ReservationId { get; set; }
        public int? VehicleId { get; set; }
    }
}
