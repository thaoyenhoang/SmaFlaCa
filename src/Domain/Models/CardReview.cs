using System;
using System.Collections.Generic;
using System.Text;

namespace SmaFlaCa_Domain.Models
{
    public class CardReview
    {
        public int reviewId { get; set; }
        public DateOnly currentReviewDate { get; set; }
        public DateOnly nextReviewDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
        public int userId { get; set; }
        public int deckId { get; set; }
        public CardReview() { }
        public CardReview(int reviewId, DateOnly currentReviewDate, DateOnly nextReviewDate, int userId, int deckId)
        {
            this.reviewId = reviewId;
            this.currentReviewDate = currentReviewDate;
            this.nextReviewDate = nextReviewDate;
            this.userId = userId;
            this.deckId = deckId;
        }
        public CardReview(int reviewId, DateOnly currentReviewDate, int userId, int deckId)
        {
            this.reviewId = reviewId;
            this.currentReviewDate = currentReviewDate;
            this.userId = userId;
            this.deckId = deckId;
        }
    }
}
