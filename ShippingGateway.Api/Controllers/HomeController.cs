using Microsoft.AspNetCore.Mvc;

namespace ShippingGateway.Api.Controllers;

[ApiController]
[Route("")]
public class HomeController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            message = "Shipping Gateway API",
            version = "1.0.0",
            endpoints = new[]
            {
                "POST /api/shipments - Create a new shipment",
                "GET /health - Health check endpoint"
            }
        });
    }
}