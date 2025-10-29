using Microsoft.AspNetCore.Mvc;
using HotelBooking.Api.Services;
using HotelBooking.Api.Models;

namespace HotelBooking.Api.Controllers;

[ApiController]
[Route("api/guests")]
public class GuestsController : ControllerBase
{
    private readonly IGuestService _guestService;
    public GuestsController(IGuestService guestService) => _guestService = guestService;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Guest guest)
    {
        var g = await _guestService.CreateOrGetAsync(guest);
        return CreatedAtAction(nameof(Get), new { id = g.Id }, g);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var g = await _guestService.GetAsync(id);
        if (g == null) return NotFound();
        return Ok(g);
    }
}
