using HotelBooking.Api.Models;
using HotelBooking.Api.Repositories;

namespace HotelBooking.Api.Services;

public class RoomService : IRoomService
{
    private readonly IUnitOfWork _uow;
    public RoomService(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<Room>> SearchAvailableAsync(DateTime checkIn, DateTime checkOut)
    {
        if (checkOut <= checkIn) throw new ArgumentException("CheckOut must be after CheckIn");
        return await _uow.Rooms.GetAvailableRoomsAsync(checkIn, checkOut);
    }

    public async Task<Room?> GetAsync(int id) => await _uow.Rooms.GetAsync(id);
}
