using ELVORA.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELVORA.Controllers;

public class RoomsController : Controller
{
    private readonly ApplicationDbContext _context;

    public RoomsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var rooms = await _context.Rooms
            .AsNoTracking()
            .Where(room => room.IsAvailable)
            .OrderBy(room => room.PricePerNight)
            .ToListAsync();

        return View(rooms);
    }

    public async Task<IActionResult> Details(int id)
    {
        var room = await _context.Rooms
            .AsNoTracking()
            .FirstOrDefaultAsync(room => room.Id == id);

        if (room == null)
        {
            return NotFound();
        }

        return View(room);
    }
}
