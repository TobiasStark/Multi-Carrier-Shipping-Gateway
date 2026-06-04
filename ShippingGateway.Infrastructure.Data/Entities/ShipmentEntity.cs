using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShippingGateway.Infrastructure.Data.Entities;

[Table("Shipments")]
public class ShipmentEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string RecipientName { get; set; } = string.Empty;

    [Required]
    [MaxLength(2)]
    public string Country { get; set; } = string.Empty;

    [Required]
    public decimal WeightKg { get; set; }

    [Required]
    public decimal LengthCm { get; set; }

    [Required]
    public decimal WidthCm { get; set; }

    [Required]
    public decimal HeightCm { get; set; }

    [Required]
    [MaxLength(50)]
    public string Provider { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string TrackingNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "Created";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<ShipmentHistoryEntity> History { get; set; } = new List<ShipmentHistoryEntity>();
}