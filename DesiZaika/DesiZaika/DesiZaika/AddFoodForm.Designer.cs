namespace DesiZaika
{
    partial class AddFoodForm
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
            headerPanel = new Panel();
            lblDescription = new Label();
            lblTitle = new Label();
            txtName = new TextBox();
            tlbl = new Label();
            label1 = new Label();
            label2 = new Label();
            txtDescription = new TextBox();
            label3 = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            cmbCategory = new ComboBox();
            nudPrice = new NumericUpDown();
            headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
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
            headerPanel.Size = new Size(854, 170);
            headerPanel.TabIndex = 1;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.BackColor = Color.Transparent;
            lblDescription.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescription.ForeColor = Color.FromArgb(216, 183, 122);
            lblDescription.Location = new Point(25, 107);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(521, 40);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Add a new dish to your resturant menu.";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Georgia", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(25, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(456, 72);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add Food Item";
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtName.Location = new Point(53, 239);
            txtName.Multiline = true;
            txtName.Name = "txtName";
            txtName.PlaceholderText = "e.g. Chicken Biryani";
            txtName.Size = new Size(742, 51);
            txtName.TabIndex = 5;
            // 
            // tlbl
            // 
            tlbl.AutoSize = true;
            tlbl.BackColor = Color.Transparent;
            tlbl.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tlbl.ForeColor = Color.FromArgb(0, 64, 0);
            tlbl.Location = new Point(53, 193);
            tlbl.Name = "tlbl";
            tlbl.Size = new Size(167, 40);
            tlbl.TabIndex = 4;
            tlbl.Text = "Food Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 64, 0);
            label1.Location = new Point(53, 329);
            label1.Name = "label1";
            label1.Size = new Size(133, 40);
            label1.TabIndex = 6;
            label1.Text = "Category";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 64, 0);
            label2.Location = new Point(53, 449);
            label2.Name = "label2";
            label2.Size = new Size(120, 40);
            label2.TabIndex = 8;
            label2.Text = "Price ($)";
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDescription.Location = new Point(53, 616);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.PlaceholderText = "Enter a description off the dish...";
            txtDescription.Size = new Size(742, 57);
            txtDescription.TabIndex = 11;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 64, 0);
            label3.Location = new Point(53, 573);
            label3.Name = "label3";
            label3.Size = new Size(161, 40);
            label3.TabIndex = 10;
            label3.Text = "Description";
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(18, 62, 50);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(561, 783);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(234, 73);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save Food Item";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click_1;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(18, 62, 50);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(303, 783);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(231, 73);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click_1;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "Starter", "Main Course", "Dessert", "Beverage" });
            cmbCategory.Location = new Point(53, 372);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(742, 53);
            cmbCategory.TabIndex = 14;
            // 
            // nudPrice
            // 
            nudPrice.DecimalPlaces = 2;
            nudPrice.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudPrice.Increment = new decimal(new int[] { 50, 0, 0, 131072 });
            nudPrice.Location = new Point(53, 492);
            nudPrice.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(732, 50);
            nudPrice.TabIndex = 15;
            nudPrice.ThousandsSeparator = true;
            // 
            // AddFoodForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 245, 238);
            ClientSize = new Size(854, 894);
            Controls.Add(nudPrice);
            Controls.Add(cmbCategory);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtDescription);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtName);
            Controls.Add(tlbl);
            Controls.Add(headerPanel);
            Name = "AddFoodForm";
            Text = "Desi Zaika — Add Food Item";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel headerPanel;
        private Label lblDescription;
        private Label lblTitle;
        private TextBox txtName;
        private Label tlbl;
        private Label label1;
        private Label label2;
        private TextBox txtDescription;
        private Label label3;
        private Button btnSave;
        private Button btnCancel;
        private ComboBox cmbCategory;
        private NumericUpDown nudPrice;
    }
}