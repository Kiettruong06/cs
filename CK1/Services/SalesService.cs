using System;
using System.Collections.Generic;
using System.Linq;
using MusicStoreOOP.Core;
using MusicStoreOOP.Domain;

namespace MusicStoreOOP.Services
{
    /// <summary>
    /// Service quản lý bán hàng:
    /// - Có Repository<T> (Generic) để lưu dữ liệu.
    /// - Có event OrderCreated / OrderPaid (delegate + event).
    /// </summary>
    public class SalesService
    {
        // Generic repositories
        public Repository<Customer> DsKhachHang { get; } = new Repository<Customer>();
        public Repository<Product> DsNhacCu { get; } = new Repository<Product>();
        public Repository<Order> DsDonHang { get; } = new Repository<Order>();

        // Delegate kiểu custom (để thấy rõ "ủy thác")
        public delegate void OrderLogHandler(string message);

        // Event theo EventHandler<TEventArgs>
        public event EventHandler<OrderCreatedEventArgs> OrderCreated;
        public event EventHandler<OrderPaidEventArgs> OrderPaid;

        // Event dùng delegate custom
        public event OrderLogHandler Log;

        private int _orderCounter = 1;

        public Order CreateOrder(Customer khachHang, DateTime thoiGian)
        {
            var ma = $"ORD-{_orderCounter:0000}";
            _orderCounter++;

            var donHang = new Order(ma, khachHang, thoiGian);
            DsDonHang.Add(donHang);

            Log?.Invoke($"[LOG] Created order {ma} for {khachHang.Ma}");
            OrderCreated?.Invoke(this, new OrderCreatedEventArgs(donHang));
            return donHang;
        }

        public void PayOrder(Order donHang)
        {
            donHang.Pay();

            // Nếu là khách thành viên: cộng điểm (demo: 1 điểm / 100k)
            var khachThanhVien = donHang.KhachHang as StoreCustomer;
            if (khachThanhVien != null)
            {
                var themDiem = (int)Math.Floor(donHang.TongCong / 100_000m);
                khachThanhVien.ThemDiem(themDiem);
                Log?.Invoke($"[LOG] Member points +{themDiem} => total={khachThanhVien.Diem}");
            }

            Log?.Invoke($"[LOG] Paid order {donHang.Ma} total={donHang.TongCong:n0}");
            OrderPaid?.Invoke(this, new OrderPaidEventArgs(donHang));
        }

        public void CancelOrder(Order donHang)
        {
            donHang.Cancel();
            Log?.Invoke($"[LOG] Cancelled order {donHang.Ma}");
        }

        // ====== LINQ queries ======

        /// <summary>LINQ 1: lọc đơn theo trạng thái (lambda).</summary>
        public IEnumerable<Order> OrdersByStatus(OrderStatus trangThai)
            => DsDonHang.All().Where(o => o.TrangThai == trangThai);

        /// <summary>LINQ 2: tổng doanh thu (Paid) - lambda.</summary>
        public decimal TotalRevenuePaid()
            => DsDonHang.All().Where(o => o.TrangThai == OrderStatus.Paid).Sum(o => o.TongCong);

        /// <summary>LINQ 3: top N sản phẩm bán chạy theo số lượng (lambda).</summary>
        public IEnumerable<(string ProductName, int TotalQuantity)> TopProductsByQuantity(int soLuong)
        {
            var q =
                DsDonHang.All()
                .Where(o => o.TrangThai == OrderStatus.Paid)
                .SelectMany(o => o.ChiTiet)
                .GroupBy(d => d.NhacCu.Ten)
                .Select(g => (ProductName: g.Key, TotalQuantity: g.Sum(x => x.SoLuong)))
                .OrderByDescending(x => x.TotalQuantity)
                .Take(soLuong);

            return q;
        }

        /// <summary>LINQ 4: khách có tổng mua > X (lambda).</summary>
        public IEnumerable<(Customer Customer, decimal TotalSpent)> CustomersSpentMoreThan(decimal nguong)
        {
            var q = DsDonHang.All()
                .Where(o => o.TrangThai == OrderStatus.Paid)
                .GroupBy(o => o.KhachHang)
                .Select(g => (Customer: g.Key, TotalSpent: g.Sum(x => x.TongCong)))
                .Where(x => x.TotalSpent > nguong)
                .OrderByDescending(x => x.TotalSpent);

            return q;
        }

        /// <summary>LINQ 5: group theo loại khách (WalkIn vs Store) (lambda).</summary>
        public IEnumerable<(string CustomerType, decimal TotalRevenue)> RevenueByCustomerType()
        {
            var q = DsDonHang.All()
                .Where(o => o.TrangThai == OrderStatus.Paid)
                .GroupBy(o => o.KhachHang.GetType().Name)
                .Select(g => (CustomerType: g.Key, TotalRevenue: g.Sum(x => x.TongCong)))
                .OrderByDescending(x => x.TotalRevenue);

            return q;
        }

        /// <summary>LINQ 6: báo cáo bán hàng chi tiết (query expression) join.</summary>
        public IEnumerable<(string OrderId, string CustomerId, string ProductId, string ProductName, int Quantity, decimal LineTotal)> DetailSalesReport_QueryExpression()
        {
            var donHang = DsDonHang.All();

            // Query expression (theo yêu cầu đề)
            var q =
                from o in donHang
                where o.TrangThai == OrderStatus.Paid
                from d in o.ChiTiet
                select (o.Ma, o.KhachHang.Ma, d.NhacCu.Ma, d.NhacCu.Ten, d.SoLuong, d.ThanhTien);

            return q;
        }
    }
}