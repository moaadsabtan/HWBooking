using HotelBooking.Api.Models;

namespace HotelBooking.Api.Repositories;

public interface IGuestRepository : IRepository<Guest>
{
    Task<Guest?> GetByEmailAsync(string email);
}
