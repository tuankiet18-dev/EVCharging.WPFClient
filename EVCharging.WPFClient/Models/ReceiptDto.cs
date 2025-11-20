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

        [JsonPropertyName("createAt")]
        public DateTime CreateAt { get; set; }

        [JsonPropertyName("totalCost")]
        public decimal TotalCost { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }
    }

    public class PagedResult<T>
    {
        [JsonPropertyName("items")]
        public List<T> Items { get; set; }

        [JsonPropertyName("totalItemCount")]
        public int TotalItemCount { get; set; }
    }
}
