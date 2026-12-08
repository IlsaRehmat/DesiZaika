using Font = System.Drawing.Font;
namespace DesiZaika
{
    partial class BillingForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblCustomer;
        private Label lblFoodItem;
        private Label lblQuantity;
        private Label lblSubtotal;
        private Label lblGST;
        private Label lblQST;
        private Label lblTotal;

        private TextBox txtCustomer;
        private TextBox txtSubtotal;
        private TextBox txtGST;
        private TextBox txtQST;
        private TextBox txtTotal;

        private ComboBox cmbFoodItems;
        private NumericUpDown nudQuantity;

        private DataGridView dgvOrderItems;

        private Button btnAddItem;
        private Button btnUpdateQuantity;
        private Button btnRemoveItem;
        private Button btnCalculate;
        private Button btnReceipt;
        private Button btnSave;

        private Panel headerPanel;
        private Label lblDescription;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblDescription = new Label();
            headerPanel = new Panel();

            lblCustomer = new Label();
            lblFoodItem = new Label();
            lblQuantity = new Label();
            lblSubtotal = new Label();
            lblGST = new Label();
            lblQST = new Label();
            lblTotal = new Label();

            txtCustomer = new TextBox();
            txtSubtotal = new TextBox();
            txtGST = new TextBox();
            txtQST = new TextBox();
            txtTotal = new TextBox();

            cmbFoodItems = new ComboBox();
            nudQuantity = new NumericUpDown();

            dgvOrderItems = new DataGridView();

            btnAddItem = new Button();
            btnUpdateQuantity = new Button();
            btnRemoveItem = new Button();
            btnCalculate = new Button();
            btnReceipt = new Button();
            btnSave = new Button();

            ((System.ComponentModel.ISupportInitialize)
                dgvOrderItems).BeginInit();

            ((System.ComponentModel.ISupportInitialize)
                nudQuantity).BeginInit();

            SuspendLayout();

            // Main form
            ClientSize = new Size(900, 650);
            Text = "Desi Zaika - Customer Orders";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(247, 245, 238);
            Font = new Font("Segoe UI", 10);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            // Header panel
            headerPanel.BackColor = Color.FromArgb(18, 62, 50);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 85;

            // Heading
            lblTitle.Text = "Customer Orders && Billing";
            lblTitle.Font = new Font("Georgia", 22);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(25, 10);

            // Subtitle
            lblDescription.Text =
                "Create customer orders, calculate bills and generate receipts.";

