using System;
using System.Linq;
using RiceStoreOOP.Domain;
using RiceStoreOOP.Services;

namespace RiceStoreOOP
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            var sales = new SalesService();

            // ====== Subscribe events (delegate + event) ======
            sales.Log += msg => Console.WriteLine(msg);
            sales.OrderCreated += (sender, e) =>
            {
                Console.WriteLine($"[EVENT] OrderCreated: {e.Order.Id} for customer {e.Order.Customer.Id}");
            };
            sales.OrderPaid += (sender, e) =>
            {
                Console.WriteLine($"[EVENT] OrderPaid: {e.Order.Id} total={e.Order.Total:n0} đ");
            };

            // ====== Seed data in Main() ======
            // Customers (>=4, 2 loại)
            var c1 = new WalkInCustomer("C001", "Khach Vang Lai 1");
            var c2 = new WalkInCustomer("C002", "Khach Vang Lai 2");
            var c3 = new StoreCustomer("M001", "Nguyen Minh Dao", "Gold", 150);
            var c4 = new StoreCustomer("M002", "Cao Hong Anh", "VIP", 220);

            sales.Customers.AddRange(new Customer[] { c1, c2, c3, c4 });

            // Products (>=6)
            var p1 = new Product("R01", "Gao ST25", RiceCategory.ST, "Soc Trang", 38000m, 300);
            var p2 = new Product("R02", "Gao Thom Jasmine", RiceCategory.Jasmine, "An Giang", 32000m, 200);
            var p3 = new Product("R03", "Gao Lut", RiceCategory.Brown, "Lam Dong", 45000m, 150);
            var p4 = new Product("R04", "Gao Nep", RiceCategory.Sticky, "Dong Thap", 36000m, 120);
            var p5 = new Product("R05", "Gao Tam", RiceCategory.Broken, "Tien Giang", 24000m, 500);
            var p6 = new Product("R06", "Gao Thom", RiceCategory.Aromatic, "Can Tho", 30000m, 250);

            sales.Products.AddRange(new[] { p1, p2, p3, p4, p5, p6 });

            // ====== Create orders (>=4, each >=2 details) ======
            var o1 = sales.CreateOrder(c1, new DateTime(2025, 12, 27, 9, 10, 0));
            o1.AddItem(p1, 5);
            o1.AddItem(p5, 10);

            var o2 = sales.CreateOrder(c3, new DateTime(2025, 12, 27, 10, 30, 0));
            o2.AddItem(p2, 10);
            o2.AddItem(p6, 5);
            o2.AddItem(p3, 2);

            var o3 = sales.CreateOrder(c4, new DateTime(2025, 12, 27, 14, 0, 0));
            o3.AddItem(p1, 20);
            o3.AddItem(p4, 5);

            var o4 = sales.CreateOrder(c2, new DateTime(2025, 12, 27, 15, 20, 0));
            o4.AddItem(p5, 25);
            o4.AddItem(p6, 10);

            // Make o4 cancelled
            sales.CancelOrder(o4);

            // Pay some orders
            sales.PayOrder(o1);
            sales.PayOrder(o2);
            sales.PayOrder(o3);

            // Print an invoice
            Console.WriteLine();
            Console.WriteLine(o2.Print());

            // ====== LINQ queries outputs ======
            Console.WriteLine("\n====== LINQ 1: Orders by status (Paid) - lambda ======");
            foreach (var o in sales.OrdersByStatus(OrderStatus.Paid))
            {
                Console.WriteLine($"- {o.Id} | {o.Customer.Id} | {o.Total:n0} đ");
            }

            Console.WriteLine("\n====== LINQ 2: Total revenue (Paid) - lambda ======");
            Console.WriteLine($"Total revenue = {sales.TotalRevenuePaid():n0} đ");

            Console.WriteLine("\n====== LINQ 3: Top 3 products by kg - lambda ======");
            foreach (var x in sales.TopProductsByKg(3))
                Console.WriteLine($"- {x.ProductName} : {x.TotalKg} kg");

            Console.WriteLine("\n====== LINQ 4: Customers spent > 1,500,000 - lambda ======");
            foreach (var x in sales.CustomersSpentMoreThan(1_500_000m))
                Console.WriteLine($"- {x.Customer.Id} | {x.Customer.FullName} | spent={x.TotalSpent:n0} đ");

            Console.WriteLine("\n====== LINQ 5: Revenue by customer type - lambda ======");
            foreach (var x in sales.RevenueByCustomerType())
                Console.WriteLine($"- {x.CustomerType} : {x.TotalRevenue:n0} đ");

            Console.WriteLine("\n====== LINQ 6: Detail sales report - query expression ======");
            foreach (var r in sales.DetailSalesReport_QueryExpression().Take(10))
                Console.WriteLine($"- {r.OrderId} | {r.CustomerId} | {r.ProductId} | {r.ProductName} | {r.Kg}kg | {r.LineTotal:n0} đ");

            // Bonus: query expression example (lọc khách thành viên VIP)
            Console.WriteLine("\n====== BONUS Query Expression: VIP members ======");
            var vipMembers =
                from c in sales.Customers.All().OfType<StoreCustomer>()
                where c.Tier.ToUpperInvariant() == "VIP"
                select c;

            foreach (var m in vipMembers)
                Console.WriteLine($"- {m.Id} | {m.FullName} | tier={m.Tier} | points={m.Points}");

            Console.WriteLine("\nDone. Press any key to exit...");
            Console.ReadKey();
        }
    }
}