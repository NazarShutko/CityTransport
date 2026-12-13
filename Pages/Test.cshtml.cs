using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CityTransport.Pages;

public class TestModel : PageModel
{
    public void OnGet()
    {
        throw new Exception("Тест");
    }
}
