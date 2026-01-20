using Lab4;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Lab4.Tests
{
    [TestClass]
    public class MathRecursionTests
    {
        [DataTestMethod]
        [DataRow(2.0, 0, 1.0)]
        [DataRow(2.0, 3, 8.0)]
        [DataRow(5.0, 1, 5.0)]
        [DataRow(2.0, -3, 0.125)]
        [DataRow(-2.0, 3, -8.0)]
        public void Power_ValidCases(double x, int n, double expected)
        {
            double actual = MathRecursion.Power(x, n);
            Assert.AreEqual(expected, actual, 1e-12);
        }

        [TestMethod]
        public void Power_ZeroBase_NegativeExponent_ShouldThrow()
        {
            Assert.ThrowsException<DivideByZeroException>(() =>
            {
                MathRecursion.Power(0.0, -1);
            });
        }
    }
}
