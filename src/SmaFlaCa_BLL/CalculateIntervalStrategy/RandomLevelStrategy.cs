using SmaFlaCa_IBLL.Interfaces;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace SmaFlaCa_BLL.CalculateIntervalStrategy
{
    public class RandomLevelStrategy:ICalculateIntervalStrategy
    {
        public int GetReviewInterval()
        {
            int[] intervals = [1, 3, 5];
            Random randomizer= new Random();
            int randomInterval = intervals[randomizer.Next(intervals.Length)];
            return randomInterval;
        }
    }
}
