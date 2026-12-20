using ELVORA.Data;
using ELVORA.Models;
using Microsoft.EntityFrameworkCore;

namespace ELVORA.Services;

public class PaymentService
{
    private readonly ApplicationDbContext _context;

    public PaymentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Payment> GetOrCreatePendingPaymentAsync(int bookingId)
    {
        var booking = await _context.Bookings
            .Include(b => b.Payments)
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if (booking == null)
        {
            throw new InvalidOperationException("Бронирование не найдено.");
        }

        if (booking.Status != "Ожидает оплаты")
        {
            throw new InvalidOperationException(
                "Это бронирование больше не ожидает оплаты.");
        }

        var payment = booking.Payments
            .FirstOrDefault(p => p.Status == "Ожидает оплаты");

        if (payment != null)
        {
            return payment;
        }

        payment = new Payment
        {
            BookingId = booking.Id,
            Amount = booking.TotalPrice,
            Currency = "RUB",
            Status = "Ожидает оплаты",
            CreatedAt = DateTime.UtcNow
        };

        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();

        return payment;
    }

    public async Task<Booking> ConfirmDemoPaymentAsync(int paymentId)
    {
        var payment = await _context.Payments
            .Include(p => p.Booking)
            .FirstOrDefaultAsync(p => p.Id == paymentId);

        if (payment == null || payment.Booking == null)
        {
            throw new InvalidOperationException("Платёж не найден.");
        }

        if (payment.Status != "Ожидает оплаты" ||
            payment.Booking.Status != "Ожидает оплаты")
        {
            throw new InvalidOperationException(
                "Этот платёж уже обработан или недоступен.");
        }

        payment.Status = "Успешно";
        payment.PaidAt = DateTime.UtcNow;
        payment.ProviderTransactionId =
            "DEMO-" + Guid.NewGuid().ToString("N")[..12].ToUpper();

        payment.Booking.Status = "Подтверждена";

        await _context.SaveChangesAsync();

        return payment.Booking;
    }

    public async Task<Booking?> GetBookingAsync(int bookingId)
    {
        return await _context.Bookings
            .Include(b => b.Room)
            .Include(b => b.Payments)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == bookingId);
    }
}
