using HotelBooking.Api.Models;

namespace HotelBooking.Api.Services;

public interface IGuestService
{
    Task<Guest> CreateOrGetAsync(Guest guest);
    Task<Guest?> GetAsync(int id);
}
