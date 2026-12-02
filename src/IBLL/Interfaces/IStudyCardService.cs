using SmaFlaCa_Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmaFlaCa_IBLL.Interfaces
{
    public interface IStudyCardService
    {
        Feedback GetFeedbackByCardId(int cardID);
        void CreateFeedback(Feedback feedback);
        void UpdateFeedback(Feedback feedback);

    }
}
