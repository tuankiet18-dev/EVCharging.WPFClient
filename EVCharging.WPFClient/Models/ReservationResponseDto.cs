using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EVCharging.WPFClient.Models
{
    public class ReservationResponseDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("chargingPostId")]
        public int ChargingPostId { get; set; }

        [JsonPropertyName("vehicleId")]
        public int VehicleId { get; set; }

        // Thêm các trường khác nếu API của bạn trả về (như Status, StartTime...)
        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("timeSlotStart")]
        public DateTime TimeSlotStart { get; set; }

        [JsonPropertyName("timeSlotEnd")]
        public DateTime TimeSlotEnd { get; set; }
    }
}
