using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmaFlaCa_IBLL.Interfaces;
using SmaFlaCa_Domain.Models;

namespace SmaFlaCa_PL.Pages
{
    public class DeckDetailsModel : PageModel
    {
        private IDeckService deckService;
        private IFlashcardService flashcardService;
        private ILibraryService libraryService;

        public List<Deck> decks { get; private set; }
        public List<Flashcard> flashcards { get; private set; }

        [BindProperty]
        public Deck updatedDeck { get; set; } = new Deck();
        [BindProperty]
        public Flashcard card { get; set; }
        [BindProperty]
        public int userId { get; set; }
      

        public DeckDetailsModel(IDeckService deckService, IFlashcardService flashcardService, ILibraryService libraryService)
        {
            this.deckService = deckService;
            this.flashcardService = flashcardService;
            this.libraryService = libraryService;
        }
        public Deck? deck { get; private set; }
        public void OnGet(int userId,int id)
        {
            decks = libraryService.GetAllDecksInLibrary(userId);
            
            deck = decks.FirstOrDefault(deck => deck.deckId == id);

            flashcards = flashcardService.GetAllFlashcardsInDeck(id);

            updatedDeck.isShared = deck.isShared;


        }
        public IActionResult OnPostCreateFlashcard()
        {
            flashcardService.CreateFlashcard(card);
            return RedirectToPage("/DeckDetails", new { userId=userId,id = card.cardDeckId });
        }
        public IActionResult OnPostDeleteDeck(int selectedDeckId)
        {
            deckService.DeleteDeck(selectedDeckId);
            return RedirectToPage("/Library", new { id = userId});
        }
        public IActionResult OnPostUpdateDeck()
        {
            deckService.UpdateDeck(updatedDeck);
            return RedirectToPage("/DeckDetails", new { userId = userId, id = updatedDeck.deckId });
        }
        public IActionResult OnPostDeleteFlashcard(int selectedCardId, int selectedDeckId)
        {
            flashcardService.DeleteFlashcard(selectedCardId);
            return RedirectToPage("/DeckDetails", new { userId = userId, id = selectedDeckId });
        }
        public IActionResult OnPostUpdateFlashcard()
        {
            flashcardService.UpdateFlashcard(card);
            return RedirectToPage("/DeckDetails", new { userId = userId, id = card.cardDeckId });
        }
    }
}
