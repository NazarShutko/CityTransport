using CityTransport.Data;
using CityTransport.Models;
using Microsoft.EntityFrameworkCore;

namespace CityTransport.Services;

public class TransportService : ITransportService
{
    private readonly AppDbContext _context;

    public TransportService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<BusRoute>> GetRoutesAsync()
    {
        return await _context.Routes.Include(r => r.Buses).OrderBy(r => r.Number).ToListAsync();
    }

    public async Task<PaginatedList<Bus>> GetBusesAsync(string? search, int? routeId, int? minSeats, string? sort, int pageIndex)
    {
        IQueryable<Bus> query = _context.Buses.Include(b => b.Route).AsNoTracking();

        if (!string.IsNullOrEmpty(search))
            query = query.Where(b => b.BoardNumber.Contains(search) || b.ModelName.Contains(search));

        if (routeId != null)
            query = query.Where(b => b.RouteId == routeId);

        if (minSeats != null)
            query = query.Where(b => b.Seats >= minSeats);

        query = sort switch
        {
            "year" => query.OrderBy(b => b.Year),
            "year_desc" => query.OrderByDescending(b => b.Year),
            "seats" => query.OrderBy(b => b.Seats),
            "seats_desc" => query.OrderByDescending(b => b.Seats),
            _ => query.OrderBy(b => b.BoardNumber)
        };

        return await PaginatedList<Bus>.CreateAsync(query, pageIndex, 5);
    }

    public async Task<Bus?> GetBusAsync(int id)
    {
        return await _context.Buses.Include(b => b.Route).FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<bool> BoardNumberExistsAsync(string boardNumber, int exceptId = 0)
    {
        return await _context.Buses.AnyAsync(b => b.BoardNumber == boardNumber && b.Id != exceptId);
    }

    public async Task AddBusAsync(Bus bus)
    {
        _context.Buses.Add(bus);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateBusAsync(Bus bus)
    {
        _context.Buses.Update(bus);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteBusAsync(int id)
    {
        var bus = await _context.Buses.FindAsync(id);
        if (bus != null)
        {
            _context.Buses.Remove(bus);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<FavoriteRoute>> GetFavoritesAsync(string userId)
    {
        return await _context.FavoriteRoutes.Include(f => f.Route).Where(f => f.UserId == userId).ToListAsync();
    }

    public async Task<bool> AddFavoriteAsync(string userId, int routeId)
    {
        if (await _context.FavoriteRoutes.AnyAsync(f => f.UserId == userId && f.RouteId == routeId))
            return false;

        _context.FavoriteRoutes.Add(new FavoriteRoute { UserId = userId, RouteId = routeId });
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task RemoveFavoriteAsync(string userId, int routeId)
    {
        var favorite = await _context.FavoriteRoutes.FirstOrDefaultAsync(f => f.UserId == userId && f.RouteId == routeId);
        if (favorite != null)
        {
            _context.FavoriteRoutes.Remove(favorite);
            await _context.SaveChangesAsync();
        }
    }
}
