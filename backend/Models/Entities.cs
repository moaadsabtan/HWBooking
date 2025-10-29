using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Api.Models;

public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public enum RoomType { Standard, Deluxe, Suite }
public enum BookingStatus { Pending, Confirmed, Cancelled }

public class Room : BaseEntity
{
    [Required] public string RoomNumber { get; set; } = string.Empty;
    public RoomType RoomType { get; set; }
    public string Status { get; set; } = "Available";
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}

public class Guest : BaseEntity
{
    [Required] public string FirstName { get; set; } = string.Empty;
    [Required] public string LastName { get; set; } = string.Empty;
    [Required] public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
}

public class Booking : BaseEntity
{
    [Required] public int GuestId { get; set; }
    public Guest? Guest { get; set; }
    [Required] public int RoomId { get; set; }
    public Room? Room { get; set; }
    [Required] public DateTime CheckIn { get; set; }
    [Required] public DateTime CheckOut { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public decimal TotalAmount { get; set; }
}

public class AuditLog : BaseEntity
{
    [Required] public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
