using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EVCharging.WPFClient.Models
{
    public class VehicleResponseDto
    {
        [JsonPropertyName("vehicleId")]
        public int Id { get; set; }

        [JsonPropertyName("plate")]
        public string Plate { get; set; }

        [JsonPropertyName("model")]
        public string Model { get; set; }

        // Thêm thuộc tính này để hiển thị đẹp trên ComboBox
        // Ví dụ: "59A-123.45 (VF8)"
        [JsonIgnore]
        public string DisplayName => $"{Plate} ({Model})";
    }
}
