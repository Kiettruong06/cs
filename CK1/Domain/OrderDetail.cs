using System;

namespace RiceStoreOOP.Domain
{
    /// <summary>
    /// Chi tiết đơn hàng: 1 sản phẩm + số kg.
    /// </summary>
    public class OrderDetail
    {
        public Product Product { get; }
        public int QuantityKg { get; private set; }

        public OrderDetail(Product product, int quantityKg)
        {
            Product = product ?? throw new ArgumentNullException(nameof(product));
            SetQuantity(quantityKg);
        }

        public void SetQuantity(int quantityKg)
        {
            if (quantityKg <= 0) throw new ArgumentOutOfRangeException(nameof(quantityKg));
            QuantityKg = quantityKg;
        }

        public decimal LineTotal => Product.UnitPrice * QuantityKg;

        public override string ToString()
        {
            return $"{Product.Name} x {QuantityKg}kg = {LineTotal:n0} đ";
        }
    }
}