using Microsoft.EntityFrameworkCore;
using HotelBooking.Api.Models;

namespace HotelBooking.Api.Data;

public class HotelDbContext : DbContext
{
    public HotelDbContext(DbContextOptions<HotelDbContext> opts) : base(opts) { }

    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Guest> Guests => Set<Guest>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Booking>()
        .HasKey(b => b.Id);

        modelBuilder.Entity<Room>().HasData(
            new Room { Id = 1, RoomNumber = "101", RoomType = RoomType.Standard, Status = "Available" },
            new Room { Id = 2, RoomNumber = "102", RoomType = RoomType.Deluxe, Status = "Available" },
            new Room { Id = 3, RoomNumber = "201", RoomType = RoomType.Suite, Status = "Available" }
        );
    }
}
