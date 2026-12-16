using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmaFlaCa_Domain.DTOs;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces; 
using System.Security.Claims;

namespace SmaFlaCa_PL.Pages
{
    public class LoginModel : PageModel
    {
        private readonly IUserAuthenticationService authenticationService;

        public LoginModel(IUserAuthenticationService authenticationService)
        {
            this.authenticationService = authenticationService;
        }

        [BindProperty]
        public LoginRequest Input { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostLogin()
        {
            if (!ModelState.IsValid)
                return Page();

            User? user = authenticationService.ValidateUserCredentials(Input.emailOrUsername, Input.password);

            if (user == null)
            {
                ModelState.AddModelError("Input.EmailOrUserName", "Wrong email/username or password.");
                return Page();
            }
            else
            {
                var claims = new[]
                {
            new Claim(ClaimTypes.NameIdentifier, user.userId.ToString()),
            new Claim(ClaimTypes.Email, user.email),
            new Claim(ClaimTypes.Name, user.userName)
            };

                var identity = new ClaimsIdentity(
                    claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(
                 CookieAuthenticationDefaults.AuthenticationScheme,
                 new ClaimsPrincipal(identity),
                 new AuthenticationProperties
                 {
                     IsPersistent = true,
                     ExpiresUtc = DateTimeOffset.UtcNow.AddDays(14)
                 });


                return RedirectToPage("/Progress", new { id = user.userId });
            }
        }
    }
}
