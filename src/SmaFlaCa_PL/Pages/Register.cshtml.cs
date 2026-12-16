using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces;
using SmaFlaCa_Domain.DTOs;

namespace SmaFlaCa_PL.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IUserAuthenticationService authenticationService;

        public RegisterModel(
            IPasswordHasher<User> passwordHasher,
            IUserAuthenticationService authenticationService)
        {
            _passwordHasher = passwordHasher;
            this.authenticationService = authenticationService;
        }
        [BindProperty]
        public RegisterRequest Input { get; set; } = new();
        public void OnGet()
        {
        }

        public ActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            var user = new User
            {
                userName = Input.UserName.Trim(),
                email = Input.Email.Trim()
            };

            if (authenticationService.IsUserEmailAlreadyExists(user.email))
            {
                ModelState.AddModelError("Input.Email", "User with this email already exists.");
                return Page();
            }

            if (authenticationService.IsUserNameAlreadyExists(user.userName))
            {
                ModelState.AddModelError("Input.UserName", "User with this username already exists.");
                return Page();
            }
            else
            {
                user.passwordHash = _passwordHasher.HashPassword(user, Input.Password);

                authenticationService.CreateUser(user);

                return RedirectToPage("/Login");
            }
        }
    }
}
