
namespace DesiZaika
{
    partial class OrderHistoryForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private DataGridView dgvOrders;
        private DataGridView dgvItems;
        private Button btnRefresh;
        private Label lblOrders;
        private Label lblItems;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblOrders = new Label();
            lblItems = new Label();
            dgvOrders = new DataGridView();
            dgvItems = new DataGridView();
            btnRefresh = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();

            SuspendLayout();

            ClientSize = new Size(1000, 700);
            Text = "Desi Zaika - Order History";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;

            lblTitle.Text = "DESI ZAIKA - ORDER HISTORY";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkGreen;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(230, 20);

            lblOrders.Text = "Previous Orders";
            lblOrders.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblOrders.Location = new Point(30, 90);
            lblOrders.AutoSize = true;

            dgvOrders.Location = new Point(30, 125);
            dgvOrders.Size = new Size(940, 240);
            dgvOrders.ReadOnly = true;
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.MultiSelect = false;
            dgvOrders.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            lblItems.Text = "Items in Selected Order";
            lblItems.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblItems.Location = new Point(30, 390);
            lblItems.AutoSize = true;

            dgvItems.Location = new Point(30, 425);
            dgvItems.Size = new Size(940, 190);
            dgvItems.ReadOnly = true;
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            btnRefresh.Text = "Refresh Orders";
            btnRefresh.Location = new Point(800, 80);
            btnRefresh.Size = new Size(170, 35);
            btnRefresh.BackColor = Color.DarkGreen;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.UseVisualStyleBackColor = false;

            Controls.AddRange(new Control[]
            {
                lblTitle, lblOrders, lblItems,
                dgvOrders, dgvItems, btnRefresh
            });

            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
