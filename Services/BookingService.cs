using ELVORA.Data;
using ELVORA.Models;
using ELVORA.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace ELVORA.Services;

public class BookingService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public BookingService(
        ApplicationDbContext context,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Booking> CreateBookingAsync(BookingViewModel model)
    {
        if (model.CheckIn.Date < DateTime.Today)
        {
            throw new InvalidOperationException(
                "Дата заезда не может быть в прошлом.");
        }

        if (model.CheckOut.Date <= model.CheckIn.Date)
        {
            throw new InvalidOperationException(
                "Дата выезда должна быть позже даты заезда.");
        }

        var room = await _context.Rooms
            .FirstOrDefaultAsync(r =>
                r.Id == model.RoomId && r.IsAvailable);

        if (room == null)
        {
            throw new InvalidOperationException(
                "Выбранный номер сейчас недоступен.");
        }

        if (model.GuestsCount > room.Capacity)
        {
            throw new InvalidOperationException(
                $"В этом номере могут разместиться не более {room.Capacity} гостей.");
        }

        var hasConflict = await _context.Bookings.AnyAsync(b =>
            b.RoomId == model.RoomId &&
            (b.Status == "Ожидает оплаты" ||
             b.Status == "Подтверждена") &&
            b.CheckIn < model.CheckOut.Date &&
            b.CheckOut > model.CheckIn.Date);

        if (hasConflict)
        {
            throw new InvalidOperationException(
                "На выбранные даты номер уже забронирован. Выберите другие даты.");
        }

        var nights = (model.CheckOut.Date - model.CheckIn.Date).Days;
        var totalPrice = room.PricePerNight * nights;

        var userId = _httpContextAccessor.HttpContext?
            .User.FindFirstValue(ClaimTypes.NameIdentifier);

        var booking = new Booking
        {
            UserId = userId,
            RoomId = room.Id,
            GuestName = model.GuestName,
            GuestEmail = model.GuestEmail,
            GuestPhone = model.GuestPhone,
            CheckIn = model.CheckIn.Date,
            CheckOut = model.CheckOut.Date,
            GuestsCount = model.GuestsCount,
            TotalPrice = totalPrice,
            Status = "Ожидает оплаты",
            CreatedAt = DateTime.UtcNow
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        return booking;
    }
}