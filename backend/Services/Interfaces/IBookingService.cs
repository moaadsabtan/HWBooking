using HotelBooking.Api.Models;

namespace HotelBooking.Api.Services;

public interface IBookingService
{
    Task<Booking> CreateAsync(Booking booking);
    Task<Booking?> GetAsync(int id);
    Task UpdateAsync(int id, Booking booking);
    Task CancelAsync(int id);
    Task<IEnumerable<Booking>> GetByGuestAsync(int guestId);
}
