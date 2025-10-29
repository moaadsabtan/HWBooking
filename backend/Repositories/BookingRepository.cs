using HotelBooking.Api.Data;
using HotelBooking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Api.Repositories;

public class BookingRepository : Repository<Booking>, IBookingRepository
{
    public BookingRepository(HotelDbContext context) : base(context) { }

    public async Task<IEnumerable<Booking>> GetByGuestAsync(int guestId)
    {
        return await _context.Bookings.Include(b => b.Room).Where(b => b.GuestId == guestId).ToListAsync();
    }
}
