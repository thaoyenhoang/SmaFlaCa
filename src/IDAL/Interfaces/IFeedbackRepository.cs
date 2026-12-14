using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.Models;
namespace SmaFlaCa_IDAL.Interfaces
{
    public interface IFeedbackRepository
    {
        Feedback GetFeedbackByCardId(int cardId);
        void CreateFeedback(Feedback feedback, int cardReviewId);
        void UpdateFeedback(Feedback feedback, int cardReviewId);
        Feedback GetFeedbackByReviewId(int reviewId);
    }
}
