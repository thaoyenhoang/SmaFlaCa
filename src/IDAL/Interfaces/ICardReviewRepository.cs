using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.Models;
namespace SmaFlaCa_IDAL.Interfaces
{
    public interface ICardReviewRepository
    {
        int CreateCardReview(CardReview cardReview);
        CardReview GetCardReviewById(int reviewId);
        void UpdateNextReviewDate(CardReview cardReview);
    }
}
