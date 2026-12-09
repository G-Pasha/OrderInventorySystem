using OrderInventory.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderInventory.Core.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public OrderStatus Status { get; set; } = OrderStatus.New;
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public decimal TotalAmount => Items.Sum(i => i.TotalPrice);
        public void AddItem(Product product, int quantity)
        {
            if (quantity <= 0) throw new ArgumentException("Quantity must be greater than 0");
            ArgumentNullException.ThrowIfNull(product);

            Items.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductSku = product.Sku,
                ProductName = product.Name,
                Quantity = quantity,
                UnitPrice = product.SellingPrice
            });
        }
    }
}
