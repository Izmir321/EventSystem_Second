
using Microsoft.EntityFrameworkCore;
using Persistent.Entities;

namespace Persistent.Contexts;

public class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
{
    public DbSet<EventEntity> Events { get; set; }
    public DbSet<PackageEntity> Packages { get; set; }
    public DbSet<EventPackageEntity> EventsPackages { get; set; }
}



