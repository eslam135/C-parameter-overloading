using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1
{
    internal static class Math
    {
        public static Double Add(Double a, Double b)
        {
            return a + b;
        }

        public static Double Subtract(Double a, Double b)
        {
            return a - b;
        }

        public static Double Multiply(Double a, Double b)
        {
            return a * b;
        }

        public static Double Divide(Double a, Double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Denominator cannot be zero.");
            }
            return a / b;
        }
    }
}
