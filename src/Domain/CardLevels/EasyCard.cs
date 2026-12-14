using SmaFlaCa_Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmaFlaCa_Domain.CardLevels
{
    public class EasyCard:Flashcard
    {
        public override int GetReviewInterval()
        {
            return 5;
        }
    }
}
