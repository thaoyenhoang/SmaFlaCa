using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_IBLL.Interfaces;

namespace SmaFlaCa_BLL.CalculateIntervalStrategy
{
    public class HardCardStrategy:ICalculateIntervalStrategy
    {
        public int GetReviewInterval()
        {
            return 1;
        }
    }
}
