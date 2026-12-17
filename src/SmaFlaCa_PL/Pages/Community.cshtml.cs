using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces;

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
        public void OnGet(int id)
        {
            decks = deckService.GetDecksSharedByOthers(id);
            foreach (var deck in decks)
            {
                User creator = userService.GetUserByUserId(deck.deckUserId);
                deckCreators.Add(creator);
            }
        }
    }
}
