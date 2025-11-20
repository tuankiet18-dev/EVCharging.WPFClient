using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EVCharging.WPFClient.Models
{
    public class ReceiptDetailDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("createAt")]
        public DateTime CreateAt { get; set; }

        [JsonPropertyName("packageName")]
        public string PackageName { get; set; }

        [JsonPropertyName("energyConsumed")]
        public double EnergyConsumed { get; set; } // Ở chi tiết mới có cái này

        [JsonPropertyName("totalCost")]
        public decimal TotalCost { get; set; }

        [JsonPropertyName("paymentMethod")]
        public string PaymentMethod { get; set; }

        // Danh sách các phiên sạc con (nếu cần hiển thị)
        [JsonPropertyName("chargingSessions")]
        public List<ChargingSessionSimpleDto> ChargingSessions { get; set; }
    }

    public class ChargingSessionSimpleDto
    {
        [JsonPropertyName("chargingPostCode")]
        public string ChargingPostCode { get; set; }

        [JsonPropertyName("energyUsed")]
        public double EnergyUsed { get; set; }
    }
}
