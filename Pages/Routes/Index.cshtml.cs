using System.Security.Claims;
using CityTransport.Models;
using CityTransport.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CityTransport.Pages.Routes;

public class IndexModel : PageModel
{
    private readonly ITransportService _service;

    public IndexModel(ITransportService service)
    {
        _service = service;
    }

    public List<BusRoute> Routes { get; set; } = new();

    public async Task OnGetAsync()
    {
        Routes = await _service.GetRoutesAsync();
    }

    public async Task<IActionResult> OnPostFavoriteAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
            return Challenge();

        var added = await _service.AddFavoriteAsync(userId, id);
        TempData["Message"] = added ? "Маршрут додано до улюблених" : "Маршрут уже є в улюблених";
        return RedirectToPage();
    }
}
