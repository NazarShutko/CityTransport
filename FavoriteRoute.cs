namespace CityTransport.Models;

public class FavoriteRoute
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public int RouteId { get; set; }
    public BusRoute? Route { get; set; }
}
