using System;
using System.Collections.Generic;

namespace Lab4
{
    public class Radix
    {
        private readonly int _number;

        public Radix(int number)
        {
            if (number < 0) throw new ArgumentException("Incorrect Value");
            _number = number;
        }

        public string ConvertDecimalToAnother(int radix = 2)
        {
            if (radix < 2 || radix > 16) throw new ArgumentException("Invalid Radix");

            if (_number == 0) return "0";

            int n = _number;
            var result = new List<char>();

            while (n > 0)
            {
                int value = n % radix;
                result.Add(value < 10 ? (char)('0' + value) : (char)('A' + (value - 10)));
                n /= radix;
            }

            result.Reverse();
            return new string(result.ToArray());
        }
    }
}
