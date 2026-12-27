using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces;

namespace SmaFlaCa_PL.Pages
{
    public class LibraryModel : PageModel
    {
        private IDeckService deckService;
        private ILibraryService libraryService;

        public List<Deck> decks { get; private set; }
        [BindProperty]
        public Deck? deck { get; set; }
        [BindProperty]
        public int userId { get; set; }

        public LibraryModel(IDeckService deckService, ILibraryService libraryService)
        {
            this.deckService = deckService;
            this.libraryService = libraryService;
        }

        public void OnGet(int id)
        {

            decks = libraryService.GetAllDecksInLibrary(id);
        }
        public IActionResult OnPostCreate()
        {
            deckService.CreateDeck(deck);
            return RedirectToPage("/Library", new { id = deck.deckUserId });
        }
        public async Task<IActionResult> OnPostSignOutAsync()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToPage("/Login");

        }
    }
}
