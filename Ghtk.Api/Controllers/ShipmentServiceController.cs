using Ghtk.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ghtk.Api.Controllers
{
    [Route("/services/shipment")]
    [ApiController]
    public class ShipmentServiceController : ControllerBase
    {
        public ShipmentServiceController()
        {
        }

        [HttpPost]
        [Route("order")]
        [Authorize(AuthenticationSchemes = "XClientSource")]
        public async Task<IActionResult> SubmitOrder([FromBody] SubmitOrderRequest submitOrderRequest)
        {
            var submitOrderResponse = new SubmitOrderResponse
            {
                Success = true,
                Message = "Order submitted successfully",
                Order = new OrderResponse
                {
                    PartnerId = "123456",
                    Label = "GHTK123456",
                    Area = 1,
                    Fee = 10000.0,
                    InsuranceFee = 500.0,
                    TrackingId = 9876543210,
                    EstimatedPickTime = DateTime.UtcNow.AddHours(2).ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    EstimatedDeliverTime = DateTime.UtcNow.AddDays(3).ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    Products = new List<object>(),
                    StatusId = 1
                }
            };
            return Ok(submitOrderResponse);
        }

        [HttpGet]
        [Route("v2/{id}")]
        public IActionResult GetOrderStatus(string id)
        {
            var orderStatusResponse = new StatusOrderResponse
            {
                Success = true,
                Message = "Order status retrieved successfully",
                Order = new OrderStatus
                {
                    LabelId = "GHTK123456",
                    PartnerId = 123456,
                    Status = 1,
                    StatusText = "In Transit",
                    Created = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    Modified = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    Message = "Your order is on the way.",
                    PickDate = DateTime.UtcNow.AddDays(-1),
                    DeliverDate = DateTime.UtcNow.AddDays(2),
                    CustomerFullname = "John Doe",
                    CustomerTel = "0123456789",
                    Address = "123 Main St, City, Country",
                    StorageDay = 3,
                    ShipMoney = 10000,
                    Insurance = 500,
                    Value = 150000,
                    Weight = 2000,
                    PickMoney = 0,
                    IsFreeship = 0,
                    ExtFees = new List<ExtFee>()
                }
            };
            return Ok(orderStatusResponse);
        }

        [HttpPost]
        [Route("cancel/{id}")]
        public IActionResult CancelOrder(string id)
        {
            var result = new ApiResultsGeneral
            {
                Success = true,
                Message = $"Order with ID {id} has been canceled successfully."
            };

            return Ok();
        }
    }
}