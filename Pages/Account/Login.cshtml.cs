using CurePaymentCalculator.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace CurePaymentCalculator.Pages.Account
{
    public class LoginModel : PageModel
    {
        //Class Variables
        private readonly IWebHostEnvironment _env;

        [BindProperty, Required]
        public string Username { get; set; } = string.Empty;

        [BindProperty, Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public string? Error { get; set; }

        //Constructor
        public LoginModel(IWebHostEnvironment env) => _env = env;

        public void OnGet()
        {
        }

        //Async Task to handle login
        public async Task<IActionResult> OnPostAsync(string? returnUrl)
        {
            if (!ModelState.IsValid) return Page();

            //Read the users file
            var usersFile = Path.Combine(_env.ContentRootPath, "Data", "users.json");
            var users = JsonSerializer.Deserialize<List<User>>(System.IO.File.ReadAllText(usersFile)) ?? new();

            //Hash the password and look for a match
            var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Password)));
            var user = users.FirstOrDefault(u =>
                u.Username.Equals(Username, StringComparison.OrdinalIgnoreCase)
                && u.PasswordHash == hash);

            //Handle invalid users or passwords
            if (user == null)
            {
                Error = "Invalid username or password.";
                return Page();
            }

            //Issue a new claim as a cookie
            var claims = new List<Claim> { new Claim(ClaimTypes.Name, user.Username) };
            var identity = new ClaimsIdentity(claims, "Cookies");
            await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(identity));

            //Go back to the page they wanted, or to Admin
            if (Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
            return RedirectToPage("/Admin");
        }
    }
}
