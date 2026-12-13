using System.Security.Claims;
using CityTransport.Models;
using CityTransport.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CityTransport.Pages;

[Authorize]
public class FavoritesModel : PageModel
{
    private readonly ITransportService _service;

    public FavoritesModel(ITransportService service)
    {
        _service = service;
    }

    public List<FavoriteRoute> Favorites { get; set; } = new();

    public async Task OnGetAsync()
    {
        Favorites = await _service.GetFavoritesAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    public async Task<IActionResult> OnPostRemoveAsync(int routeId)
    {
        await _service.RemoveFavoriteAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!, routeId);
        TempData["Message"] = "Маршрут видалено з улюблених";
        return RedirectToPage();
    }
}
