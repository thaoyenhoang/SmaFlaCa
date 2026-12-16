using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces;
using System.Security.Claims;

namespace SmaFlaCa_PL.Pages
{
    public class IndexModel : PageModel
    {
        private IDeckService deckService;

        public List<Deck> decks { get; private set; }
        [BindProperty]
        public Deck? deck { get; set; }
        [BindProperty]
        public int userId { get; set; }

        public IndexModel(IDeckService deckService)
        {
            this.deckService = deckService;
        }

        public IActionResult OnGet(int id)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToPage("/Login");
            }
            else
            {
                decks = deckService.GetAllDecks(id);
                return Page();

                //return RedirectToPage("/Index", new { id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value });
            }
        }
        public IActionResult OnPostCreate()
        {
            deckService.CreateDeck(deck, userId);
            return RedirectToPage("/Index", new {id=userId});
        }
        public async Task<IActionResult> OnPostSignOutAsync()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToPage("/Login");

        }

    }
}
