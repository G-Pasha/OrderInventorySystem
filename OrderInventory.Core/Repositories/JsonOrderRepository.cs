using OrderInventory.Core.Interfaces;
using OrderInventory.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace OrderInventory.Core.Repositories
{
    public class JsonOrderRepository : IRepository<Order>
    {
        private readonly List<Order> _orders = new();
        private readonly string _filePath;

        public JsonOrderRepository(string filePath)
        {
            _filePath = filePath;
            if (!File.Exists(_filePath)) return;
            _orders = JsonSerializer.Deserialize<List<Order>>(File.ReadAllText(_filePath)) ?? new List<Order>();
        }

        public void Add(Order entity)
        {
            if(entity.Id == 0)
            {
                entity.Id = _orders.Count > 0 ? _orders.Max(o => o.Id) + 1 : 1;
            }
            if(string.IsNullOrEmpty(entity.OrderNumber))
            {
                entity.OrderNumber = $"ORD-{entity.Id:D4}";
            }
            _orders.Add(entity);
        }

        public List<Order> GetAll() => new(_orders);

        public Order? GetById(int id) => _orders.FirstOrDefault(o => o.Id == id);

        public void SaveChanges()
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(_orders, options);
            File.WriteAllText(_filePath, json);
        }

        public void Update(Order entity)
        {
            var existing = GetById(entity.Id)
                ?? throw new KeyNotFoundException($"Замовлення з Id {entity.Id} не знайдено.");

            existing.CustomerName = entity.CustomerName;
            existing.Status = entity.Status;
            existing.Items = entity.Items;
        }
    }
}
