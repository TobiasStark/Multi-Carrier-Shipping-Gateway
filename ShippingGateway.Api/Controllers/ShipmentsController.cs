using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShippingGateway.Application;
using ShippingGateway.Application.DTOs;
using ShippingGateway.Application.Validators;
using ShippingGateway.Domain;

namespace ShippingGateway.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ShipmentsController : ControllerBase
{
    private readonly IShippingService _shippingService;
    private readonly IValidator<CreateShipmentRequest> _validator;
    private readonly ILogger<ShipmentsController> _logger;

    public ShipmentsController(
        IShippingService shippingService,
        IValidator<CreateShipmentRequest> validator,
        ILogger<ShipmentsController> logger)
    {
        _shippingService = shippingService;
        _validator = validator;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<CreateShipmentResponse>> CreateShipment([FromBody] CreateShipmentRequest request)
    {
        var correlationId = Request.Headers["X-Correlation-Id"].FirstOrDefault();
        _logger.LogInformation("CreateShipment request received. CorrelationId: {CorrelationId}", correlationId);

        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning("Validation failed. CorrelationId: {CorrelationId}, Errors: {Errors}", 
                correlationId, string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
            
            return BadRequest(new { errors = validationResult.Errors.Select(e => e.ErrorMessage) });
        }

        var shipment = request.Adapt<Shipment>();
        var result = await _shippingService.CreateShipmentAsync(shipment);

        var response = result.Adapt<CreateShipmentResponse>();

        if (result.Success)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }
}