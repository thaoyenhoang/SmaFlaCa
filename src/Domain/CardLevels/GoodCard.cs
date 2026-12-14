using SmaFlaCa_Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmaFlaCa_Domain.CardLevels
{
    public class GoodCard:Flashcard
    {
        public override int GetReviewInterval()
        {
            return 3;
        }
    }
}
