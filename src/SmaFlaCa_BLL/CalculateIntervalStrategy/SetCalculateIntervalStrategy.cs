using SmaFlaCa_BLL.Services;
using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_IBLL.Interfaces;

namespace SmaFlaCa_BLL.CalculateIntervalStrategy
{
    public class SetCalculateIntervalStrategy
    {
        private ICalculateIntervalStrategy calculateIntervalStrategy;
        public SetCalculateIntervalStrategy(ICalculateIntervalStrategy calculateIntervalStrategy)
        {
            this.calculateIntervalStrategy = calculateIntervalStrategy;
        }
        public void SetStrategy(ICalculateIntervalStrategy calculateIntervalStrategy)
        {
            this.calculateIntervalStrategy = calculateIntervalStrategy;
        }
        public int ApplyStrategy()
        {
            return this.calculateIntervalStrategy.GetReviewInterval();
        }
    }
}
