using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmaFlaCa_PL.DTOs;

namespace SmaFlaCa_PL.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public LoginRequest Input { get; set; } = new();

        public void OnGet()
        {
        }
        public void OnPostLogin()
        {
            if (!ModelState.IsValid)
            {
                return;
            }


        }
    }
}
