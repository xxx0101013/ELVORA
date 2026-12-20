using ELVORA.Services;
using Microsoft.AspNetCore.Mvc;

namespace ELVORA.Controllers;

public class PaymentsController : Controller
{
    private readonly PaymentService _paymentService;

    public PaymentsController(PaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int bookingId)
    {
        try
        {
            var payment = await _paymentService
                .GetOrCreatePendingPaymentAsync(bookingId);

            return View(payment);
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(int paymentId)
    {
        try
        {
            var booking = await _paymentService
                .ConfirmDemoPaymentAsync(paymentId);

            return RedirectToAction(
                nameof(Success),
                new { bookingId = booking.Id });
        }
        catch (InvalidOperationException ex)
        {
            TempData["PaymentError"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    public async Task<IActionResult> Success(int bookingId)
    {
        var booking = await _paymentService.GetBookingAsync(bookingId);

        if (booking == null)
        {
            return NotFound();
        }

        return View(booking);
    }
}
