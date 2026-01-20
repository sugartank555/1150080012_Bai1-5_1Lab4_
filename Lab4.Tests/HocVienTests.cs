using Lab4;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Lab4.Tests
{
    [TestClass]
    public class HocVienTests
    {
        [TestMethod]
        public void HocVien_Scholarship_True_WhenAvgGe8_AndAllGe5()
        {
            var hv = new HocVien("HV01", "Nguyen Van A", "HN", 8, 8, 8);
            Assert.IsTrue(hv.DuDieuKienHocBong);
            Assert.AreEqual(8.0, hv.DiemTrungBinh, 1e-12);
        }

        [TestMethod]
        public void HocVien_Scholarship_False_WhenAnySubjectBelow5()
        {
            var hv = new HocVien("HV02", "Nguyen Van B", "HCM", 10, 9, 4.9);
            Assert.IsFalse(hv.DuDieuKienHocBong);
        }

        [TestMethod]
        public void HocVien_Scholarship_False_WhenAvgBelow8()
        {
            var hv = new HocVien("HV03", "Nguyen Van C", "DN", 7.5, 8.0, 8.0); // avg < 8
            Assert.IsFalse(hv.DuDieuKienHocBong);
        }

        [TestMethod]
        public void TrungTamGiaSu_FilterScholarship_Correct()
        {
            var tt = new TrungTamGiaSu();
            tt.ThemHocVien(new HocVien("HV01", "A", "HN", 8, 8, 8));   // pass
            tt.ThemHocVien(new HocVien("HV02", "B", "HN", 9, 9, 4));   // fail (one < 5)
            tt.ThemHocVien(new HocVien("HV03", "C", "HN", 7, 8, 9));   // avg = 8.0, all >=5 => pass

            var ds = tt.DanhSachHocBong();
            Assert.AreEqual(2, ds.Count);
            Assert.AreEqual("HV01", ds[0].MaSo);
            Assert.AreEqual("HV03", ds[1].MaSo);
        }

        [TestMethod]
        public void HocVien_InvalidScore_ShouldThrow()
        {
            Assert.ThrowsException<ArgumentException>(() =>
            {
                _ = new HocVien("HV04", "D", "HN", 11, 8, 8);
            });
        }
    }
}
