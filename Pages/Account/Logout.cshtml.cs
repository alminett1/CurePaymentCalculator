using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CurePaymentCalculator.Pages.Account
{
    public class LogoutModel : PageModel
    {
        public void OnGet()
        {
        }

        //Sign out, then reload the page so the menu updates
        public async Task<IActionResult> OnPostAsync()
        {
            await HttpContext.SignOutAsync("Cookies");
            return RedirectToPage();
        }
    }
}
