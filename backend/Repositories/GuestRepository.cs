using HotelBooking.Api.Data;
using HotelBooking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Api.Repositories;

public class GuestRepository : Repository<Guest>, IGuestRepository
{
    public GuestRepository(HotelDbContext context) : base(context) { }

    public async Task<Guest?> GetByEmailAsync(string email)
    {
        return await _context.Guests.FirstOrDefaultAsync(g => g.Email == email);
    }
}
