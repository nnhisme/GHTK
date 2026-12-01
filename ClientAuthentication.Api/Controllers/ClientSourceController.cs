using Microsoft.AspNetCore.Mvc;

namespace ClientAuthentication.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClientSourceController : ControllerBase
{
    private readonly IClientSourceAuthenticationHandler _clientSourceAuthenticationHandler;
    public ClientSourceController(IClientSourceAuthenticationHandler clientSourceAuthenticationHandler)
    {
        _clientSourceAuthenticationHandler = clientSourceAuthenticationHandler;
    }

    [HttpGet("{id}")]
    public IActionResult GetClientSource(string id)
    {
        if (_clientSourceAuthenticationHandler.Validate(id))
        {
            return Ok(new { Message = "Client source is valid." });
        }
        else
        {
            return NotFound(new { Message = "Client source is invalid or not found." });
        }
    }
}