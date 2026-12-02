using Ghtk.Api.Models;
using Ghtk.Repository.Abstractions;
using Ghtk.Repository.Abstractions.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ghtk.Api.Controllers
{
    [Route("/services/shipment")]
    [ApiController]
    public class ShipmentServiceController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;
        public ShipmentServiceController(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        [HttpPost]
        [Route("order")]
        [Authorize(AuthenticationSchemes = "XClientSource")]
        public async Task<IActionResult> SubmitOrder([FromBody] SubmitOrderRequest submitOrderRequest)
        {
            var partnerId = this.User.FindFirst("PartnerId")?.Value;
            if (string.IsNullOrEmpty(partnerId))
            {
                return Unauthorized(new { Success = false, Message = "PartnerId is missing in the token." });
            }

            var orderEntity = new Order
            {
                Id = submitOrderRequest.Order.Id,
                PartnerId = partnerId,
                PickName = submitOrderRequest.Order.PickName,
                PickAddress = submitOrderRequest.Order.PickAddress,
                PickProvince = submitOrderRequest.Order.PickProvince,
                PickDistrict = submitOrderRequest.Order.PickDistrict,
                PickWard = submitOrderRequest.Order.PickWard,
                PickTel = submitOrderRequest.Order.PickTel,
                Tel = submitOrderRequest.Order.Tel,
                Name = submitOrderRequest.Order.Name,
                Address = submitOrderRequest.Order.Address,
                Province = submitOrderRequest.Order.Province,
                District = submitOrderRequest.Order.District,
                Ward = submitOrderRequest.Order.Ward,
                Hamlet = submitOrderRequest.Order.Hamlet,
                IsFreeship = submitOrderRequest.Order.IsFreeship,
                PickDate = submitOrderRequest.Order.PickDate,
                PickMoney = submitOrderRequest.Order.PickMoney,
                Note = submitOrderRequest.Order.Note,
                Value = submitOrderRequest.Order.Value,
                Transport = submitOrderRequest.Order.Transport,
                PickOption = submitOrderRequest.Order.PickOption,
                TrackingId = Guid.NewGuid().ToString(),
                Status = 1, // Example status code for "Submitted"
                Products = submitOrderRequest.Products.Select(p => new Ghtk.Repository.Abstractions.Entities.Product
                {
                    Name = p.Name,
                    Weight = p.Weight,
                    Quantity = p.Quantity,
                    ProductCode = p.ProductCode
                }).ToList()
            };

            var createdOrder = await _orderRepository.CreateOrderAsync(orderEntity);

            var submitOrderResponse = new SubmitOrderResponse
            {
                Success = true,
                Message = "Order submitted successfully",
                Order = new OrderResponse
                {
                    PartnerId = partnerId,
                    Label = createdOrder.Id,
                    Area = 1, // Example area code
                    Fee = 10000, // Example fee
                    InsuranceFee = 500, // Example insurance fee
                    TrackingId = createdOrder.TrackingId,
                    EstimatedPickTime = createdOrder.PickDate.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    EstimatedDeliverTime = createdOrder.PickDate.AddDays(3).ToString("yyyy-MM-ddTHH:mm:ssZ"), // Example delivery time
                    Products = createdOrder.Products.Select(p => new
                    {
                        p.Name,
                        p.Weight,
                        p.Quantity,
                        p.ProductCode
                    }).ToList<object>(),
                }
            };
            return Ok(submitOrderResponse);
        }

        [HttpGet]
        [Route("v2/{id}")]
        public async Task<IActionResult> GetOrderStatus(string id)
        {
            var partnerId = this.User.FindFirst("PartnerId")?.Value;
            Order order = await _orderRepository.FindOrderAsync(id, partnerId!);
            if (order == null)
            {
                return NotFound(new ApiResultsGeneral
                {
                    Success = false,
                    Message = $"Order with ID {id} not found."
                });
            }

            var orderStatusResponse = new StatusOrderResponse
            {
                Success = true,
                Message = "Order status retrieved successfully",
                Order = new OrderStatus
                {
                    LabelId = order.Id,
                    PartnerId = long.Parse(order.PartnerId),
                    Status = 1, // Example status code
                    StatusText = "In Transit", // Example status text
                    Message = "Your order is on the way.", // Example message
                    PickDate = order.PickDate,
                    DeliverDate = order.PickDate.AddDays(3), // Example delivery date
                    CustomerFullname = order.Name,
                    CustomerTel = order.Tel,
                    Address = $"{order.Address}, {order.Ward}, {order.District}, {order.Province}",
                    StorageDay = 0, // Example storage day
                    ShipMoney = 10000, // Example shipping money
                    Insurance = 500, // Example insurance fee'
                    Value = order.Value
                }
            };
            return Ok(orderStatusResponse);
        }

        [HttpPost]
        [Route("cancel/{id}")]
        public async Task<IActionResult> CancelOrder(string id)
        {
            var partnerId = this.User.FindFirst("PartnerId")?.Value;
            if (string.IsNullOrEmpty(partnerId))
            {
                return Unauthorized(new { Success = false, Message = "PartnerId is missing in the token." });
            }

            Order order = await _orderRepository.FindOrderAsync(id, partnerId!);
            if (order == null)
            {
                return NotFound(new ApiResultsGeneral
                {
                    Success = false,
                    Message = $"Order with ID {id} not found."
                });
            }

            var isCanceled = await _orderRepository.CancelOrderAsync(id, partnerId!);
            if (!isCanceled)
            {
                return BadRequest(new ApiResultsGeneral
                {
                    Success = false,
                    Message = $"Failed to cancel order with ID {id}."
                });
            }

            return Ok(new ApiResultsGeneral
            {
                Success = true,
                Message = $"Order with ID {id} has been canceled successfully."
            });
        }
    }
}