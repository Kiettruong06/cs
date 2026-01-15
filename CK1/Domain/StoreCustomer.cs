using System;

namespace RiceStoreOOP.Domain
{
    /// <summary>
    /// Khách của cửa hàng (thành viên): có hạng và điểm, giảm khác nhau.
    /// </summary>
    public class StoreCustomer : Customer
    {
        public string Tier { get; } // Silver/Gold/VIP (demo)
        public int Points { get; private set; }

        public StoreCustomer(string id, string fullName, string tier, int points) : base(id, fullName)
        {
            Tier = string.IsNullOrWhiteSpace(tier) ? "Silver" : tier;
            Points = Math.Max(0, points);
        }

        /// <summary>
        /// Quy tắc demo:
        /// - Silver: 5%
        /// - Gold: 8%
        /// - VIP: 12%
        /// - Nếu Points >= 200 thì thêm 1% (bonus)
        /// </summary>
        public override decimal GetDiscountAmount(decimal amountBeforeDiscount)
        {
            decimal rate;
            switch (Tier.ToUpperInvariant())
            {
                case "VIP": rate = 0.12m; break;
                case "GOLD": rate = 0.08m; break;
                default: rate = 0.05m; break;
            }

            if (Points >= 200) rate += 0.01m;
            return Math.Round(amountBeforeDiscount * rate, 0);
        }

        public void AddPoints(int add)
        {
            if (add > 0) Points += add;
        }
    }
}