using CityTransport.Models;
using CityTransport.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CityTransport.Pages.Buses;

public class DetailsModel : PageModel
{
    private readonly ITransportService _service;

    public DetailsModel(ITransportService service)
    {
        _service = service;
    }

    public Bus Bus { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var bus = await _service.GetBusAsync(id);
        if (bus == null)
            return NotFound();

        Bus = bus;
        return Page();
    }
}
