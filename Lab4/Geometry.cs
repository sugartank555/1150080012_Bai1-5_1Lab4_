using System;

namespace Lab4
{
    public class Diem
    {
        public double X { get; }
        public double Y { get; }

        public Diem(double x, double y)
        {
            X = x;
            Y = y;
        }
    }

    public class HinhChuNhat
    {
        public Diem TopLeft { get; }
        public Diem BottomRight { get; }

        public HinhChuNhat(Diem topLeft, Diem bottomRight)
        {
            if (topLeft == null) throw new ArgumentNullException(nameof(topLeft));
            if (bottomRight == null) throw new ArgumentNullException(nameof(bottomRight));

            // Validate đúng "trên-trái" và "dưới-phải"
            if (topLeft.X >= bottomRight.X || topLeft.Y <= bottomRight.Y)
                throw new ArgumentException("Invalid Rectangle");

            TopLeft = topLeft;
            BottomRight = bottomRight;
        }

        public double DienTich()
        {
            double width = BottomRight.X - TopLeft.X;
            double height = TopLeft.Y - BottomRight.Y;
            return width * height;
        }

        // Intersect inclusive: chạm cạnh/góc tính là giao nhau
        public bool GiaoNhau(HinhChuNhat other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));

            double left1 = TopLeft.X, right1 = BottomRight.X, top1 = TopLeft.Y, bottom1 = BottomRight.Y;
            double left2 = other.TopLeft.X, right2 = other.BottomRight.X, top2 = other.TopLeft.Y, bottom2 = other.BottomRight.Y;

            bool overlapX = left1 <= right2 && right1 >= left2;
            bool overlapY = top1 >= bottom2 && bottom1 <= top2; // vì top lớn hơn bottom

            return overlapX && overlapY;
        }
    }
}
