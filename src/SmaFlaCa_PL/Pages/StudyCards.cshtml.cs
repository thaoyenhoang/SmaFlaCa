using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces;

namespace SmaFlaCa_PL.Pages
{
    public class StudyCardModel : PageModel
    {
        private IDeckService deckService;
        private IStudyCardService studyCardService;
        private IFlashcardService flashcardService;

        public List<Deck> decks { get; private set; }
        public List<Flashcard> flashcards { get; private set; }
        public Deck? deck { get; private set; }
        [BindProperty]
        public Feedback feedback { get; set; }
        [BindProperty]
        public int deckId { get;  set; }

        public StudyCardModel(IDeckService deckService, IStudyCardService studyCardService, IFlashcardService flashcardService)
        {
            this.deckService = deckService;
            this.studyCardService = studyCardService;
            this.flashcardService = flashcardService;
        }
        public IActionResult OnGet(int id)
        {
            decks = deckService.GetAllDecks();

            deck = decks.FirstOrDefault(deck => deck.deckId == id);

            flashcards = flashcardService.GetAllFlashcards(id);
            
            if (deck is null)
            {
                return NotFound();
            }
            else
            {
                return Page();
            }
        }
        public IActionResult OnPostCreateFeedback(Feedback feedback)
        {
            studyCardService.CreateFeedback(feedback);
            return RedirectToPage("/StudyCards", new { id = deckId});
        }
    }
}
