namespace Ghtk.Api.Models
{
    public class CreateOrderRequest
    {
        public string OrderId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerAddress { get; set; }
        public string CustomerPhone { get; set; }
        public decimal OrderAmount { get; set; }
        // Add other properties as needed for the order creation
    }
}