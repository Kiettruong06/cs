using System;

namespace RiceStoreOOP.Domain
{
    /// <summary>
    /// Sản phẩm gạo.
    /// </summary>
    public class Product
    {
        public string Id { get; }
        public string Name { get; }
        public RiceCategory Category { get; }
        public string Origin { get; }
        public decimal UnitPrice { get; } // VND per kg (demo)
        public int StockKg { get; private set; }

        public Product(string id, string name, RiceCategory category, string origin, decimal unitPrice, int stockKg)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException(nameof(id));
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException(nameof(name));
            if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));
            if (stockKg < 0) throw new ArgumentOutOfRangeException(nameof(stockKg));

            Id = id;
            Name = name;
            Category = category;
            Origin = origin;
            UnitPrice = unitPrice;
            StockKg = stockKg;
        }

        public void DecreaseStock(int kg)
        {
            if (kg <= 0) throw new ArgumentOutOfRangeException(nameof(kg));
            if (StockKg < kg) throw new InvalidOperationException("Not enough stock.");
            StockKg -= kg;
        }

        public override string ToString()
        {
            return $"{Id} | {Name} | {Category} | {Origin} | {UnitPrice:n0} đ/kg | stock={StockKg}kg";
        }
    }
}