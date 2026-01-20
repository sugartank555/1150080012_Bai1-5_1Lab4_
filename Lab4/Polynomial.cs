using System;
using System.Collections.Generic;

namespace Lab4
{
    public class Polynomial
    {
        private readonly int _n;
        private readonly IReadOnlyList<int> _a;

        public Polynomial(int n, IList<int> a)
        {
            if (n < 0) throw new ArgumentException("Invalid Data");
            if (a == null || a.Count != n + 1) throw new ArgumentException("Invalid Data");

            _n = n;
            _a = new List<int>(a);
        }

        // Đề nói x là biến nguyên. Ta evaluate bằng Horner/nhân lũy thừa dạng lặp.
        public long Evaluate(int x)
        {
            long result = 0;
            long pow = 1; // x^0

            for (int i = 0; i <= _n; i++)
            {
                result += (long)_a[i] * pow;
                pow *= x; // sang x^(i+1)
            }

            return result;
        }
    }
}
