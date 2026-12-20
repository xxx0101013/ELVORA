using ELVORA.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELVORA.Controllers;

public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.RoomsCount = await _context.Rooms.CountAsync();

        ViewBag.BookingsCount = await _context.Bookings.CountAsync();

        ViewBag.PendingBookings = await _context.Bookings
            .CountAsync(b => b.Status == "Ожидает оплаты");

        ViewBag.TotalRevenue = await _context.Payments
            .Where(p => p.Status == "Успешно")
            .SumAsync(p => (decimal?)p.Amount) ?? 0;

        var bookings = await _context.Bookings
            .Include(b => b.Room)
            .AsNoTracking()
            .OrderByDescending(b => b.CreatedAt)
            .Take(10)
            .ToListAsync();

        return View(bookings);
    }
}
