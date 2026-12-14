using OrderInventory.Core.Exceptions;
using OrderInventory.Core.Models;
using OrderInventory.Core.Repositories;
using OrderInventory.Core.Services;
using System.Text;

namespace OrderInventory.Desktop
{
    public partial class Form1 : Form
    {
        private readonly InventoryService _inventoryService;

        public Form1()
        {
            InitializeComponent();

            // Дані зберігатимуться в папці Data поруч із .exe файлом
            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            var productRepo = new CsvProductRepository(Path.Combine(dataFolder, "products.csv"));
            var orderRepo = new JsonOrderRepository(Path.Combine(dataFolder, "orders.json"));

            _inventoryService = new InventoryService(productRepo, orderRepo);

            RefreshUI();
        }

        private void RefreshUI()
        {
            var products = chkLowStockOnly.Checked
                ? _inventoryService.GetLowStockProducts()
                : _inventoryService.GetAllProducts();

            dgvProducts.DataSource = null;
            dgvProducts.DataSource = products;

            // Підсвічуємо дефіцитні позиції світло-червоним
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (row.DataBoundItem is Product p && p.IsLowStock)
                {
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                }
            }

            // Оновлюємо список товарів у ComboBox та таблицю замовлень
            cmbProducts.DataSource = null;
            cmbProducts.DataSource = _inventoryService.GetAllProducts();
            cmbProducts.DisplayMember = "Name";
            cmbProducts.ValueMember = "Id";

            dgvProducts.DataSource = null;
            dgvProducts.DataSource = _inventoryService.GetAllOrders();
        }

        private void btnImportPrice_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog { Filter = "CSV файли (*.csv)|*.csv" };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                int count = _inventoryService.ImportSupplierPriceList(dialog.FileName);
                RefreshUI();
                MessageBox.Show($"Успішно оброблено позицій: {count}", "Імпорт завершено",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка імпорту: {ex.Message}", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkLowStockOnly_CheckedChanged(object sender, EventArgs e) => RefreshUI();

        private void btnExportSupplierOrder_Click(object sender, EventArgs e)
        {
            var lowStock = _inventoryService.GetLowStockProducts();
            if (lowStock.Count == 0)
            {
                MessageBox.Show("Дефіцитних товарів не знайдено!", "Інформація");
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "CSV файли (*.csv)|*.csv",
                FileName = $"supplier_order_{DateTime.Now:yyyyMMdd}.csv"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            var lines = new List<string> { "Sku;Name;CurrentStock;RecommendedOrderQty" };
            foreach (var p in lowStock)
            {
                int orderQty = (p.MinStockLevel * 2) - p.StockQuantity;
                lines.Add($"{p.Sku};{p.Name};{p.StockQuantity};{orderQty}");
            }

            File.WriteAllLines(dialog.FileName, lines, Encoding.UTF8);
            MessageBox.Show($"Заявку постачальнику сформовано ({lowStock.Count} позицій).", "Готово");
        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedItem is not Product selectedProduct) return;

            var order = new Order
            {
                CustomerName = string.IsNullOrWhiteSpace(txtCustomerName.Text)
                    ? "Роздрібний клієнт"
                    : txtCustomerName.Text.Trim()
            };

            try
            {
                order.AddItem(selectedProduct, (int)numQuantity.Value);
                _inventoryService.ProcessOrder(order);

                txtCustomerName.Clear();
                RefreshUI();
                MessageBox.Show($"Замовлення {order.OrderNumber} оформлено!", "Успіх");
            }
            catch (InsufficientStockException ex)
            {
                MessageBox.Show(ex.Message, "Недостатньо товару", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
