using System;

namespace MusicStoreOOP.Domain
{
    /// <summary>
    /// Khách vãng lai: không giảm hoặc giảm rất ít theo ngưỡng.
    /// </summary>
    public class WalkInCustomer : Customer
    {
        public WalkInCustomer(string ma, string hoTen) : base(ma, hoTen) { }

        /// <summary>
        /// Quy tắc demo:
        /// - Nếu tổng trước giảm >= 1,000,000 => giảm 2%
        /// - Ngược lại: 0
        /// </summary>
        public override decimal GetDiscountAmount(decimal tienTruocGiamGia)
        {
            if (tienTruocGiamGia >= 1_000_000m)
            {
                return Math.Round(tienTruocGiamGia * 0.02m, 0);
            }
            return 0m;
        }
    }
}