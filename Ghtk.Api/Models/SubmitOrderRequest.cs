
using System.Text.Json.Serialization;

namespace Ghtk.Api.Models
{
    public class SubmitOrderRequest
    {
        [JsonPropertyName("products")]
        public List<Product> Products { get; set; } = [];

        [JsonPropertyName("order")]
        public OrderRequest Order { get; set; } = null!;
    }

    public class OrderRequest
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("pick_name")]
        public string PickName { get; set; } = string.Empty;

        [JsonPropertyName("pick_address")]
        public string PickAddress { get; set; } = string.Empty;

        [JsonPropertyName("pick_province")]
        public string PickProvince { get; set; } = string.Empty;

        [JsonPropertyName("pick_district")]
        public string PickDistrict { get; set; } = string.Empty;

        [JsonPropertyName("pick_ward")]
        public string PickWard { get; set; } = string.Empty;

        [JsonPropertyName("pick_tel")]
        public string PickTel { get; set; } = string.Empty;

        [JsonPropertyName("tel")]
        public string Tel { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("address")]
        public string Address { get; set; } = string.Empty;

        [JsonPropertyName("province")]
        public string Province { get; set; } = string.Empty;

        [JsonPropertyName("district")]
        public string District { get; set; } = string.Empty;

        [JsonPropertyName("ward")]
        public string Ward { get; set; } = string.Empty;

        [JsonPropertyName("hamlet")]
        public string Hamlet { get; set; } = string.Empty;

        [JsonPropertyName("is_freeship")]
        public int IsFreeship { get; set; }

        [JsonPropertyName("pick_date")]
        public DateTimeOffset PickDate { get; set; }

        [JsonPropertyName("pick_money")]
        public long PickMoney { get; set; }

        [JsonPropertyName("note")]
        public string Note { get; set; } = string.Empty;

        [JsonPropertyName("value")]
        public long Value { get; set; }

        [JsonPropertyName("transport")]
        public string Transport { get; set; } = string.Empty;

        [JsonPropertyName("pick_option")]
        public string PickOption { get; set; } = string.Empty;

        [JsonPropertyName("gam_solutions")]
        public List<GamSolution> GamSolutions { get; set; } = [];
    }

    public class GamSolution
    {
        [JsonPropertyName("solution_id")]
        public long SolutionId { get; set; }
    }

    public class Product
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("weight")]
        public double Weight { get; set; }

        [JsonPropertyName("quantity")]
        public long Quantity { get; set; }

        [JsonPropertyName("product_code")]
        public long ProductCode { get; set; }
    }
}
