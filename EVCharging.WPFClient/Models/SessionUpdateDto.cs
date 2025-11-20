using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EVCharging.WPFClient.Models
{
    public class SessionUpdateDto
    {
        [JsonPropertyName("sessionId")]
        public int SessionId { get; set; }

        [JsonPropertyName("batteryPercentage")]
        public double BatteryPercentage { get; set; }

        [JsonPropertyName("energyConsumed")]
        public double EnergyConsumed { get; set; }

        [JsonPropertyName("cost")]
        public decimal Cost { get; set; }

        [JsonPropertyName("timeRemainTotalSeconds")]
        public int TimeRemainTotalSeconds { get; set; }
    }
}
