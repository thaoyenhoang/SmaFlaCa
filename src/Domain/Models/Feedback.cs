using System;
using System.Collections.Generic;
using System.Text;

namespace SmaFlaCa_Domain.Models
{
    public class Feedback
    {
        public int feedbackId { get; set; }
        public string cardRating { get; set; }
        public int cardId { get; set; }
        public Feedback() { }
        public Feedback(int feedbackId, string cardRating, int cardId)
        {
            this.feedbackId = feedbackId;
            this.cardRating = cardRating;
            this.cardId = cardId;
        }
    }
}
