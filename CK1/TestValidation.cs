using System;
using System.Linq;
using MusicStoreOOP.Domain;
using MusicStoreOOP.Services;

namespace MusicStoreOOP
{
    /// <summary>
    /// Simple validation tests to verify the transformation works correctly
    /// </summary>
    public class TestValidation
    {
        public static void RunTests()
        {
            Console.WriteLine("====== Running Validation Tests ======\n");
            
            TestInstrumentCategory();
            TestProductCreation();
            TestCustomerDiscount();
            TestOrderCalculations();
            TestLinqQueries();
            
            Console.WriteLine("\n====== All Tests Passed! ======");
        }

        static void TestInstrumentCategory()
        {
            Console.WriteLine("Test 1: InstrumentCategory enum");
            var guitar = InstrumentCategory.Guitar;
            var piano = InstrumentCategory.Piano;
            Assert(guitar.ToString() == "Guitar", "Guitar category name");
            Assert(piano.ToString() == "Piano", "Piano category name");
            Console.WriteLine("✓ InstrumentCategory test passed\n");
        }

        static void TestProductCreation()
        {
            Console.WriteLine("Test 2: Product creation with Vietnamese properties");
            var nc = new Product("NC01", "Guitar Test", InstrumentCategory.Guitar, "Yamaha", 3800000m, 50);
            Assert(nc.Ma == "NC01", "Ma property");
            Assert(nc.Ten == "Guitar Test", "Ten property");
            Assert(nc.ThuongHieu == "Yamaha", "ThuongHieu property");
            Assert(nc.DonGia == 3800000m, "DonGia property");
            Assert(nc.TonKho == 50, "TonKho property");
            
            nc.GiamTonKho(10);
            Assert(nc.TonKho == 40, "TonKho after decrease");
            Console.WriteLine("✓ Product creation test passed\n");
        }

        static void TestCustomerDiscount()
        {
            Console.WriteLine("Test 3: Customer discount calculations");
            var khachVangLai = new WalkInCustomer("C001", "Test Customer");
            var khachThanhVien = new StoreCustomer("M001", "Test Member", "Gold", 150);
            
            // Test walk-in customer discount (2% if >= 1M)
            var discount1 = khachVangLai.GetDiscountAmount(500000m);
            Assert(discount1 == 0m, "Walk-in customer < 1M");
            
            var discount2 = khachVangLai.GetDiscountAmount(1000000m);
            Assert(discount2 == 20000m, "Walk-in customer >= 1M");
            
            // Test store customer discount (8% for Gold)
            var discount3 = khachThanhVien.GetDiscountAmount(1000000m);
            Assert(discount3 == 80000m, "Gold member 8%");
            
            Console.WriteLine("✓ Customer discount test passed\n");
        }

        static void TestOrderCalculations()
        {
            Console.WriteLine("Test 4: Order calculations with Vietnamese properties");
            var kh = new WalkInCustomer("C001", "Test");
            var nc = new Product("NC01", "Guitar", InstrumentCategory.Guitar, "Yamaha", 3800000m, 50);
            var dh = new Order("ORD-001", kh, DateTime.Now);
            
            dh.AddItem(nc, 2);
            
            Assert(dh.Ma == "ORD-001", "Order Ma");
            Assert(dh.KhachHang.Ma == "C001", "KhachHang Ma");
            Assert(dh.ChiTiet.Count == 1, "ChiTiet count");
            Assert(dh.ChiTiet[0].SoLuong == 2, "SoLuong");
            Assert(dh.TamTinh == 7600000m, "TamTinh");
            Assert(dh.GiamGia == 152000m, "GiamGia (2%)");
            
            Console.WriteLine("✓ Order calculations test passed\n");
        }

        static void TestLinqQueries()
        {
            Console.WriteLine("Test 5: LINQ queries with Vietnamese variable names");
            var sales = new SalesService();
            
            var kh1 = new WalkInCustomer("C001", "Customer 1");
            var nc1 = new Product("NC01", "Guitar", InstrumentCategory.Guitar, "Yamaha", 3800000m, 50);
            var nc2 = new Product("NC02", "Piano", InstrumentCategory.Piano, "Casio", 5500000m, 30);
            
            sales.DsKhachHang.Add(kh1);
            sales.DsNhacCu.AddRange(new[] { nc1, nc2 });
            
            var dh = sales.CreateOrder(kh1, DateTime.Now);
            dh.AddItem(nc1, 2);
            dh.AddItem(nc2, 1);
            sales.PayOrder(dh);
            
            // Test LINQ queries
            var paidOrders = sales.OrdersByStatus(OrderStatus.Paid).ToList();
            Assert(paidOrders.Count == 1, "Paid orders count");
            
            var revenue = sales.TotalRevenuePaid();
            Assert(revenue > 0, "Total revenue");
            
            var topProducts = sales.TopProductsByQuantity(2).ToList();
            Assert(topProducts.Count == 2, "Top products count");
            
            Console.WriteLine("✓ LINQ queries test passed\n");
        }

        static void Assert(bool condition, string message)
        {
            if (!condition)
            {
                throw new Exception($"Assertion failed: {message}");
            }
        }
    }
}
