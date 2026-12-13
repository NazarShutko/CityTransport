using CityTransport.Models;
using CityTransport.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CityTransport.Pages.Buses;

[Authorize(Roles = "Admin")]
public class DeleteModel : PageModel
{
    private readonly ITransportService _service;

    public DeleteModel(ITransportService service)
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

    public async Task<IActionResult> OnPostAsync(int id)
    {
        await _service.DeleteBusAsync(id);
        TempData["Message"] = "Автобус видалено";
        return RedirectToPage("./Index");
    }
}
