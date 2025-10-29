using HotelBooking.Api.Models;

namespace HotelBooking.Api.Services;

public interface IRoomService
{
    Task<IEnumerable<Room>> SearchAvailableAsync(DateTime checkIn, DateTime checkOut);
    Task<Room?> GetAsync(int id);
}
