using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces;
using System.Security.Claims;

namespace SmaFlaCa_PL.Pages
{
    public class CommunityModel : PageModel
    {
        private IDeckService deckService;
        private ILibraryService libraryService;
        private IUserAuthenticationService userService;
        [TempData]
        public string confirmationMessage { get; set; }
        public CommunityModel(IDeckService deckService, IUserAuthenticationService userService, ILibraryService libraryService )
        {
            this.deckService = deckService;
            this.userService = userService;
            this.libraryService = libraryService;
        }
        public List<Deck> decks { get; set; }
        public List<User> deckCreators { get; private set; } = new List<User>();
        [BindProperty]
        public Library libraryRecord { get; set; }
        [BindProperty]
        public Deck sharedDeck { get; set; }
        public void OnGet(int id)
        {
            decks = deckService.GetDecksSharedByOthers(id);
            foreach (var deck in decks)
            {
                User creator = userService.GetUserByUserId(deck.deckUserId);
                deckCreators.Add(creator);
            }
        }
        public IActionResult OnPostSaveSharedDeck(Library libraryRecord)
        {
            int recordSaved = libraryService.SaveLibraryRecord(libraryRecord);
            if (recordSaved > 0)
            {
                confirmationMessage = "Deck successfully saved to your library!";
            }
            return RedirectToPage("/Community", new { id = libraryRecord.userId });
        }
    }
}
