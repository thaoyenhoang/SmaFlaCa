using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.Models;

namespace SmaFlaCa_Domain.CardLevels
{
    public class HardCard:Flashcard
    {
        public override int GetReviewInterval()
        {
            return 1;
        }
    }
}
