using Microsoft.EntityFrameworkCore;

namespace BedbankApi;

public class BedbankDbContext : DbContext
{
    public BedbankDbContext(DbContextOptions<BedbankDbContext> options) : base(options) { }

    // TABLOLAR
    public DbSet<Hotel> Hotels => Set<Hotel>();
    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<Inventory> Inventories => Set<Inventory>();
    public DbSet<Price> Prices => Set<Price>();
    public DbSet<Booking> Bookings => Set<Booking>();   // <<< Booking burada

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Inventory>().Property(p => p.Date).HasColumnType("date");

        modelBuilder.Entity<RoomType>().Property(p => p.BasePrice).HasColumnType("decimal(10,2)");

        modelBuilder.Entity<Price>().Property(p => p.Date).HasColumnType("date");
        modelBuilder.Entity<Price>().Property(p => p.Amount).HasColumnType("decimal(10,2)");

        modelBuilder.Entity<Booking>().Property(p => p.CheckIn).HasColumnType("date");
        modelBuilder.Entity<Booking>().Property(p => p.CheckOut).HasColumnType("date");
    }
}
