using System.ComponentModel.DataAnnotations;

namespace ELVORA.Models;

public class Payment
{
    public int Id { get; set; }

    public int BookingId { get; set; }

    public Booking? Booking { get; set; }

    [Required]
    [StringLength(30)]
    public string PaymentNumber { get; set; } =
        Guid.NewGuid().ToString("N")[..10].ToUpper();

    public decimal Amount { get; set; }

    public string Currency { get; set; } = "RUB";

    [Required]
    public string Status { get; set; } = "Ожидает оплаты";

    public string? ProviderTransactionId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? PaidAt { get; set; }
}
