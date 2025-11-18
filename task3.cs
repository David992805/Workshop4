using System;

namespace Workshop04
{

    public class ParameterDemo
    {
        // Increases the number by 10 using ref
        public void Increase(ref int number)
        {
            number += 10;
        }

        // Assigns full name to the out parameter
        public void GetFullName(out string fullname)
        {
            fullname = "David Koirala";
        }

        // Sums all numbers using params
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int n in numbers)
            {
                sum += n;
            }
            return sum;
        }
    }
}
