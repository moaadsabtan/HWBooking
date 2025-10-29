using Microsoft.AspNetCore.Mvc;
using HotelBooking.Api.Services;

namespace HotelBooking.Api.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _roomService;
    public RoomsController(IRoomService roomService) => _roomService = roomService;

    [HttpGet("availability")]
    public async Task<IActionResult> Availability([FromQuery] string checkin, [FromQuery] string checkout)
    {
        try
        {
            if (!DateTime.TryParseExact(checkin, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AssumeUniversal, out var checkinDate) ||
                !DateTime.TryParseExact(checkout, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AssumeUniversal, out var checkoutDate))
            {
                return BadRequest("Invalid date format. Use YYYY-MM-DD.");
            }

            // Ensure DateTimeKind is UTC
            checkinDate = DateTime.SpecifyKind(checkinDate, DateTimeKind.Utc);
            checkoutDate = DateTime.SpecifyKind(checkoutDate, DateTimeKind.Utc);

            var res = await _roomService.SearchAvailableAsync(checkinDate, checkoutDate);
            return Ok(res);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }


}
