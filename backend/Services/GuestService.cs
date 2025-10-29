using HotelBooking.Api.Models;
using HotelBooking.Api.Repositories;

namespace HotelBooking.Api.Services;

public class GuestService : IGuestService
{
    private readonly IUnitOfWork _uow;
    public GuestService(IUnitOfWork uow) => _uow = uow;

    public async Task<Guest> CreateOrGetAsync(Guest guest)
    {
        var existing = await _uow.Guests.GetByEmailAsync(guest.Email);
        if (existing != null) return existing;
        await _uow.Guests.AddAsync(guest);
        await _uow.CommitAsync();
        return guest;
    }

    public async Task<Guest?> GetAsync(int id) => await _uow.Guests.GetAsync(id);
}
