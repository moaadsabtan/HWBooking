using HotelBooking.Api.Data;
using HotelBooking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Api.Repositories;

public class RoomRepository : Repository<Room>, IRoomRepository
{
    public RoomRepository(HotelDbContext context) : base(context) { }

    public async Task<IEnumerable<Room>> GetAvailableRoomsAsync(DateTime checkIn, DateTime checkOut)
    {
        var bookedRoomIds = await _context.Bookings
            .Where(b => b.CheckIn < checkOut && b.CheckOut > checkIn && b.Status != BookingStatus.Cancelled)
            .Select(b => b.RoomId)
            .Distinct()
            .ToListAsync();

        return await _dbSet.Where(r => !bookedRoomIds.Contains(r.Id)).ToListAsync();
    }
}
