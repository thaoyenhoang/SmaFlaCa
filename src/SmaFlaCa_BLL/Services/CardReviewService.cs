using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_IDAL.Interfaces;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces;
using SmaFlaCa_Domain.CardLevels;

namespace SmaFlaCa_BLL.Services
{
    public class CardReviewService : ICardReviewService
    {
        private ICardReviewRepository cardReviewRepository;
        private IFlashcardRepository flashcardRepository;
        private IFeedbackRepository feedbackRepository;
        public CardReviewService(ICardReviewRepository cardReviewRepository, IFlashcardRepository flashcardRepository, IFeedbackRepository feedbackRepository)
        {
            this.cardReviewRepository = cardReviewRepository;
            this.flashcardRepository = flashcardRepository;
            this.feedbackRepository = feedbackRepository;
        }   
        public int CreateCardReview(CardReview cardReview)
        {
            return cardReviewRepository.CreateCardReview(cardReview);
        }
        public void UpdateNextReviewDate(CardReview review)
        {
            review.nextReviewDate = GetNextReviewDate(review);
            cardReviewRepository.UpdateNextReviewDate(review);
        }
        public DateOnly GetNextReviewDate(CardReview review)
        {
            Feedback feedback = feedbackRepository.GetFeedbackByReviewId(review.reviewId);
            Flashcard card = GetCardLevelClass(feedback.cardRating);
            DateOnly currentReviewDate = review.currentReviewDate;
            return currentReviewDate.AddDays(card.GetReviewInterval());

        }
        public Flashcard GetCardLevelClass(string cardRating)
        { 
            switch (cardRating)
            {
                case "Bad":
                    return new HardCard();
                case "Good":
                    return new GoodCard();
                case "Easy":
                    return new EasyCard();
                default:
                    return null;
            }
        }
        public CardReview GetCardReviewById(int reviewId)
        {
            return cardReviewRepository.GetCardReviewById(reviewId);
        }
    }
}
