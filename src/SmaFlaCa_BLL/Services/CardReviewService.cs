using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_IDAL.Interfaces;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces;
using SmaFlaCa_BLL.CalculateIntervalStrategy;

namespace SmaFlaCa_BLL.Services
{
    public class CardReviewService : ICardReviewService
    {
        private ICardReviewRepository cardReviewRepository;
        private IFeedbackRepository feedbackRepository;
        private SetCalculateIntervalStrategy calculateIntervalStrategy;
        public CardReviewService(ICardReviewRepository cardReviewRepository, IFeedbackRepository feedbackRepository)
        {
            this.cardReviewRepository = cardReviewRepository;
            this.feedbackRepository = feedbackRepository;
            calculateIntervalStrategy = new SetCalculateIntervalStrategy(new RandomLevelStrategy());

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
            PickStrategy(feedback.cardRating);
            DateOnly currentReviewDate = review.currentReviewDate;
            return currentReviewDate.AddDays(calculateIntervalStrategy.ApplyStrategy());

        }
        public void PickStrategy(string cardRating)
        {
            switch (cardRating)
            {
                case "Bad":
                    calculateIntervalStrategy.SetStrategy(new HardCardStrategy());
                    break;
                case "Good":
                    calculateIntervalStrategy.SetStrategy(new GoodCardStrategy());
                    break;
                case "Easy":
                    calculateIntervalStrategy.SetStrategy(new EasyCardStrategy());
                    break;
                default:
                    break;
            }
        }
        public CardReview GetCardReviewById(int reviewId)
        {
            return cardReviewRepository.GetCardReviewById(reviewId);
        }
    }
}
