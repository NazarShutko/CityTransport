using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CityTransport.Areas.Identity.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;

    public RegisterModel(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [BindProperty]
    [Display(Name = "Email")]
    [Required(ErrorMessage = "Вкажіть email")]
    [EmailAddress(ErrorMessage = "Некоректний email")]
    public string Email { get; set; } = "";

    [BindProperty]
    [Display(Name = "Пароль")]
    [Required(ErrorMessage = "Вкажіть пароль")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [BindProperty]
    [Display(Name = "Повторіть пароль")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Паролі не збігаються")]
    public string ConfirmPassword { get; set; } = "";

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var user = new IdentityUser { UserName = Email, Email = Email, EmailConfirmed = true };
        var result = await _userManager.CreateAsync(user, Password);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Не вдалося зареєструватися. Пароль: мінімум 6 символів, велика і мала літера, цифра та спецсимвол. Або цей email уже зареєстровано.");
            return Page();
        }

        await _userManager.AddToRoleAsync(user, "User");
        await _signInManager.SignInAsync(user, false);
        return LocalRedirect("/");
    }
}
