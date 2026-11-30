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

        public List<Deck> decks { get; private set; }
        public List<Flashcard> flashcards { get; private set; }

        [BindProperty]
        public Deck updatedDeck { get; set; }
        [BindProperty]
        public Flashcard card { get; set; }
        //[BindProperty]
        //public Flashcard updatedCard { get; private set; }

        public DeckDetailsModel(IDeckService deckService, IFlashcardService flashcardService)
        {
            this.deckService = deckService;
            this.flashcardService = flashcardService;
        }
        public Deck? deck { get; private set; }
        public void OnGet(int id)
        {
            decks = deckService.GetAllDecks();
            
            deck = decks.FirstOrDefault(deck => deck.deckId == id);

            flashcards = flashcardService.GetAllFlashcards(id);
        }
        public IActionResult OnPostCreateFlashcard()
        {
            flashcardService.CreateFlashcard(card);
            return RedirectToPage("/DeckDetails", new { id = card.cardDeckId });
        }
        public IActionResult OnPostDeleteDeck(int selectedDeckId)
        {
            deckService.DeleteDeck(selectedDeckId);
            return RedirectToPage("/Index");
        }
        public IActionResult OnPostUpdateDeck()
        {
            deckService.UpdateDeck(updatedDeck);
            return RedirectToPage("/DeckDetails", new { id = updatedDeck.deckId });
        }
        public IActionResult OnPostDeleteFlashcard(int selectedCardId, int selectedDeckId)
        {
            flashcardService.DeleteFlashcard(selectedCardId);
            return RedirectToPage("/DeckDetails", new { id = selectedDeckId });
        }
        public IActionResult OnPostUpdateFlashcard()
        {
            flashcardService.UpdateFlashcard(card);
            return RedirectToPage("/DeckDetails", new { id = card.cardDeckId });
        }
    }
}
