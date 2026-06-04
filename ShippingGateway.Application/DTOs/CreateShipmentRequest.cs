using System.ComponentModel.DataAnnotations;

namespace ShippingGateway.Application.DTOs;

public class CreateShipmentRequest
{
    [Required(ErrorMessage = "Recipient name is required")]
    [MaxLength(100, ErrorMessage = "Recipient name cannot exceed 100 characters")]
    public string RecipientName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Country is required")]
    [Length(2, 2, ErrorMessage = "Country must be a 2-letter ISO code")]
    public string Country { get; set; } = string.Empty;

    [Required(ErrorMessage = "Weight is required")]
    [Range(0.01, 50, ErrorMessage = "Weight must be between 0.01 and 50 kg")]
    public decimal WeightKg { get; set; }

    [Required(ErrorMessage = "Length is required")]
    [Range(0.1, 200, ErrorMessage = "Length must be between 0.1 and 200 cm")]
    public decimal LengthCm { get; set; }

    [Required(ErrorMessage = "Width is required")]
    [Range(0.1, 200, ErrorMessage = "Width must be between 0.1 and 200 cm")]
    public decimal WidthCm { get; set; }

    [Required(ErrorMessage = "Height is required")]
    [Range(0.1, 200, ErrorMessage = "Height must be between 0.1 and 200 cm")]
    public decimal HeightCm { get; set; }
}