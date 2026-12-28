using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces;

namespace SmaFlaCa_PL.Pages
{
    public class StudyCardModel : PageModel
    {
        private IDeckService deckService;
        private IFeedbackService feedbackService;
        private IFlashcardService flashcardService;
        private ICardReviewService cardReviewService;
        private ILibraryService libraryService;

        public List<Deck> decks { get; private set; }
        public List<Flashcard> flashcards { get; private set; }
        public List<DateOnly> nextReviewDates { get; private set; } = new List<DateOnly>();
        public Deck? deck { get; private set; }
        [BindProperty]
        public Feedback feedback { get; set; }
        [BindProperty]
        public CardReview cardReview { get; set; }

        public StudyCardModel(IDeckService deckService, IFeedbackService feedbackService, IFlashcardService flashcardService, ICardReviewService cardReviewService, ILibraryService libraryService)
        {
            this.deckService = deckService;
            this.feedbackService = feedbackService;
            this.flashcardService = flashcardService;
            this.cardReviewService = cardReviewService;
            this.libraryService = libraryService;
        }
     

        public IActionResult OnGet(int userId,int id)
        {
            decks = libraryService.GetAllDecksInLibrary(userId);
            deck = decks.FirstOrDefault(deck => deck.deckId == id);
            flashcards = flashcardService.GetAllFlashcardsInDeck(id);

            foreach (var card in flashcards)
            {
                Feedback feedback = feedbackService.GetFeedbackByCardId(card.cardId);
                if (feedback == null)
                {
                    DateOnly tempNextReviewDate = DateOnly.FromDateTime(DateTime.Today);
                    nextReviewDates.Add(tempNextReviewDate);

                }
                else
                {
                    CardReview review = cardReviewService.GetCardReviewById(feedback.feedbackReviewId);
                    nextReviewDates.Add(review.nextReviewDate);
                }
            }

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
            Console.WriteLine(cardReview.reviewId);
            feedbackService.CreateFeedback(feedback, cardReview.reviewId);
            return new JsonResult(new { success = true, message = "Feedback submitted successfully." });
        }
        public IActionResult OnPostUpdateNextReviewDate()
        {
            Console.WriteLine(cardReview.reviewId);
            CardReview updatedReview = cardReviewService.GetCardReviewById(cardReview.reviewId);
            cardReviewService.UpdateNextReviewDate(updatedReview);
            return new JsonResult(new { success = true, message = "Feedback submitted successfully." });
        }
    }
}
