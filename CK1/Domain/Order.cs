using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MusicStoreOOP.Core;

namespace MusicStoreOOP.Domain
{
    /// <summary>
    /// Đơn hàng: chứa chi tiết; tính tiền; trạng thái.
    /// Có IPrintable để in hóa đơn.
    /// </summary>
    public class Order : IPrintable
    {
        public string Ma { get; }
        public Customer KhachHang { get; }
        public DateTime NgayTao { get; }
        public OrderStatus TrangThai { get; private set; }

        public IReadOnlyList<OrderDetail> ChiTiet => _chiTiet;
        private readonly List<OrderDetail> _chiTiet = new List<OrderDetail>();

        public const decimal VatRate = 0.10m; // 10% VAT demo

        public Order(string ma, Customer khachHang, DateTime ngayTao)
        {
            if (string.IsNullOrWhiteSpace(ma)) throw new ArgumentException(nameof(ma));
            Ma = ma;
            KhachHang = khachHang ?? throw new ArgumentNullException(nameof(khachHang));
            NgayTao = ngayTao;
            TrangThai = OrderStatus.New;
        }

        public void AddItem(Product nhacCu, int soLuong)
        {
            EnsureEditable();

            var existing = _chiTiet.FirstOrDefault(d => d.NhacCu.Ma == nhacCu.Ma);
            if (existing != null)
            {
                existing.SetQuantity(existing.SoLuong + soLuong);
            }
            else
            {
                _chiTiet.Add(new OrderDetail(nhacCu, soLuong));
            }
        }

        public void RemoveItem(string maNhacCu)
        {
            EnsureEditable();
            _chiTiet.RemoveAll(d => d.NhacCu.Ma == maNhacCu);
        }

        public void UpdateQuantity(string maNhacCu, int soLuongMoi)
        {
            EnsureEditable();
            var d = _chiTiet.FirstOrDefault(x => x.NhacCu.Ma == maNhacCu);
            if (d == null) throw new ArgumentException("Product not found in order.");
            d.SetQuantity(soLuongMoi);
        }

        public decimal TamTinh => _chiTiet.Sum(d => d.ThanhTien);

        /// <summary>
        /// Giảm giá: gọi đa hình theo loại khách hàng (override).
        /// </summary>
        public decimal GiamGia => KhachHang.GetDiscountAmount(TamTinh);

        public decimal ThueVAT => Math.Round((TamTinh - GiamGia) * VatRate, 0);

        public decimal TongCong => Math.Max(0, TamTinh - GiamGia + ThueVAT);

        public void Pay()
        {
            if (TrangThai == OrderStatus.Cancelled) throw new InvalidOperationException("Cannot pay cancelled order.");
            if (TrangThai == OrderStatus.Paid) throw new InvalidOperationException("Order already paid.");
            if (_chiTiet.Count == 0) throw new InvalidOperationException("Empty order cannot be paid.");
            TrangThai = OrderStatus.Paid;
        }

        public void Cancel()
        {
            if (TrangThai == OrderStatus.Paid) throw new InvalidOperationException("Cannot cancel paid order.");
            TrangThai = OrderStatus.Cancelled;
        }

        public string Print()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"====== INVOICE {Ma} ======");
            sb.AppendLine($"Customer : {KhachHang}");
            sb.AppendLine($"Created : {NgayTao:yyyy-MM-dd HH:mm}");
            sb.AppendLine($"Status : {TrangThai}");
            sb.AppendLine("---- Items ----");
            foreach (var d in _chiTiet)
            {
                sb.AppendLine($"- {d.NhacCu.Ten} | {d.SoLuong} cái | {d.NhacCu.DonGia:n0} đ/cái | {d.ThanhTien:n0} đ");
            }
            sb.AppendLine($"Subtotal : {TamTinh:n0} đ");
            sb.AppendLine($"Discount : -{GiamGia:n0} đ");
            sb.AppendLine($"VAT (10%): {ThueVAT:n0} đ");
            sb.AppendLine($"TOTAL : {TongCong:n0} đ");
            sb.AppendLine("==========================");
            return sb.ToString();
        }

        private void EnsureEditable()
        {
            if (TrangThai != OrderStatus.New)
                throw new InvalidOperationException("Order is not editable when status is not New.");
        }
    }
}