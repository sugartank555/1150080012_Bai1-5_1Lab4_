using Lab4;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Lab4.Tests
{
    [TestClass]
    public class PolynomialTests
    {
        [TestMethod]
        public void Polynomial_Evaluate_Correct()
        {
            // P(x) = 1 + 2x + 3x^2, x=2 => 1 + 4 + 12 = 17
            var p = new Polynomial(2, new[] { 1, 2, 3 });
            Assert.AreEqual(17, p.Evaluate(2));
        }

        [TestMethod]
        public void Polynomial_NegativeDegree_ShouldThrow_InvalidData()
        {
            var ex = Assert.ThrowsException<ArgumentException>(() =>
            {
                _ = new Polynomial(-1, new[] { 1 });
            });
            Assert.AreEqual("Invalid Data", ex.Message);
        }

        [TestMethod]
        public void Polynomial_NotEnoughCoefficients_ShouldThrow_InvalidData()
        {
            var ex = Assert.ThrowsException<ArgumentException>(() =>
            {
                // n=2 cần 3 hệ số, nhưng chỉ đưa 2
                _ = new Polynomial(2, new[] { 1, 2 });
            });
            Assert.AreEqual("Invalid Data", ex.Message);
        }
    }
}
