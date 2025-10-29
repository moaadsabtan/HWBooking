using HotelBooking.Api.Data;

namespace HotelBooking.Api.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly HotelDbContext _context;
    public IRoomRepository Rooms { get; }
    public IBookingRepository Bookings { get; }
    public IGuestRepository Guests { get; }

    public UnitOfWork(HotelDbContext context, IRoomRepository rooms, IBookingRepository bookings, IGuestRepository guests)
    {
        _context = context;
        Rooms = rooms;
        Bookings = bookings;
        Guests = guests;
    }

    public async Task<int> CommitAsync() => await _context.SaveChangesAsync();
    public void Dispose() => _context.Dispose();
}
