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
        private IUserAuthenticationService userService;
        public CommunityModel(IDeckService deckService, IUserAuthenticationService userService )
        {
            this.deckService = deckService;
            this.userService = userService;
        }
        public List<Deck> decks { get; set; }
        public List<User> deckCreators { get; private set; } = new List<User>();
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
        public IActionResult OnPostSaveSharedDeck(Deck sharedDeck)
        {
            deckService.CreateDeck(sharedDeck);
            return RedirectToPage("/Community", new { id = sharedDeck.deckUserId });
        }
    }
}
