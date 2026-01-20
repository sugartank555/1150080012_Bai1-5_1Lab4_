using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab4
{
    public class HocVien
    {
        public string MaSo { get; }
        public string HoTen { get; }
        public string QueQuan { get; }

        public double Diem1 { get; }
        public double Diem2 { get; }
        public double Diem3 { get; }

        public HocVien(string maSo, string hoTen, string queQuan, double diem1, double diem2, double diem3)
        {
            if (string.IsNullOrWhiteSpace(maSo)) throw new ArgumentException("Invalid Student Id");
            if (string.IsNullOrWhiteSpace(hoTen)) throw new ArgumentException("Invalid Name");

            ValidateScore(diem1);
            ValidateScore(diem2);
            ValidateScore(diem3);

            MaSo = maSo.Trim();
            HoTen = hoTen.Trim();
            QueQuan = (queQuan ?? "").Trim();

            Diem1 = diem1;
            Diem2 = diem2;
            Diem3 = diem3;
        }

        private static void ValidateScore(double score)
        {
            if (score < 0 || score > 10) throw new ArgumentException("Invalid Score");
        }

        public double DiemTrungBinh => (Diem1 + Diem2 + Diem3) / 3.0;

        public bool DuDieuKienHocBong =>
            DiemTrungBinh >= 8.0 && Diem1 >= 5.0 && Diem2 >= 5.0 && Diem3 >= 5.0;
    }

    public class TrungTamGiaSu
    {
        private readonly List<HocVien> _ds = new();

        public void ThemHocVien(HocVien hv)
        {
            if (hv == null) throw new ArgumentNullException(nameof(hv));
            _ds.Add(hv);
        }

        public IReadOnlyList<HocVien> DanhSachHocBong()
        {
            return _ds.Where(h => h.DuDieuKienHocBong).ToList();
        }
    }
}
