using CityTransport.Models;
using CityTransport.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CityTransport.Pages.Buses;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly ITransportService _service;

    public CreateModel(ITransportService service)
    {
        _service = service;
    }

    [BindProperty]
    public Bus Bus { get; set; } = new();

    public async Task OnGetAsync()
    {
        ViewData["Routes"] = new SelectList(await _service.GetRoutesAsync(), "Id", "Number");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (await _service.BoardNumberExistsAsync(Bus.BoardNumber))
            ModelState.AddModelError(string.Empty, "Автобус з таким бортовим номером уже існує");

        if (!ModelState.IsValid)
        {
            ViewData["Routes"] = new SelectList(await _service.GetRoutesAsync(), "Id", "Number");
            return Page();
        }

        await _service.AddBusAsync(Bus);
        TempData["Message"] = "Автобус додано";
        return RedirectToPage("./Index");
    }
}
