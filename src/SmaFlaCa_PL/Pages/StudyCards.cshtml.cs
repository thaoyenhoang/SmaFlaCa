using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces;

namespace SmaFlaCa_PL.Pages
{
    public class StudyCardModel : PageModel
    {
        private IDeckService deckService;
        private IFeedbackService studyCardService;
        private IFlashcardService flashcardService;
        private ICardReviewService cardReviewService;

        public List<Deck> decks { get; private set; }
        public List<Flashcard> flashcards { get; private set; }
        public Deck? deck { get; private set; }
        [BindProperty]
        public Feedback feedback { get; set; }
        [BindProperty]
        public CardReview cardReview { get; set; }

        public StudyCardModel(IDeckService deckService, IFeedbackService studyCardService, IFlashcardService flashcardService, ICardReviewService cardReviewService)
        {
            this.deckService = deckService;
            this.studyCardService = studyCardService;
            this.flashcardService = flashcardService;
            this.cardReviewService = cardReviewService;
        }
     

        public IActionResult OnGet(int id)
        {
            decks = deckService.GetAllDecks();
            deck = decks.FirstOrDefault(deck => deck.deckId == id);
            flashcards = flashcardService.GetAllFlashcardsInDeck(id);

            if (deck is null)
            {
                return NotFound();
            }
            else
            {
                return Page();
            }
        }
     
        public IActionResult OnPostCreateCardReview()
        {
            cardReview.reviewId = cardReviewService.CreateCardReview(cardReview);
            return new JsonResult(new { success = true, reviewId=cardReview.reviewId, message = "Card review submitted successfully."});
        }
        public IActionResult OnPostCreateFeedback()
        {
            studyCardService.CreateFeedback(feedback, cardReview.reviewId);
            return new JsonResult(new { success = true, message = "Feedback submitted successfully." });
        }
    }
}
