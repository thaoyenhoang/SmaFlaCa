using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces;

namespace SmaFlaCa_PL.Pages
{
    public class SharedDeckDetailsModel : PageModel
    {
        private IDeckService deckService;
        private IFlashcardService flashcardService;
        private ILibraryService libraryService;

        public List<Deck> decks { get; private set; }
        public List<Flashcard> flashcards { get; private set; }


        public SharedDeckDetailsModel(IDeckService deckService, IFlashcardService flashcardService, ILibraryService libraryService)
        {
            this.deckService = deckService;
            this.flashcardService = flashcardService;
            this.libraryService = libraryService;
        }
        public Deck? deck { get; private set; }
        public void OnGet(int userId, int id)
        {
            decks = libraryService.GetAllDecksInLibrary(userId);

            deck = decks.FirstOrDefault(deck => deck.deckId == id);

            flashcards = flashcardService.GetAllFlashcardsInDeck(id);

        }
    }
}
