using System;

namespace RiceStoreOOP.Domain
{
    /// <summary>
    /// Khách vãng lai: không giảm hoặc giảm rất ít theo ngưỡng.
    /// </summary>
    public class WalkInCustomer : Customer
    {
        public WalkInCustomer(string id, string fullName) : base(id, fullName) { }

        /// <summary>
        /// Quy tắc demo:
        /// - Nếu tổng trước giảm >= 1,000,000 => giảm 2%
        /// - Ngược lại: 0
        /// </summary>
        public override decimal GetDiscountAmount(decimal amountBeforeDiscount)
        {
            if (amountBeforeDiscount >= 1_000_000m)
            {
                return Math.Round(amountBeforeDiscount * 0.02m, 0);
            }
            return 0m;
        }
    }
}