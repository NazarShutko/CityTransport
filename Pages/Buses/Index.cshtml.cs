using CityTransport.Models;
using CityTransport.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CityTransport.Pages.Buses;

public class IndexModel : PageModel
{
    private readonly ITransportService _service;

    public IndexModel(ITransportService service)
    {
        _service = service;
    }

    public PaginatedList<Bus> Buses { get; set; } = default!;
    public SelectList RouteOptions { get; set; } = default!;

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? RouteId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? MinSeats { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Sort { get; set; }

    [BindProperty(SupportsGet = true)]
    public int PageIndex { get; set; } = 1;

    [BindProperty(SupportsGet = true)]
    public string? ViewMode { get; set; }

    public async Task OnGetAsync()
    {
        RouteOptions = new SelectList(await _service.GetRoutesAsync(), "Id", "Number");
        Buses = await _service.GetBusesAsync(Search, RouteId, MinSeats, Sort, PageIndex);
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        if (!User.IsInRole("Admin"))
            return Forbid();

        await _service.DeleteBusAsync(id);
        TempData["Message"] = "Автобус видалено";
        return RedirectToPage();
    }

    public string SortLink(string column) => Sort == column ? column + "_desc" : column;

    public string Arrow(string column) => Sort == column ? "▲" : Sort == column + "_desc" ? "▼" : "";

    public Dictionary<string, string> Link(string? sort = null, int page = 1, string? viewMode = null) => new()
    {
        ["search"] = Search ?? "",
        ["routeId"] = RouteId?.ToString() ?? "",
        ["minSeats"] = MinSeats?.ToString() ?? "",
        ["sort"] = sort ?? Sort ?? "",
        ["pageIndex"] = page.ToString(),
        ["viewMode"] = viewMode ?? ViewMode ?? ""
    };
}
