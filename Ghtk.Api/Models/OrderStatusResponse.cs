using System.Text.Json.Serialization;

namespace Ghtk.Api.Models
{
    public class StatusOrderResponse : ApiResultsGeneral
    {
        [JsonPropertyName("order")]
        public OrderStatus Order { get; set; } = null!;
    }

    public class OrderStatus
    {
        [JsonPropertyName("label_id")]
        public string LabelId { get; set; } = string.Empty;

        [JsonPropertyName("partner_id")]
        public long PartnerId { get; set; }

        [JsonPropertyName("status")]
        public long Status { get; set; }

        [JsonPropertyName("status_text")]
        public string StatusText { get; set; } = string.Empty;

        [JsonPropertyName("created")]
        public string Created { get; set; } = string.Empty;

        [JsonPropertyName("modified")]
        public string Modified { get; set; } = string.Empty;

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("pick_date")]
        public DateTimeOffset PickDate { get; set; }

        [JsonPropertyName("deliver_date")]
        public DateTimeOffset DeliverDate { get; set; }

        [JsonPropertyName("customer_fullname")]
        public string CustomerFullname { get; set; } = string.Empty;

        [JsonPropertyName("customer_tel")]
        public string CustomerTel { get; set; } = string.Empty;

        [JsonPropertyName("address")]
        public string Address { get; set; } = string.Empty;

        [JsonPropertyName("storage_day")]
        public int StorageDay { get; set; }

        [JsonPropertyName("ship_money")]
        public int ShipMoney { get; set; }

        [JsonPropertyName("insurance")]
        public int Insurance { get; set; }

        [JsonPropertyName("value")]
        public long Value { get; set; }

        [JsonPropertyName("weight")]
        public int Weight { get; set; }

        [JsonPropertyName("pick_money")]
        public int PickMoney { get; set; }

        [JsonPropertyName("is_freeship")]
        public int IsFreeship { get; set; }

        [JsonPropertyName("ext_fees")]
        public List<ExtFee> ExtFees { get; set; } = [];
    }

    public class ExtFee
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("amount")]
        public long Amount { get; set; }
    }
}
