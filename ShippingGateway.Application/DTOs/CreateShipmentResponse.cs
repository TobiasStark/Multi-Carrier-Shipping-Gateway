namespace ShippingGateway.Application.DTOs;

public class CreateShipmentResponse
{
    public bool Success { get; set; }
    public string TrackingNumber { get; set; } = string.Empty;
    public string Provider { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}