using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.Models;
namespace SmaFlaCa_IDAL.Interfaces
{
    public interface IFeedbackRepository
    {
        Feedback GetFeedbackByCardId(int cardID);
        void CreateFeedback(Feedback feedback);
        void UpdateFeedback(Feedback feedback);
    }
}
