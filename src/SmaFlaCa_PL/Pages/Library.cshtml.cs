using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces;
using System.Security.Claims;

namespace SmaFlaCa_PL.Pages
{
    public class LibraryModel : PageModel
    {
        private IDeckService deckService;
        private ILibraryService libraryService;
        private IUserAuthenticationService userService;

        public List<Deck> decks { get; private set; }
        public List<User> deckCreators { get; private set; } = new List<User>();
        [BindProperty]
        public Deck? deck { get; set; }
        [BindProperty]
        public Library libraryRecord { get; set; }
        [TempData]
        public string confirmationMessage { get; set; }
        public LibraryModel(IDeckService deckService, ILibraryService libraryService, IUserAuthenticationService userService)
        {
            this.deckService = deckService;
            this.libraryService = libraryService;
            this.userService = userService;
        }

        public void OnGet(int id)
        {
            decks = libraryService.GetAllDecksInLibrary(id);
            foreach (var deck in decks)
            {
                User creator = userService.GetUserByUserId(deck.deckUserId);
                deckCreators.Add(creator);
            }
        }
        public IActionResult OnPostCreate()
        {
            libraryRecord.deckId = deckService.CreateDeck(deck);
            int numRecordSaved=libraryService.SaveLibraryRecord(libraryRecord);
            if (libraryRecord.deckId != 0 && numRecordSaved > 0)
            {
                confirmationMessage = "Deck successfully added to library!";
            }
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
