namespace HotelBooking.Api.Repositories;

public interface IUnitOfWork : IDisposable
{
    IRoomRepository Rooms { get; }
    IBookingRepository Bookings { get; }
    IGuestRepository Guests { get; }
    Task<int> CommitAsync();
}
