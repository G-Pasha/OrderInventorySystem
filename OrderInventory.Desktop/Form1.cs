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
        private Order _currentOrder = new();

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

            dgvOrders.DataSource = null;
            dgvOrders.DataSource = _inventoryService.GetAllOrders();

            ConfigureGrids();
        }

        private void RefreshCartUI()
        {
            lstCurrentCart.Items.Clear();
            foreach (var item in _currentOrder.Items)
            {
                lstCurrentCart.Items.Add(
                    $"{item.ProductName} — {item.Quantity} шт. × {item.UnitPrice} грн = {item.TotalPrice} грн");
            }
            lblCartTotal.Text = $"Разом: {_currentOrder.TotalAmount} грн";
        }

        private void ConfigureGrids()
        {
            if (dgvProducts.Columns.Contains("Sku"))
            {
                dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                dgvProducts.Columns["Id"]!.Visible = false;
                dgvProducts.Columns["IsLowStock"]!.Visible = false;

                dgvProducts.Columns["Sku"]!.HeaderText = "Артикул";
                dgvProducts.Columns["Sku"]!.Width = 100;

                dgvProducts.Columns["Name"]!.HeaderText = "Назва товару";
                dgvProducts.Columns["Name"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                dgvProducts.Columns["Category"]!.HeaderText = "Категорія";
                dgvProducts.Columns["Category"]!.Width = 140;

                dgvProducts.Columns["PurchasePrice"]!.HeaderText = "Закупка, грн";
                dgvProducts.Columns["PurchasePrice"]!.Width = 95;

                dgvProducts.Columns["SellingPrice"]!.HeaderText = "Ціна, грн";
                dgvProducts.Columns["SellingPrice"]!.Width = 90;

                dgvProducts.Columns["StockQuantity"]!.HeaderText = "Залишок";
                dgvProducts.Columns["StockQuantity"]!.Width = 75;

                dgvProducts.Columns["MinStockLevel"]!.HeaderText = "Мін. поріг";
                dgvProducts.Columns["MinStockLevel"]!.Width = 80;
            }

            if (dgvOrders.Columns.Contains("OrderNumber"))
            {
                dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                dgvOrders.Columns["Id"]!.Visible = false;

                dgvOrders.Columns["OrderNumber"]!.HeaderText = "№ Замовлення";
                dgvOrders.Columns["OrderNumber"]!.Width = 110;

                dgvOrders.Columns["CustomerName"]!.HeaderText = "Клієнт";
                dgvOrders.Columns["CustomerName"]!.Width = 160;

                dgvOrders.Columns["CreatedAt"]!.HeaderText = "Дата";
                dgvOrders.Columns["CreatedAt"]!.Width = 120;

                dgvOrders.Columns["Status"]!.HeaderText = "Статус";
                dgvOrders.Columns["Status"]!.Width = 90;

                dgvOrders.Columns["TotalAmount"]!.HeaderText = "Сума, грн";
                dgvOrders.Columns["TotalAmount"]!.Width = 95;

                if (dgvOrders.Columns.Contains("ItemsSummary"))
                {
                    dgvOrders.Columns["ItemsSummary"]!.HeaderText = "Склад замовлення";
                    dgvOrders.Columns["ItemsSummary"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvOrders.Columns["ItemsSummary"]!.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                }

                dgvOrders.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            }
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

            try
            {
                File.WriteAllLines(dialog.FileName, lines, Encoding.UTF8);
                MessageBox.Show($"Заявку постачальнику сформовано ({lowStock.Count} позицій).", "Готово");
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Будь ласка, закрийте файл у Excel перед збереженням", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            if (_currentOrder.Items.Count == 0)
            {
                MessageBox.Show("Спочатку додайте хоча б один товар у кошик!", "Порожній кошик");
                return;
            }

            _currentOrder.CustomerName = string.IsNullOrWhiteSpace(txtCustomerName.Text)
                ? "Роздрібний клієнт"
                : txtCustomerName.Text.Trim();

            try
            {
                _inventoryService.ProcessOrder(_currentOrder);
                string createdNumber = _currentOrder.OrderNumber;

                // Очищаємо кошик під нове замовлення
                _currentOrder = new Order();
                RefreshCartUI();

                RefreshUI();
                MessageBox.Show($"Замовлення {createdNumber} успішно оформлено!", "Успіх");
            }
            catch (InsufficientStockException ex)
            {
                MessageBox.Show(ex.Message, "Недостатньо товару", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedItem is not Product selectedProduct) return;

            int qty = (int)numQuantity.Value;
            _currentOrder.AddItem(selectedProduct, qty);

            RefreshCartUI();
        }

        private void lstCurrentCart_DoubleClick(object sender, EventArgs e)
        {
            int index = lstCurrentCart.SelectedIndex;
            if (index < 0) return;

            _currentOrder.RemoveItemAt(index);
            RefreshCartUI();
        }
    }
}
