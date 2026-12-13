using CityTransport.Models;

namespace CityTransport.Services;

public interface ITransportService
{
    Task<List<BusRoute>> GetRoutesAsync();
    Task<PaginatedList<Bus>> GetBusesAsync(string? search, int? routeId, int? minSeats, string? sort, int pageIndex);
    Task<Bus?> GetBusAsync(int id);
    Task<bool> BoardNumberExistsAsync(string boardNumber, int exceptId = 0);
    Task AddBusAsync(Bus bus);
    Task UpdateBusAsync(Bus bus);
    Task DeleteBusAsync(int id);
    Task<List<FavoriteRoute>> GetFavoritesAsync(string userId);
    Task<bool> AddFavoriteAsync(string userId, int routeId);
    Task RemoveFavoriteAsync(string userId, int routeId);
}
