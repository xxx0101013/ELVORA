using System.ComponentModel.DataAnnotations;

namespace ELVORA.Models;

public class Booking
{
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    public string BookingNumber { get; set; } =
        Guid.NewGuid().ToString("N")[..10].ToUpper();

    public int RoomId { get; set; }

    public Room? Room { get; set; }

    public string? UserId { get; set; }

    [Required]
    [StringLength(100)]
    public string GuestName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string GuestEmail { get; set; } = string.Empty;

    [Required]
    [Phone]
    public string GuestPhone { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime CheckIn { get; set; }

    [DataType(DataType.Date)]
    public DateTime CheckOut { get; set; }

    [Range(1, 10)]
    public int GuestsCount { get; set; }

    public decimal TotalPrice { get; set; }

    [Required]
    public string Status { get; set; } = "Ожидает оплаты";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
