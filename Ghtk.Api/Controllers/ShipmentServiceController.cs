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
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest createOrderRequest)
        {
            // Implement your logic to create a shipment here
            // For example, you might call a service that handles shipment creation

            // Return a response indicating success or failure
            return Ok(new { message = "Shipment created successfully" });
        }
    }
}