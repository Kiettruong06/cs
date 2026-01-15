using System;

namespace MusicStoreOOP.Domain
{
    /// <summary>
    /// Chi tiết đơn hàng: 1 sản phẩm + số lượng.
    /// </summary>
    public class OrderDetail
    {
        public Product NhacCu { get; }
        public int SoLuong { get; private set; }

        public OrderDetail(Product nhacCu, int soLuong)
        {
            NhacCu = nhacCu ?? throw new ArgumentNullException(nameof(nhacCu));
            SetQuantity(soLuong);
        }

        public void SetQuantity(int soLuong)
        {
            if (soLuong <= 0) throw new ArgumentOutOfRangeException(nameof(soLuong));
            SoLuong = soLuong;
        }

        public decimal ThanhTien => NhacCu.DonGia * SoLuong;

        public override string ToString()
        {
            return $"{NhacCu.Ten} x {SoLuong} cái = {ThanhTien:n0} đ";
        }
    }
}