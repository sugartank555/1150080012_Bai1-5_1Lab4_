using Lab4;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Lab4.Tests
{
    [TestClass]
    public class RadixTests
    {
        [DataTestMethod]
        [DataRow(10, 2, "1010")]
        [DataRow(31, 2, "11111")]
        [DataRow(255, 16, "FF")]
        [DataRow(255, 8, "377")]
        [DataRow(0, 2, "0")]
        public void ConvertDecimalToAnother_Valid(int number, int radix, string expected)
        {
            var r = new Radix(number);
            Assert.AreEqual(expected, r.ConvertDecimalToAnother(radix));
        }

        [TestMethod]
        public void ConvertDecimalToAnother_InvalidRadix_ShouldThrow()
        {
            var r = new Radix(10);
            var ex = Assert.ThrowsException<ArgumentException>(() => r.ConvertDecimalToAnother(1));
            Assert.AreEqual("Invalid Radix", ex.Message);
        }

        [TestMethod]
        public void Radix_NegativeNumber_ShouldThrow()
        {
            var ex = Assert.ThrowsException<ArgumentException>(() => _ = new Radix(-5));
            Assert.AreEqual("Incorrect Value", ex.Message);
        }
    }
}
