using Microsoft.AspNetCore.Mvc;
using HotelBooking.Api.Services;
using HotelBooking.Api.Models;

namespace HotelBooking.Api.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;
    public BookingsController(IBookingService bookingService) => _bookingService = bookingService;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Booking booking)
    {
        try
        {
            var b = await _bookingService.CreateAsync(booking);
            return CreatedAtAction(nameof(Get), new { id = b.Id }, b);
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var b = await _bookingService.GetAsync(id);
        if (b == null) return NotFound();
        return Ok(b);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Booking booking)
    {
        try
        {
            await _bookingService.UpdateAsync(id, booking);
            return NoContent();
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _bookingService.CancelAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpGet("/api/guests/{guestId}/bookings") ]
    public async Task<IActionResult> GetByGuest(int guestId)
    {
        var list = await _bookingService.GetByGuestAsync(guestId);
        return Ok(list);
    }
}
