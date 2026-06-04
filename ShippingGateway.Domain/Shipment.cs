namespace ShippingGateway.Domain;

public class Shipment
{
    public string RecipientName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public decimal WeightKg { get; set; }
    public decimal LengthCm { get; set; }
    public decimal WidthCm { get; set; }
    public decimal HeightCm { get; set; }
}