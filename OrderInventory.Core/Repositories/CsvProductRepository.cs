using CsvHelper;
using OrderInventory.Core.Interfaces;
using OrderInventory.Core.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace OrderInventory.Core.Repositories
{
    public class CsvProductRepository : IRepository<Product>
    {
        private List<Product> _products = new();
        private string _filePath;

        public CsvProductRepository(string filePath)
        {
            _filePath = filePath;
            if (!File.Exists(_filePath)) return;
            var options = new CsvReaderOptions { Separator = ';'};
            using var reader = CsvReader.FromFile(_filePath, options);
            _products = reader.GetRecords<Product>().ToList();
        }

        public List<Product> GetAll()
        {
            return new List<Product>(_products);
        }

        public Product? GetById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public void Add(Product entity)
        {
            if (entity.Id == 0)
            {
                entity.Id = _products.Count > 0 ? _products.Max(p => p.Id) + 1 : 1;
            }

            _products.Add(entity);
        }

        public void Update(Product entity)
        {
            var existing = GetById(entity.Id);
            if(existing == null)
            {
                throw new KeyNotFoundException($"Товар з Id {entity.Id} не знайдено.");
            }

            existing.Sku = entity.Sku;
            existing.Name = entity.Name;
            existing.Category = entity.Category;
            existing.PurchasePrice = entity.PurchasePrice;
            existing.SellingPrice = entity.SellingPrice;
            existing.StockQuantity = entity.StockQuantity;
            existing.MinStockLevel = entity.MinStockLevel;
        }

        public void SaveChanges()
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var options = new CsvWriterOptions { Separator = ';' };
            using var writer = CsvWriter.ToFile(_filePath, options);
            writer.WriteRecords(_products);
        }
    }
}
