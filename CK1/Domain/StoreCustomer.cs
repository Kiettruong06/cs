using System;

namespace MusicStoreOOP.Domain
{
    /// <summary>
    /// Khách của cửa hàng (thành viên): có hạng và điểm, giảm khác nhau.
    /// </summary>
    public class StoreCustomer : Customer
    {
        public string HangThanhVien { get; } // Silver/Gold/VIP (demo)
        public int Diem { get; private set; }

        public StoreCustomer(string ma, string hoTen, string hangThanhVien, int diem) : base(ma, hoTen)
        {
            HangThanhVien = string.IsNullOrWhiteSpace(hangThanhVien) ? "Silver" : hangThanhVien;
            Diem = Math.Max(0, diem);
        }

        /// <summary>
        /// Quy tắc demo:
        /// - Silver: 5%
        /// - Gold: 8%
        /// - VIP: 12%
        /// - Nếu Points >= 200 thì thêm 1% (bonus)
        /// </summary>
        public override decimal GetDiscountAmount(decimal tienTruocGiamGia)
        {
            decimal rate;
            switch (HangThanhVien.ToUpperInvariant())
            {
                case "VIP": rate = 0.12m; break;
                case "GOLD": rate = 0.08m; break;
                default: rate = 0.05m; break;
            }

            if (Diem >= 200) rate += 0.01m;
            return Math.Round(tienTruocGiamGia * rate, 0);
        }

        public void ThemDiem(int themDiem)
        {
            if (themDiem > 0) Diem += themDiem;
        }
    }
}