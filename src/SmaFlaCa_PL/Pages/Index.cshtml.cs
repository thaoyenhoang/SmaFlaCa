using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces;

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
