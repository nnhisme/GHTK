using System.Text.Json.Serialization;

namespace Ghtk.Api.Models
{
    public class SubmitOrderResponse : ApiResultsGeneral
    {
        [JsonPropertyName("order")]
        public OrderResponse Order { get; set; } = null!;
    }

    public class OrderResponse
    {
        [JsonPropertyName("partner_id")]
        public string PartnerId { get; set; } = string.Empty;

        [JsonPropertyName("label")]
        public string Label { get; set; } = string.Empty;

        [JsonPropertyName("area")]
        public int Area { get; set; }

        [JsonPropertyName("fee")]
        public double Fee { get; set; }

        [JsonPropertyName("insurance_fee")]
        public double InsuranceFee { get; set; }

        [JsonPropertyName("tracking_id")]
        public string TrackingId { get; set; } = string.Empty;

        [JsonPropertyName("estimated_pick_time")]
        public string EstimatedPickTime { get; set; } = string.Empty;

        [JsonPropertyName("estimated_deliver_time")]
        public string EstimatedDeliverTime { get; set; } = string.Empty;

        [JsonPropertyName("products")]
        public List<object> Products { get; set; } = [];

        [JsonPropertyName("status_id")]
        public long StatusId { get; set; }
    }
}
