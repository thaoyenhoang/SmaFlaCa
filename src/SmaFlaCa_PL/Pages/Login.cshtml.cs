using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmaFlaCa_Domain.DTOs;
using SmaFlaCa_IBLL.Interfaces;

namespace SmaFlaCa_PL.Pages
{
    public class LoginModel : PageModel
    {
        private IAuthenticationService authenticationService;
        public LoginModel(IAuthenticationService authenticationService)
        {
            this.authenticationService = authenticationService;
        }
        [BindProperty]
        public LoginRequest Input { get; set; }
        public  string ErrorMessage { get; set; } = string.Empty;

        public void OnGet()
        {
        }
        public IActionResult OnPostLogin()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            if (!authenticationService.ValidateUser(Input))
            {
                ErrorMessage = "Invalid email or password.";
                return Page();
            }
            return RedirectToPage("/Index");
        }
    }
}
