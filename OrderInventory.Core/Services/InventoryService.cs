using OrderInventory.Core.Enums;
using OrderInventory.Core.Exceptions;
using OrderInventory.Core.Interfaces;
using OrderInventory.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderInventory.Core.Services
{
    public class InventoryService
    {
        private readonly IRepository<Product> _productRepo;
        private readonly IRepository<Order> _orderRepo;

        public InventoryService(IRepository<Product> productRepo, IRepository<Order> orderRepo)
        {
            _productRepo = productRepo;
            _orderRepo = orderRepo;
        }

        public List<Product> GetAllProducts()
        {
            return _productRepo.GetAll();
        }

        public List<Order> GetAllOrders()
        {
            return _orderRepo.GetAll();
        }

        public List<Product> GetLowStockProducts()
        {
            return GetAllProducts()
                .Where(p => p.IsLowStock)
                .ToList();
        }

        public void ProcessOrder(Order order)
        {
            foreach (var item in order.Items)
            {
                var product = _productRepo.GetById(item.ProductId);
                if (product == null || product.StockQuantity < item.Quantity)
                {
                    throw new InsufficientStockException(
                        $"Недостатньо товару '{item.ProductName}' на складі. Доступно: {product?.StockQuantity ?? 0}");
                }
            }

            foreach (var item in order.Items)
            {
                var product = _productRepo.GetById(item.ProductId)!;
                product.StockQuantity -= item.Quantity;
                _productRepo.Update(product);
            }

            order.Status = OrderStatus.Confirmed;
            _orderRepo.Add(order);
            _productRepo.SaveChanges();
            _orderRepo.SaveChanges();
        }

        public int ImportSupplierPriceList(string csvFilePath)
        {
            if (!File.Exists(csvFilePath))
                throw new FileNotFoundException("Файл прайс-листа не знайдено.", csvFilePath);

            var lines = File.ReadAllLines(csvFilePath, System.Text.Encoding.UTF8).Skip(1);
            int processedCount = 0;

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(';');
                if (parts.Length < 6) continue;

                string sku = parts[0].Trim();
                string name = parts[1].Trim();
                string category = parts[2].Trim();
                string rawPurchase = parts[3].Trim().Replace(',', '.');
                string rawSelling = parts[4].Trim().Replace(',', '.');

                if (!decimal.TryParse(rawPurchase, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal purchasePrice) ||
                    !decimal.TryParse(rawSelling, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal sellingPrice) ||
                    !int.TryParse(parts[5].Trim(), out int quantity))
                {
                    continue;
                }

                var existingProduct = _productRepo.GetAll().FirstOrDefault(p => p.Sku == sku);

                if (existingProduct != null)
                {
                    existingProduct.PurchasePrice = purchasePrice;
                    existingProduct.SellingPrice = sellingPrice;
                    existingProduct.StockQuantity += quantity;
                    _productRepo.Update(existingProduct);
                }
                else
                {
                    var newProduct = new Product
                    {
                        Sku = sku,
                        Name = name,
                        Category = category,
                        PurchasePrice = purchasePrice,
                        SellingPrice = sellingPrice,
                        StockQuantity = quantity,
                        MinStockLevel = 5
                    };
                    _productRepo.Add(newProduct);
                }

                processedCount++;
            }

            _productRepo.SaveChanges();
            return processedCount;
        }
    }
}
