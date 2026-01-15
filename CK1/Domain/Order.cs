using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RiceStoreOOP.Core;

namespace RiceStoreOOP.Domain
{
    /// <summary>
    /// Đơn hàng: chứa chi tiết; tính tiền; trạng thái.
    /// Có IPrintable để in hóa đơn.
    /// </summary>
    public class Order : IPrintable
    {
        public string Id { get; }
        public Customer Customer { get; }
        public DateTime CreatedAt { get; }
        public OrderStatus Status { get; private set; }

        public IReadOnlyList<OrderDetail> Details => _details;
        private readonly List<OrderDetail> _details = new List<OrderDetail>();

        public const decimal VatRate = 0.10m; // 10% VAT demo

        public Order(string id, Customer customer, DateTime createdAt)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException(nameof(id));
            Id = id;
            Customer = customer ?? throw new ArgumentNullException(nameof(customer));
            CreatedAt = createdAt;
            Status = OrderStatus.New;
        }

        public void AddItem(Product product, int quantityKg)
        {
            EnsureEditable();

            var existing = _details.FirstOrDefault(d => d.Product.Id == product.Id);
            if (existing != null)
            {
                existing.SetQuantity(existing.QuantityKg + quantityKg);
            }
            else
            {
                _details.Add(new OrderDetail(product, quantityKg));
            }
        }

        public void RemoveItem(string productId)
        {
            EnsureEditable();
            _details.RemoveAll(d => d.Product.Id == productId);
        }

        public void UpdateQuantity(string productId, int newQuantityKg)
        {
            EnsureEditable();
            var d = _details.FirstOrDefault(x => x.Product.Id == productId);
            if (d == null) throw new ArgumentException("Product not found in order.");
            d.SetQuantity(newQuantityKg);
        }

        public decimal Subtotal => _details.Sum(d => d.LineTotal);

        /// <summary>
        /// Giảm giá: gọi đa hình theo loại khách hàng (override).
        /// </summary>
        public decimal Discount => Customer.GetDiscountAmount(Subtotal);

        public decimal Vat => Math.Round((Subtotal - Discount) * VatRate, 0);

        public decimal Total => Math.Max(0, Subtotal - Discount + Vat);

        public void Pay()
        {
            if (Status == OrderStatus.Cancelled) throw new InvalidOperationException("Cannot pay cancelled order.");
            if (Status == OrderStatus.Paid) throw new InvalidOperationException("Order already paid.");
            if (_details.Count == 0) throw new InvalidOperationException("Empty order cannot be paid.");
            Status = OrderStatus.Paid;
        }

        public void Cancel()
        {
            if (Status == OrderStatus.Paid) throw new InvalidOperationException("Cannot cancel paid order.");
            Status = OrderStatus.Cancelled;
        }

        public string Print()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"====== INVOICE {Id} ======");
            sb.AppendLine($"Customer : {Customer}");
            sb.AppendLine($"Created : {CreatedAt:yyyy-MM-dd HH:mm}");
            sb.AppendLine($"Status : {Status}");
            sb.AppendLine("---- Items ----");
            foreach (var d in _details)
            {
                sb.AppendLine($"- {d.Product.Name} | {d.QuantityKg}kg | {d.Product.UnitPrice:n0} đ/kg | {d.LineTotal:n0} đ");
            }
            sb.AppendLine($"Subtotal : {Subtotal:n0} đ");
            sb.AppendLine($"Discount : -{Discount:n0} đ");
            sb.AppendLine($"VAT (10%): {Vat:n0} đ");
            sb.AppendLine($"TOTAL : {Total:n0} đ");
            sb.AppendLine("==========================");
            return sb.ToString();
        }

        private void EnsureEditable()
        {
            if (Status != OrderStatus.New)
                throw new InvalidOperationException("Order is not editable when status is not New.");
        }
    }
}