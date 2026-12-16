using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_IBLL.Interfaces;
using SmaFlaCa_IDAL.Interfaces;
using SmaFlaCa_Domain.Models;

namespace SmaFlaCa_BLL.Services
{
    public class FeedbackService : IFeedbackService
    {
        private IFeedbackRepository feedbackRepository;
        public FeedbackService(IFeedbackRepository feedbackRepository)
        {
            this.feedbackRepository = feedbackRepository;
        }
        public Feedback GetFeedbackByCardId(int cardID)
        {
            return feedbackRepository.GetFeedbackByCardId(cardID);
        }
        public void CreateFeedback(Feedback feedback, int cardReviewId)
        {
            Feedback existingFeedback = GetFeedbackByCardId(feedback.cardId);
            if (existingFeedback != null)
            {
                feedback.feedbackId = existingFeedback.feedbackId;
                feedbackRepository.UpdateFeedback(feedback, cardReviewId);
            }
            else
            {
                feedbackRepository.CreateFeedback(feedback, cardReviewId);
            }
        }
    }
}
