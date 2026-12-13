using System;
using System.Collections.Generic;
using System.Text;

namespace SmaFlaCa_Domain.Models
{
    public class CardReview
    {
        public int reviewId { get; set; }
        public DateOnly currentReviewDate { get; set; }
        public DateOnly nextReviewDate { get; set; }
        public int userId { get; set; }
        public int deckId { get; set; }
        public CardReview() { }
    }
}
