using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShippingGateway.Infrastructure.Data.Entities;

[Table("ShipmentHistory")]
public class ShipmentHistoryEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ShipmentId { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Message { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [ForeignKey("ShipmentId")]
    public ShipmentEntity Shipment { get; set; } = null!;
}