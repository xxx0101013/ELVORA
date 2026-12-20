using ELVORA.Data;
using ELVORA.Models;
using ELVORA.Models.ViewModels;
using ELVORA.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELVORA.Controllers;

public class BookingsController : Controller
{
    private readonly BookingService _bookingService;
    private readonly ApplicationDbContext _context;

    public BookingsController(
        BookingService bookingService,
        ApplicationDbContext context)
    {
        _bookingService = bookingService;
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Create(int roomId)
    {
        var room = await _context.Rooms
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == roomId);

        if (room == null || !room.IsAvailable)
        {
            return NotFound();
        }

        ViewBag.Room = room;

        return View(new BookingViewModel
        {
            RoomId = room.Id,
            GuestsCount = 1,
            CheckIn = DateTime.Today.AddDays(1),
            CheckOut = DateTime.Today.AddDays(2)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingViewModel model)
    {
        var room = await _context.Rooms
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == model.RoomId);

        if (room == null || !room.IsAvailable)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Room = room;
            return View(model);
        }

        try
        {
            var booking = await _bookingService.CreateBookingAsync(model);

            return RedirectToAction(
                "Index",
                "Payments",
                new { bookingId = booking.Id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewBag.Room = room;
            return View(model);
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        var booking = await _context.Bookings
            .Include(b => b.Room)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null)
        {
            return NotFound();
        }

        return View(booking);
    }
}