using CityTransport.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CityTransport.Data;

public class AppDbContext : IdentityDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Bus> Buses => Set<Bus>();
    public DbSet<BusRoute> Routes => Set<BusRoute>();
    public DbSet<FavoriteRoute> FavoriteRoutes => Set<FavoriteRoute>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Bus>().HasIndex(b => b.BoardNumber).IsUnique();
        modelBuilder.Entity<BusRoute>().HasIndex(r => r.Number).IsUnique();
        modelBuilder.Entity<FavoriteRoute>().HasIndex(f => new { f.UserId, f.RouteId }).IsUnique();

        modelBuilder.Entity<Bus>()
            .HasOne(b => b.Route)
            .WithMany(r => r.Buses)
            .HasForeignKey(b => b.RouteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BusRoute>().HasData(
            new BusRoute { Id = 1, Number = "1", StartStop = "Вокзал", EndStop = "Центр" },
            new BusRoute { Id = 2, Number = "5", StartStop = "Центр", EndStop = "Ринок" },
            new BusRoute { Id = 3, Number = "12", StartStop = "Ринок", EndStop = "Вокзал" });

        modelBuilder.Entity<Bus>().HasData(
            new Bus { Id = 1, BoardNumber = "КР-101", ModelName = "Богдан А092", Year = 2008, Seats = 40, Price = 900000, LastInspection = new DateTime(2025, 3, 10), RouteId = 1 },
            new Bus { Id = 2, BoardNumber = "КР-102", ModelName = "Богдан А092", Year = 2012, Seats = 40, Price = 1200000, LastInspection = new DateTime(2025, 5, 14), RouteId = 1 },
            new Bus { Id = 3, BoardNumber = "КР-103", ModelName = "Еталон А08116", Year = 2015, Seats = 35, Price = 1500000, LastInspection = new DateTime(2025, 6, 2), RouteId = 1 },
            new Bus { Id = 4, BoardNumber = "КР-104", ModelName = "МАЗ 203", Year = 2018, Seats = 100, Price = 4500000, LastInspection = new DateTime(2025, 1, 20), RouteId = 1 },
            new Bus { Id = 5, BoardNumber = "КР-205", ModelName = "ЛАЗ А183", Year = 2006, Seats = 90, Price = 800000, LastInspection = new DateTime(2024, 11, 5), RouteId = 2 },
            new Bus { Id = 6, BoardNumber = "КР-206", ModelName = "Ataman A092", Year = 2020, Seats = 40, Price = 2500000, LastInspection = new DateTime(2025, 8, 18), RouteId = 2 },
            new Bus { Id = 7, BoardNumber = "КР-207", ModelName = "Electron A185", Year = 2021, Seats = 110, Price = 7000000, LastInspection = new DateTime(2025, 9, 1), RouteId = 2 },
            new Bus { Id = 8, BoardNumber = "КР-312", ModelName = "Богдан А701", Year = 2009, Seats = 105, Price = 1000000, LastInspection = new DateTime(2025, 2, 11), RouteId = 3 },
            new Bus { Id = 9, BoardNumber = "КР-313", ModelName = "МАЗ 103", Year = 2016, Seats = 100, Price = 3800000, LastInspection = new DateTime(2025, 4, 25), RouteId = 3 },
            new Bus { Id = 10, BoardNumber = "КР-314", ModelName = "Ataman D093", Year = 2023, Seats = 30, Price = 3000000, LastInspection = new DateTime(2025, 10, 7), RouteId = 3 });
    }
}
