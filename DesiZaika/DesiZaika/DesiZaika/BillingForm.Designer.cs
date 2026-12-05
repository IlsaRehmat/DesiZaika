
namespace DesiZaika
{
    partial class BillingForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblGST;
        private System.Windows.Forms.Label lblQST;
        private System.Windows.Forms.Label lblTotal;

        private System.Windows.Forms.TextBox txtCustomer;
        private System.Windows.Forms.TextBox txtSubtotal;
        private System.Windows.Forms.TextBox txtGST;
        private System.Windows.Forms.TextBox txtQST;
        private System.Windows.Forms.TextBox txtTotal;

        private System.Windows.Forms.DataGridView dgvOrderItems;

        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnReceipt;
        private System.Windows.Forms.Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblCustomer = new Label();
            lblSubtotal = new Label();
            lblGST = new Label();
            lblQST = new Label();
            lblTotal = new Label();

            txtCustomer = new TextBox();
            txtSubtotal = new TextBox();
            txtGST = new TextBox();
            txtQST = new TextBox();
            txtTotal = new TextBox();

            dgvOrderItems = new DataGridView();

            btnCalculate = new Button();
            btnReceipt = new Button();
            btnSave = new Button();

            ((System.ComponentModel.ISupportInitialize)
                dgvOrderItems).BeginInit();

            SuspendLayout();

            // Main form
            ClientSize = new Size(900, 650);
            Text = "Desi Zaika - Billing System";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;

            // Heading
            lblTitle.Text = "DESI ZAIKA - BILLING SYSTEM";
            lblTitle.Font = new Font(
                "Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkGreen;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(215, 25);

            // Customer name
            lblCustomer.Text = "Customer Name:";
            lblCustomer.Location = new Point(40, 100);
            lblCustomer.AutoSize = true;

            txtCustomer.Location = new Point(180, 95);
            txtCustomer.Size = new Size(280, 27);

            // Order items table
            dgvOrderItems.Location = new Point(40, 150);
            dgvOrderItems.Size = new Size(810, 250);
            dgvOrderItems.BackgroundColor = Color.White;
            dgvOrderItems.AllowUserToAddRows = false;
            dgvOrderItems.RowHeadersVisible = false;
            dgvOrderItems.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvOrderItems.Columns.Add("Item", "Food Item");
            dgvOrderItems.Columns.Add("Quantity", "Quantity");
            dgvOrderItems.Columns.Add("Price", "Unit Price");
            dgvOrderItems.Columns.Add("Amount", "Amount");

            // Subtotal
            lblSubtotal.Text = "Subtotal:";
            lblSubtotal.Location = new Point(500, 425);
            lblSubtotal.AutoSize = true;

            txtSubtotal.Location = new Point(650, 420);
            txtSubtotal.ReadOnly = true;

            // GST
            lblGST.Text = "GST (5%):";
            lblGST.Location = new Point(500, 460);
            lblGST.AutoSize = true;

            txtGST.Location = new Point(650, 455);
            txtGST.ReadOnly = true;

            // QST
            lblQST.Text = "QST (9.975%):";
            lblQST.Location = new Point(500, 495);
            lblQST.AutoSize = true;

            txtQST.Location = new Point(650, 490);
            txtQST.ReadOnly = true;

            // Total
            lblTotal.Text = "Final Total:";
            lblTotal.Location = new Point(500, 530);
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);

            txtTotal.Location = new Point(650, 525);
            txtTotal.ReadOnly = true;
            txtTotal.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);

            // Calculate button
            btnCalculate.Text = "Calculate Bill";
            btnCalculate.Location = new Point(40, 460);
            btnCalculate.Size = new Size(135, 45);
            btnCalculate.BackColor = Color.DarkGreen;
            btnCalculate.ForeColor = Color.White;
            btnCalculate.UseVisualStyleBackColor = false;

            // Receipt button
            btnReceipt.Text = "Generate Receipt";
            btnReceipt.Location = new Point(190, 460);
            btnReceipt.Size = new Size(135, 45);

            // Save button
            btnSave.Text = "Save Order";
            btnSave.Location = new Point(340, 460);
            btnSave.Size = new Size(135, 45);

            // Add controls
            Controls.AddRange(new Control[]
            {
                lblTitle,
                lblCustomer,
                txtCustomer,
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

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
