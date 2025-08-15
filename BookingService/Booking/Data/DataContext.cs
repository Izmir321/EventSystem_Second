using Booking.Entities;
using Microsoft.EntityFrameworkCore;

namespace Booking.Data;

public class DataContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<BookingEntity> Bookings { get; set; }
    public DbSet<BookingOwnerEntity> BookingOwner { get; set; }
    public DbSet<BookingAddressEntity> BookingAddress { get; set; }
}
