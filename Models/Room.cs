using System.ComponentModel.DataAnnotations;

namespace ELVORA.Models;

public class Room
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Range(0, 1000000)]
    public decimal PricePerNight { get; set; }

    [Range(1, 10)]
    public int Capacity { get; set; }

    public string ImageUrl { get; set; } = "/images/room-default.jpg";

    public bool IsAvailable { get; set; } = true;
}