            lblDescription.ForeColor =
                Color.FromArgb(216, 183, 122);

            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(28, 52);

            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblDescription);

            // Customer name
            lblCustomer.Text = "Customer Name:";
            lblCustomer.Location = new Point(40, 105);
            lblCustomer.AutoSize = true;
            lblCustomer.ForeColor = Color.DarkGreen;

            txtCustomer.Location = new Point(180, 100);
            txtCustomer.Size = new Size(350, 27);
            txtCustomer.MaxLength = 100;
            txtCustomer.PlaceholderText = "Enter customer name";

            // Food selection
            lblFoodItem.Text = "Select Food Item:";
            lblFoodItem.Location = new Point(40, 145);
            lblFoodItem.AutoSize = true;
            lblFoodItem.ForeColor = Color.DarkGreen;

            cmbFoodItems.Location = new Point(40, 170);
            cmbFoodItems.Size = new Size(300, 30);
            cmbFoodItems.DropDownStyle =
                ComboBoxStyle.DropDownList;

            // Quantity
            lblQuantity.Text = "Quantity:";
            lblQuantity.Location = new Point(360, 145);
            lblQuantity.AutoSize = true;
            lblQuantity.ForeColor = Color.DarkGreen;

            nudQuantity.Location = new Point(360, 170);
            nudQuantity.Size = new Size(80, 30);
            nudQuantity.Minimum = 1;
            nudQuantity.Maximum = 100;
            nudQuantity.Value = 1;

            // Add item button
            btnAddItem.Text = "Add Item";
            btnAddItem.Location = new Point(455, 165);
            btnAddItem.Size = new Size(110, 38);
            btnAddItem.BackColor = Color.FromArgb(18, 62, 50);
            btnAddItem.ForeColor = Color.White;
            btnAddItem.FlatStyle = FlatStyle.Flat;
            btnAddItem.Cursor = Cursors.Hand;

            // Update quantity button
            btnUpdateQuantity.Name = "btnUpdateQuantity";
            btnUpdateQuantity.Text = "Update Quantity";
            btnUpdateQuantity.Location = new Point(575, 165);
            btnUpdateQuantity.Size = new Size(145, 38);
            btnUpdateQuantity.BackColor = Color.FromArgb(18, 62, 50);
            btnUpdateQuantity.ForeColor = Color.White;
            btnUpdateQuantity.FlatStyle = FlatStyle.Flat;
            btnUpdateQuantity.Cursor = Cursors.Hand;
            btnUpdateQuantity.Font = new Font("Segoe UI", 9F);

            // Remove item button
            btnRemoveItem.Text = "Remove Item";
            btnRemoveItem.Location = new Point(730, 165);
            btnRemoveItem.Size = new Size(120, 38);
            btnRemoveItem.BackColor = Color.FromArgb(150, 63, 55);
            btnRemoveItem.ForeColor = Color.White;
            btnRemoveItem.FlatStyle = FlatStyle.Flat;
            btnRemoveItem.Cursor = Cursors.Hand;

            // Order items table
            dgvOrderItems.Location = new Point(40, 220);
            dgvOrderItems.Size = new Size(810, 185);
            dgvOrderItems.BackgroundColor = Color.White;
            dgvOrderItems.AllowUserToAddRows = false;
            dgvOrderItems.AllowUserToDeleteRows = false;
            dgvOrderItems.ReadOnly = true;
            dgvOrderItems.MultiSelect = false;
            dgvOrderItems.RowHeadersVisible = false;

            dgvOrderItems.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvOrderItems.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvOrderItems.EnableHeadersVisualStyles = false;

            dgvOrderItems.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(18, 62, 50);

            dgvOrderItems.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvOrderItems.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(237, 241, 233);

            dgvOrderItems.ColumnHeadersHeight = 35;

            dgvOrderItems.Columns.Add("Item", "Food Item");
            dgvOrderItems.Columns.Add("Quantity", "Quantity");
            dgvOrderItems.Columns.Add("Price", "Unit Price");
            dgvOrderItems.Columns.Add("Amount", "Amount");

            dgvOrderItems.Columns["Item"].FillWeight = 160;
            dgvOrderItems.Columns["Quantity"].FillWeight = 70;

            dgvOrderItems.Columns["Price"]
                .DefaultCellStyle.Format = "F2";

            dgvOrderItems.Columns["Amount"]
                .DefaultCellStyle.Format = "F2";

            // Subtotal
            lblSubtotal.Text = "Subtotal ($):";
            lblSubtotal.Location = new Point(520, 425);
            lblSubtotal.AutoSize = true;

            txtSubtotal.Location = new Point(680, 420);
            txtSubtotal.Size = new Size(170, 27);
            txtSubtotal.ReadOnly = true;

            // GST
            lblGST.Text = "GST (5%):";
            lblGST.Location = new Point(520, 460);
            lblGST.AutoSize = true;

            txtGST.Location = new Point(680, 455);
            txtGST.Size = new Size(170, 27);
            txtGST.ReadOnly = true;

            // QST
            lblQST.Text = "QST (9.975%):";
            lblQST.Location = new Point(520, 495);
            lblQST.AutoSize = true;

            txtQST.Location = new Point(680, 490);
            txtQST.Size = new Size(170, 27);
            txtQST.ReadOnly = true;

            // Final total
            lblTotal.Text = "Final Total ($):";
            lblTotal.Location = new Point(520, 530);
            lblTotal.AutoSize = true;
            lblTotal.ForeColor = Color.DarkGreen;
            lblTotal.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            txtTotal.Location = new Point(680, 525);
            txtTotal.Size = new Size(170, 30);
            txtTotal.ReadOnly = true;
            txtTotal.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            // Calculate button
            btnCalculate.Text = "Calculate Bill";
            btnCalculate.Location = new Point(40, 460);
            btnCalculate.Size = new Size(135, 45);
            btnCalculate.BackColor = Color.FromArgb(18, 62, 50);
            btnCalculate.ForeColor = Color.White;
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.Cursor = Cursors.Hand;

            // Receipt button
            btnReceipt.Text = "Generate Receipt";
            btnReceipt.Font = new Font("Segoe UI", 9F);
            btnReceipt.Location = new Point(190, 460);
            btnReceipt.Size = new Size(135, 45);
            btnReceipt.BackColor = Color.FromArgb(18, 62, 50);
            btnReceipt.ForeColor = Color.White;
            btnReceipt.FlatStyle = FlatStyle.Flat;
            btnReceipt.Cursor = Cursors.Hand;

            // Save button
            btnSave.Text = "Save Order";
            btnSave.Location = new Point(340, 460);
            btnSave.Size = new Size(135, 45);
            btnSave.BackColor = Color.FromArgb(18, 62, 50);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Cursor = Cursors.Hand;

            // Add controls
            Controls.AddRange(new Control[]
            {
                headerPanel,
                lblCustomer,
                txtCustomer,
                lblFoodItem,
                cmbFoodItems,
                lblQuantity,
                nudQuantity,
                btnAddItem,
                btnUpdateQuantity,
                btnRemoveItem,
                dgvOrderItems,
                lblSubtotal,
                txtSubtotal,
                lblGST,
                txtGST,
                lblQST,
                txtQST,
                lblTotal,
                txtTotal,
                btnCalculate,
                btnReceipt,
                btnSave
            });

            ((System.ComponentModel.ISupportInitialize)
                dgvOrderItems).EndInit();

            ((System.ComponentModel.ISupportInitialize)
                nudQuantity).EndInit();

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
