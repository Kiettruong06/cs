using System;
using RiceStoreOOP.Core;

namespace RiceStoreOOP.Domain
{
    /// <summary>
    /// Trừu tượng hóa khách hàng: lớp abstract.
    /// Đa hình: GetDiscountAmount sẽ override ở các lớp con.
    /// </summary>
    public abstract class Customer : IDiscountable
    {
        public string Id { get; }
        public string FullName { get; }

        protected Customer(string id, string fullName)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException(nameof(id));
            if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException(nameof(fullName));
            Id = id;
            FullName = fullName;
        }

        public abstract decimal GetDiscountAmount(decimal amountBeforeDiscount);

        public override string ToString()
        {
            return $"{Id} - {FullName} ({GetType().Name})";
        }
    }
}