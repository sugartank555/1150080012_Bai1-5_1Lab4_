using System;

namespace Lab4
{
    public static class MathRecursion
    {
        // Power(x, n) theo đúng đặc tả trong đề.
        public static double Power(double x, int n)
        {
            if (n == 0) return 1.0;

            if (n > 0)
            {
                // x^n = x^(n-1) * x
                return Power(x, n - 1) * x;
            }

            // n < 0: x^n = x^(n+1) / x
            if (x == 0.0)
                throw new DivideByZeroException("x = 0 cannot be used with negative exponent.");

            return Power(x, n + 1) / x;
        }
    }
}
