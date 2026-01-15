using System;
using MusicStoreOOP.Core;

namespace MusicStoreOOP.Domain
{
    /// <summary>
    /// Trừu tượng hóa khách hàng: lớp abstract.
    /// Đa hình: GetDiscountAmount sẽ override ở các lớp con.
    /// </summary>
    public abstract class Customer : IDiscountable
    {
        public string Ma { get; }
        public string HoTen { get; }

        protected Customer(string ma, string hoTen)
        {
            if (string.IsNullOrWhiteSpace(ma)) throw new ArgumentException(nameof(ma));
            if (string.IsNullOrWhiteSpace(hoTen)) throw new ArgumentException(nameof(hoTen));
            Ma = ma;
            HoTen = hoTen;
        }

        public abstract decimal GetDiscountAmount(decimal tienTruocGiamGia);

        public override string ToString()
        {
            return $"{Ma} - {HoTen} ({GetType().Name})";
        }
    }
}