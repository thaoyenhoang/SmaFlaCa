using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces;
using SmaFlaCa_Domain.CardLevels;
namespace SmaFlaCa_BLL.IntervalLogic
{
    public class ReviewInterval : ICalculateIntervalStrategy
    {
        private IFlashcardService flashcardService;
        public ReviewInterval(IFlashcardService flashcardService)
        {
            this.flashcardService = flashcardService;
        }
        public int CalculateInterval(Feedback feedback)
        {
            Flashcard card = GetCardLevel(feedback.cardRating);
            int reviewInterval = card.GetReviewInterval();
            return reviewInterval;
        }

        public Flashcard GetCardLevel(string cardRating)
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
        
    }
}
