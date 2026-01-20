using Lab4;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Lab4.Tests
{
    [TestClass]
    public class GeometryTests
    {
        [TestMethod]
        public void Rectangle_Area_Correct()
        {
            var r = new HinhChuNhat(new Diem(0, 10), new Diem(5, 2));
            Assert.AreEqual(40, r.DienTich(), 1e-12); // width=5, height=8
        }

        [TestMethod]
        public void Rectangle_Intersect_Overlap_ShouldBeTrue()
        {
            var r1 = new HinhChuNhat(new Diem(0, 10), new Diem(5, 0));
            var r2 = new HinhChuNhat(new Diem(3, 8), new Diem(8, -2));
            Assert.IsTrue(r1.GiaoNhau(r2));
        }

        [TestMethod]
        public void Rectangle_Intersect_Disjoint_ShouldBeFalse()
        {
            var r1 = new HinhChuNhat(new Diem(0, 10), new Diem(5, 0));
            var r2 = new HinhChuNhat(new Diem(6, 8), new Diem(9, 1));
            Assert.IsFalse(r1.GiaoNhau(r2));
        }

        [TestMethod]
        public void Rectangle_Intersect_TouchingEdge_ShouldBeTrue()
        {
            // r2 chạm cạnh phải của r1 tại x=5
            var r1 = new HinhChuNhat(new Diem(0, 10), new Diem(5, 0));
            var r2 = new HinhChuNhat(new Diem(5, 7), new Diem(8, 2));
            Assert.IsTrue(r1.GiaoNhau(r2));
        }

        [TestMethod]
        public void Rectangle_InvalidInput_ShouldThrow()
        {
            var ex = Assert.ThrowsException<ArgumentException>(() =>
            {
                _ = new HinhChuNhat(new Diem(5, 0), new Diem(0, 10)); // ngược
            });
            Assert.AreEqual("Invalid Rectangle", ex.Message);
        }
    }
}
