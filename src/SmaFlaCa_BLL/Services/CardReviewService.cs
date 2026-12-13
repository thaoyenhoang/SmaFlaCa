using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_IDAL.Interfaces;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces;

namespace SmaFlaCa_BLL.Services
{
    public class CardReviewService : ICardReviewService
    {
        private ICardReviewRepository cardReviewRepository;
        public CardReviewService(ICardReviewRepository cardReviewRepository)
        {
            this.cardReviewRepository = cardReviewRepository;
        }   
        public int CreateCardReview(CardReview cardReview)
        {
            return cardReviewRepository.CreateCardReview(cardReview);
        }
    }
}
