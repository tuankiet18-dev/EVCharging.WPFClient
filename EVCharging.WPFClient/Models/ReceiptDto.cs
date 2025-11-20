using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EVCharging.WPFClient.Models
{
    public class ReceiptDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("totalCost")]
        public decimal TotalCost { get; set; }

        [JsonPropertyName("energyConsumed")]
        public double EnergyConsumed { get; set; }

        // Thêm các trường khác nếu muốn hiển thị (Ngày giờ, Tên trạm...)
    }
}
