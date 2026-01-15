using System;
using System.Linq;
using MusicStoreOOP.Domain;
using MusicStoreOOP.Services;

namespace MusicStoreOOP
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            // Run validation tests first
            Console.WriteLine("========================================");
            Console.WriteLine("   MUSIC INSTRUMENT STORE - Validation");
            Console.WriteLine("========================================\n");
            TestValidation.RunTests();
            
            Console.WriteLine("\n========================================");
            Console.WriteLine("   MUSIC INSTRUMENT STORE - Demo");
            Console.WriteLine("========================================\n");
            
            var sales = new SalesService();

            // ====== Subscribe events (delegate + event) ======
            sales.Log += msg => Console.WriteLine(msg);
            sales.OrderCreated += (sender, e) =>
            {
                Console.WriteLine($"[EVENT] OrderCreated: {e.DonHang.Ma} for customer {e.DonHang.KhachHang.Ma}");
            };
            sales.OrderPaid += (sender, e) =>
            {
                Console.WriteLine($"[EVENT] OrderPaid: {e.DonHang.Ma} total={e.DonHang.TongCong:n0} đ");
            };

            // ====== Seed data in Main() ======
            // Customers (>=4, 2 loại)
            var kh1 = new WalkInCustomer("C001", "Khach Vang Lai 1");
            var kh2 = new WalkInCustomer("C002", "Khach Vang Lai 2");
            var kh3 = new StoreCustomer("M001", "Nguyen Minh Dao", "Gold", 150);
            var kh4 = new StoreCustomer("M002", "Cao Hong Anh", "VIP", 220);

            sales.DsKhachHang.AddRange(new Customer[] { kh1, kh2, kh3, kh4 });

            // Products (>=6) - nhạc cụ
            var nc1 = new Product("NC01", "Guitar Acoustic Yamaha", InstrumentCategory.Guitar, "Yamaha", 3800000m, 50);
            var nc2 = new Product("NC02", "Piano Casio", InstrumentCategory.Piano, "Casio", 5500000m, 30);
            var nc3 = new Product("NC03", "Bo Trong Jazz", InstrumentCategory.Drums, "Pearl", 12000000m, 15);
            var nc4 = new Product("NC04", "Violin Co Dien", InstrumentCategory.Violin, "Stentor", 4200000m, 25);
            var nc5 = new Product("NC05", "Sao Truc", InstrumentCategory.Flute, "Viet Nam", 150000m, 100);
            var nc6 = new Product("NC06", "Saxophone Alto", InstrumentCategory.Saxophone, "Selmer", 8500000m, 20);

            sales.DsNhacCu.AddRange(new[] { nc1, nc2, nc3, nc4, nc5, nc6 });

            // ====== Create orders (>=4, each >=2 details) ======
            var dh1 = sales.CreateOrder(kh1, new DateTime(2025, 12, 27, 9, 10, 0));
            dh1.AddItem(nc1, 2);  // 2 cái guitar
            dh1.AddItem(nc5, 5);  // 5 cái sáo

            var dh2 = sales.CreateOrder(kh3, new DateTime(2025, 12, 27, 10, 30, 0));
            dh2.AddItem(nc2, 1);  // 1 cái piano
            dh2.AddItem(nc6, 1);  // 1 cái saxophone
            dh2.AddItem(nc3, 1);  // 1 bộ trống

            var dh3 = sales.CreateOrder(kh4, new DateTime(2025, 12, 27, 14, 0, 0));
            dh3.AddItem(nc1, 3);  // 3 cái guitar
            dh3.AddItem(nc4, 2);  // 2 cái violin

            var dh4 = sales.CreateOrder(kh2, new DateTime(2025, 12, 27, 15, 20, 0));
            dh4.AddItem(nc5, 10); // 10 cái sáo
            dh4.AddItem(nc6, 2);  // 2 cái saxophone

            // Make dh4 cancelled
            sales.CancelOrder(dh4);

            // Pay some orders
            sales.PayOrder(dh1);
            sales.PayOrder(dh2);
            sales.PayOrder(dh3);

            // Print an invoice
            Console.WriteLine();
            Console.WriteLine(dh2.Print());

            // ====== LINQ queries outputs ======
            Console.WriteLine("\n====== LINQ 1: Orders by status (Paid) - lambda ======");
            foreach (var o in sales.OrdersByStatus(OrderStatus.Paid))
            {
                Console.WriteLine($"- {o.Ma} | {o.KhachHang.Ma} | {o.TongCong:n0} đ");
            }

            Console.WriteLine("\n====== LINQ 2: Total revenue (Paid) - lambda ======");
            Console.WriteLine($"Total revenue = {sales.TotalRevenuePaid():n0} đ");

            Console.WriteLine("\n====== LINQ 3: Top 3 products by quantity - lambda ======");
            foreach (var x in sales.TopProductsByQuantity(3))
                Console.WriteLine($"- {x.ProductName} : {x.TotalQuantity} cái");

            Console.WriteLine("\n====== LINQ 4: Customers spent > 15,000,000 - lambda ======");
            foreach (var x in sales.CustomersSpentMoreThan(15_000_000m))
                Console.WriteLine($"- {x.Customer.Ma} | {x.Customer.HoTen} | spent={x.TotalSpent:n0} đ");

            Console.WriteLine("\n====== LINQ 5: Revenue by customer type - lambda ======");
            foreach (var x in sales.RevenueByCustomerType())
                Console.WriteLine($"- {x.CustomerType} : {x.TotalRevenue:n0} đ");

            Console.WriteLine("\n====== LINQ 6: Detail sales report - query expression ======");
            foreach (var r in sales.DetailSalesReport_QueryExpression().Take(10))
                Console.WriteLine($"- {r.OrderId} | {r.CustomerId} | {r.ProductId} | {r.ProductName} | {r.Quantity} cái | {r.LineTotal:n0} đ");

            // Bonus: query expression example (lọc khách thành viên VIP)
            Console.WriteLine("\n====== BONUS Query Expression: VIP members ======");
            var vipMembers =
                from c in sales.DsKhachHang.All().OfType<StoreCustomer>()
                where c.HangThanhVien.ToUpperInvariant() == "VIP"
                select c;

            foreach (var m in vipMembers)
                Console.WriteLine($"- {m.Ma} | {m.HoTen} | tier={m.HangThanhVien} | points={m.Diem}");

            Console.WriteLine("\nDone. Press any key to exit...");
            Console.ReadKey();
        }
    }
}