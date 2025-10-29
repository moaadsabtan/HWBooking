using HotelBooking.Api.Models;
using HotelBooking.Api.Repositories;

namespace HotelBooking.Api.Services;

public class BookingService : IBookingService
{
    private readonly IUnitOfWork _uow;
    public BookingService(IUnitOfWork uow) => _uow = uow;

    public async Task<Booking> CreateAsync(Booking booking)
    {
        if (booking.CheckOut <= booking.CheckIn) throw new ArgumentException("CheckOut must be after CheckIn");

        // availability check
        var conflicts = await _uow.Bookings.FindAsync(b => b.RoomId == booking.RoomId && b.CheckIn < booking.CheckOut && b.CheckOut > booking.CheckIn && b.Status != BookingStatus.Cancelled);
        if (conflicts.Any()) throw new InvalidOperationException("Room already booked for these dates");

        booking.TotalAmount = (decimal)(booking.CheckOut - booking.CheckIn).TotalDays * 100m;
        await _uow.Bookings.AddAsync(booking);
        await _uow.CommitAsync();
        return booking;
    }

    public async Task<Booking?> GetAsync(int id) => await _uow.Bookings.GetAsync(id);

    public async Task UpdateAsync(int id, Booking booking)
    {
        var existing = await _uow.Bookings.GetAsync(id);
        if (existing == null) throw new KeyNotFoundException("Booking not found");
        if (booking.CheckOut <= booking.CheckIn) throw new ArgumentException("CheckOut must be after CheckIn");

        var conflicts = await _uow.Bookings.FindAsync(b => b.Id != id && b.RoomId == booking.RoomId && b.CheckIn < booking.CheckOut && b.CheckOut > booking.CheckIn && b.Status != BookingStatus.Cancelled);
        if (conflicts.Any()) throw new InvalidOperationException("Room already booked for these dates");

        existing.RoomId = booking.RoomId;
        existing.CheckIn = booking.CheckIn;
        existing.CheckOut = booking.CheckOut;
        existing.Status = booking.Status;
        existing.TotalAmount = (decimal)(existing.CheckOut - existing.CheckIn).TotalDays * 100m;

        _uow.Bookings.Update(existing);
        await _uow.CommitAsync();
    }

    public async Task CancelAsync(int id)
    {
        var existing = await _uow.Bookings.GetAsync(id);
        if (existing == null) throw new KeyNotFoundException("Booking not found");
        existing.Status = BookingStatus.Cancelled;
        _uow.Bookings.Update(existing);
        await _uow.CommitAsync();
    }

    public async Task<IEnumerable<Booking>> GetByGuestAsync(int guestId) => await _uow.Bookings.GetByGuestAsync(guestId);
}
