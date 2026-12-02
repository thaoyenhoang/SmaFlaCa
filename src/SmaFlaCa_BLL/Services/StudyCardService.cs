using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_IBLL.Interfaces;
using SmaFlaCa_IDAL.Interfaces;
using SmaFlaCa_Domain.Models;

namespace SmaFlaCa_BLL.Services
{
    public class StudyCardService : IStudyCardService
    {
        private IFeedbackRepository feedbackRepository;
        public StudyCardService(IFeedbackRepository feedbackRepository)
        {
            this.feedbackRepository = feedbackRepository;
        }
        public Feedback GetFeedbackByCardId(int cardID)
        {
            return feedbackRepository.GetFeedbackByCardId(cardID);
        }
        public void CreateFeedback(Feedback feedback)
        {
            Feedback existingFeedback = GetFeedbackByCardId(feedback.cardId);
            if (existingFeedback != null)
            {
                feedback.feedbackId = existingFeedback.feedbackId;
                UpdateFeedback(feedback);
            }
            else
            {
                feedbackRepository.CreateFeedback(feedback);
            }
        }
        public void UpdateFeedback(Feedback feedback)
        {
            feedbackRepository.UpdateFeedback(feedback);
        }
    }
}
