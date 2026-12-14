namespace OrderInventory.Desktop
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tableLayoutPanel1 = new TableLayoutPanel();
            dgvProducts = new DataGridView();
            panel1 = new Panel();
            btnExportSupplierOrder = new Button();
            btnImportPrice = new Button();
            chkLowStockOnly = new CheckBox();
            tabPage2 = new TabPage();
            dgvOrders = new DataGridView();
            panel2 = new Panel();
            txtCustomerName = new TextBox();
            btnCreateOrder = new Button();
            cmbProducts = new ComboBox();
            numQuantity = new NumericUpDown();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            panel1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 450);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(tableLayoutPanel1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(792, 422);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Склад та ціни";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(dgvProducts, 0, 1);
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 15.625F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 84.375F));
            tableLayoutPanel1.Size = new Size(786, 416);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.Location = new Point(3, 68);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.Size = new Size(780, 345);
            dgvProducts.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnExportSupplierOrder);
            panel1.Controls.Add(btnImportPrice);
            panel1.Controls.Add(chkLowStockOnly);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(780, 59);
            panel1.TabIndex = 4;
            // 
            // btnExportSupplierOrder
            // 
            btnExportSupplierOrder.Location = new Point(14, 14);
            btnExportSupplierOrder.Name = "btnExportSupplierOrder";
            btnExportSupplierOrder.Size = new Size(172, 34);
            btnExportSupplierOrder.TabIndex = 2;
            btnExportSupplierOrder.Text = "Заявка постачальнику (CSV)";
            btnExportSupplierOrder.UseVisualStyleBackColor = true;
            btnExportSupplierOrder.Click += btnExportSupplierOrder_Click;
            // 
            // btnImportPrice
            // 
            btnImportPrice.Location = new Point(326, 14);
            btnImportPrice.Name = "btnImportPrice";
            btnImportPrice.Size = new Size(159, 34);
            btnImportPrice.TabIndex = 0;
            btnImportPrice.Text = "Імпортувати ціни (CSV)";
            btnImportPrice.UseVisualStyleBackColor = true;
            btnImportPrice.Click += btnImportPrice_Click;
            // 
            // chkLowStockOnly
            // 
            chkLowStockOnly.AutoSize = true;
            chkLowStockOnly.Location = new Point(203, 23);
            chkLowStockOnly.Name = "chkLowStockOnly";
            chkLowStockOnly.Size = new Size(104, 19);
            chkLowStockOnly.TabIndex = 1;
            chkLowStockOnly.Text = "Лише дефіцит";
            chkLowStockOnly.UseVisualStyleBackColor = true;
            chkLowStockOnly.CheckedChanged += chkLowStockOnly_CheckedChanged;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dgvOrders);
            tabPage2.Controls.Add(panel2);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(792, 422);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Оформлення замовлення";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvOrders
            // 
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Dock = DockStyle.Fill;
            dgvOrders.Location = new Point(3, 61);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.Size = new Size(786, 358);
            dgvOrders.TabIndex = 5;
            // 
            // panel2
            // 
            panel2.Controls.Add(txtCustomerName);
            panel2.Controls.Add(btnCreateOrder);
            panel2.Controls.Add(cmbProducts);
            panel2.Controls.Add(numQuantity);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(786, 58);
            panel2.TabIndex = 4;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(14, 18);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.PlaceholderText = "Ім'я клієнта";
            txtCustomerName.Size = new Size(179, 23);
            txtCustomerName.TabIndex = 0;
            // 
            // btnCreateOrder
            // 
            btnCreateOrder.Location = new Point(538, 8);
            btnCreateOrder.Name = "btnCreateOrder";
            btnCreateOrder.Size = new Size(132, 42);
            btnCreateOrder.TabIndex = 3;
            btnCreateOrder.Text = "Оформити замовлення";
            btnCreateOrder.UseVisualStyleBackColor = true;
            btnCreateOrder.Click += btnCreateOrder_Click;
            // 
            // cmbProducts
            // 
            cmbProducts.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProducts.FormattingEnabled = true;
            cmbProducts.Location = new Point(225, 18);
            cmbProducts.Name = "cmbProducts";
            cmbProducts.Size = new Size(121, 23);
            cmbProducts.TabIndex = 1;
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(392, 18);
            numQuantity.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(120, 23);
            numQuantity.TabIndex = 2;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private CheckBox chkLowStockOnly;
        private Button btnImportPrice;
        private TabPage tabPage2;
        private Button btnExportSupplierOrder;
        private DataGridView dgvProducts;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private Panel panel2;
        private TextBox txtCustomerName;
        private Button btnCreateOrder;
        private ComboBox cmbProducts;
        private NumericUpDown numQuantity;
        private DataGridView dgvOrders;
    }
}
