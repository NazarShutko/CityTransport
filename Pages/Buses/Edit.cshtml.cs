using CityTransport.Models;
using CityTransport.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CityTransport.Pages.Buses;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly ITransportService _service;

    public EditModel(ITransportService service)
    {
        _service = service;
    }

    [BindProperty]
    public Bus Bus { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var bus = await _service.GetBusAsync(id);
        if (bus == null)
            return NotFound();

        Bus = bus;
        ViewData["Routes"] = new SelectList(await _service.GetRoutesAsync(), "Id", "Number");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (await _service.BoardNumberExistsAsync(Bus.BoardNumber, Bus.Id))
            ModelState.AddModelError(string.Empty, "Автобус з таким бортовим номером уже існує");

        if (!ModelState.IsValid)
        {
            ViewData["Routes"] = new SelectList(await _service.GetRoutesAsync(), "Id", "Number");
            return Page();
        }

        await _service.UpdateBusAsync(Bus);
        TempData["Message"] = "Зміни збережено";
        return RedirectToPage("./Index");
    }
}
