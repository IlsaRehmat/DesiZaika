namespace DesiZaika
{
    partial class MenuManagementForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            headerPanel = new Panel();
            lblDescription = new Label();
            lblTitle = new Label();
            tlbl = new Label();
            txtSearch = new TextBox();
            cmbCategory = new ComboBox();
            btnSearch = new Button();
            lblCategory = new Label();
            dgvFoodMenu = new DataGridView();
            btnUpdate = new Button();
            btnAdd = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            btnClear = new Button();
            headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFoodMenu).BeginInit();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(18, 62, 50);
            headerPanel.Controls.Add(lblDescription);
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Font = new Font("Georgia", 28.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            headerPanel.ForeColor = Color.White;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1510, 184);
            headerPanel.TabIndex = 0;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.BackColor = Color.Transparent;
            lblDescription.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescription.ForeColor = Color.FromArgb(216, 183, 122);
            lblDescription.Location = new Point(25, 111);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(718, 40);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Manage your restaurant's dishes, categories and prices.";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Georgia", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(25, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(742, 72);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Food Menu Management";
            // 
            // tlbl
            // 
            tlbl.AutoSize = true;
            tlbl.BackColor = Color.Transparent;
            tlbl.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tlbl.ForeColor = Color.FromArgb(0, 64, 0);
            tlbl.Location = new Point(25, 222);
            tlbl.Name = "tlbl";
            tlbl.Size = new Size(246, 40);
            tlbl.TabIndex = 2;
            tlbl.Text = "Search food items";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(25, 268);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Enter dish name...";
            txtSearch.Size = new Size(742, 50);
            txtSearch.TabIndex = 3;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "All", "Starter", "Main Course", "Dessert", "Beverage" });
            cmbCategory.Location = new Point(870, 268);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(360, 53);
            cmbCategory.TabIndex = 5;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(18, 62, 50);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(1277, 268);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(209, 53);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.BackColor = Color.Transparent;
            lblCategory.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCategory.ForeColor = Color.FromArgb(0, 64, 0);
            lblCategory.Location = new Point(870, 222);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(133, 40);
            lblCategory.TabIndex = 8;
            lblCategory.Text = "Category";
            // 
            // dgvFoodMenu
            // 
            dgvFoodMenu.AllowUserToAddRows = false;
            dgvFoodMenu.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(237, 241, 233);
            dgvFoodMenu.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvFoodMenu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvFoodMenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFoodMenu.BackgroundColor = Color.White;
            dgvFoodMenu.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(18, 62, 50);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(18, 62, 50);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvFoodMenu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvFoodMenu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(18, 62, 50);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvFoodMenu.DefaultCellStyle = dataGridViewCellStyle3;
            dgvFoodMenu.EnableHeadersVisualStyles = false;
            dgvFoodMenu.Location = new Point(25, 344);
            dgvFoodMenu.MultiSelect = false;
            dgvFoodMenu.Name = "dgvFoodMenu";
            dgvFoodMenu.ReadOnly = true;
            dgvFoodMenu.RowHeadersWidth = 82;
            dgvFoodMenu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFoodMenu.Size = new Size(1461, 504);
            dgvFoodMenu.TabIndex = 9;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(18, 62, 50);
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(619, 864);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(278, 102);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Update Selected";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(18, 62, 50);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(321, 864);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(278, 102);
            btnAdd.TabIndex = 11;
            btnAdd.Text = "Add Food Item";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(150, 63, 55);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(913, 864);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(276, 102);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete Selected";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(82, 102, 91);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(1209, 864);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(277, 102);
            btnRefresh.TabIndex = 13;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(18, 62, 50);
            btnClear.Cursor = Cursors.Hand;
            btnClear.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(25, 864);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(278, 102);
            btnClear.TabIndex = 14;
            btnClear.Text = "Back";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // MenuManagementForm
            // 
            AutoScaleDimensions = new SizeF(16F, 40F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 245, 238);
            ClientSize = new Size(1510, 987);
            Controls.Add(btnClear);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(dgvFoodMenu);
            Controls.Add(lblCategory);
            Controls.Add(btnSearch);
            Controls.Add(cmbCategory);
            Controls.Add(txtSearch);
            Controls.Add(tlbl);
            Controls.Add(headerPanel);
            Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "MenuManagementForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Desi Zaika — Food Menu Management";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFoodMenu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel headerPanel;
        private Label lblTitle;
        private Label lblDescription;
        private Label tlbl;
        private TextBox txtSearch;
        private ComboBox cmbCategory;
        private Button btnSearch;
        private Label lblCategory;
        private DataGridView dgvFoodMenu;
        private Button btnUpdate;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnClear;
    }
}