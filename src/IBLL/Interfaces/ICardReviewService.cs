using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.Models;

namespace SmaFlaCa_IBLL.Interfaces
{
    public interface ICardReviewService
    {
        int CreateCardReview(CardReview cardReview);
    }
}
