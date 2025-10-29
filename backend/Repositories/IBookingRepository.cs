using HotelBooking.Api.Models;

namespace HotelBooking.Api.Repositories;

public interface IBookingRepository : IRepository<Booking>
{
    Task<IEnumerable<Booking>> GetByGuestAsync(int guestId);
}
