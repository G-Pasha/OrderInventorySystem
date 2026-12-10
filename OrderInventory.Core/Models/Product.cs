using System;
using System.Collections.Generic;
using System.Text;
using CsvHelper;

namespace OrderInventory.Core.Models
{
    [CsvRecord]
    public partial class Product
    {
        public int Id { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public int StockQuantity { get; set; }
        public int MinStockLevel { get; set; }
        [CsvIgnore] public bool IsLowStock => StockQuantity <= MinStockLevel;
    }
}
