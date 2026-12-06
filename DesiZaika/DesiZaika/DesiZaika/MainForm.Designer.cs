namespace DesiZaika
{
    partial class MainForm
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
            mainMenuStrip = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            foodMenuToolStripMenuItem = new ToolStripMenuItem();
            viewFoodItemsToolStripMenuItem = new ToolStripMenuItem();
            updateFoodItemToolStripMenuItem = new ToolStripMenuItem();
            updateFoodItemToolStripMenuItem1 = new ToolStripMenuItem();
            deleteFoodItemToolStripMenuItem = new ToolStripMenuItem();
            scarchFoodItemsToolStripMenuItem = new ToolStripMenuItem();
            customerOrdersToolStripMenuItem = new ToolStripMenuItem();
            orderHistoryToolStripMenuItem = new ToolStripMenuItem();
            reportsToolStripMenuItem = new ToolStripMenuItem();
            lblRestaurantName = new Label();
            lblSubtitle = new Label();
            label1 = new Label();
            btnFoodMenu = new Button();
            btnCustomerOrders = new Button();
            btnOrderHistory = new Button();
            mainMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // mainMenuStrip
            // 
            mainMenuStrip.BackColor = Color.FromArgb(18, 62, 50);
            mainMenuStrip.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            mainMenuStrip.ImageScalingSize = new Size(32, 32);
            mainMenuStrip.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, foodMenuToolStripMenuItem, customerOrdersToolStripMenuItem, orderHistoryToolStripMenuItem, reportsToolStripMenuItem });
            mainMenuStrip.Location = new Point(0, 0);
            mainMenuStrip.Name = "mainMenuStrip";
            mainMenuStrip.RenderMode = ToolStripRenderMode.Professional;
            mainMenuStrip.Size = new Size(1445, 48);
            mainMenuStrip.TabIndex = 0;
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { exitToolStripMenuItem });
            fileToolStripMenuItem.ForeColor = Color.White;
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(80, 44);
            fileToolStripMenuItem.Text = "&File";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(359, 48);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // foodMenuToolStripMenuItem
            // 
            foodMenuToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { viewFoodItemsToolStripMenuItem, updateFoodItemToolStripMenuItem, updateFoodItemToolStripMenuItem1, deleteFoodItemToolStripMenuItem, scarchFoodItemsToolStripMenuItem });
            foodMenuToolStripMenuItem.ForeColor = Color.White;
            foodMenuToolStripMenuItem.Name = "foodMenuToolStripMenuItem";
            foodMenuToolStripMenuItem.Size = new Size(183, 44);
            foodMenuToolStripMenuItem.Text = "Food &Menu";
            // 
            // viewFoodItemsToolStripMenuItem
            // 
            viewFoodItemsToolStripMenuItem.Name = "viewFoodItemsToolStripMenuItem";
            viewFoodItemsToolStripMenuItem.Size = new Size(388, 48);
            viewFoodItemsToolStripMenuItem.Text = "View Food Items";
            viewFoodItemsToolStripMenuItem.Click += viewFoodItemsToolStripMenuItem_Click;
            // 
            // updateFoodItemToolStripMenuItem
            // 
            updateFoodItemToolStripMenuItem.Name = "updateFoodItemToolStripMenuItem";
            updateFoodItemToolStripMenuItem.Size = new Size(388, 48);
            updateFoodItemToolStripMenuItem.Text = "Add Food Item";
            // 
            // updateFoodItemToolStripMenuItem1
            // 
            updateFoodItemToolStripMenuItem1.Name = "updateFoodItemToolStripMenuItem1";
            updateFoodItemToolStripMenuItem1.Size = new Size(388, 48);
            updateFoodItemToolStripMenuItem1.Text = "Update Food Item";
            // 
            // deleteFoodItemToolStripMenuItem
            // 
            deleteFoodItemToolStripMenuItem.Name = "deleteFoodItemToolStripMenuItem";
            deleteFoodItemToolStripMenuItem.Size = new Size(388, 48);
            deleteFoodItemToolStripMenuItem.Text = "Delete Food Item";
            // 
            // scarchFoodItemsToolStripMenuItem
            // 
            scarchFoodItemsToolStripMenuItem.Name = "scarchFoodItemsToolStripMenuItem";
            scarchFoodItemsToolStripMenuItem.Size = new Size(388, 48);
            scarchFoodItemsToolStripMenuItem.Text = "Search Food Items";
            // 
            // customerOrdersToolStripMenuItem
            // 
            customerOrdersToolStripMenuItem.ForeColor = Color.White;
            customerOrdersToolStripMenuItem.Name = "customerOrdersToolStripMenuItem";
            customerOrdersToolStripMenuItem.Size = new Size(254, 44);
            customerOrdersToolStripMenuItem.Text = "&Customer Orders";
            customerOrdersToolStripMenuItem.Click += customerOrdersToolStripMenuItem_Click;
            // 
            // orderHistoryToolStripMenuItem
            // 
            orderHistoryToolStripMenuItem.ForeColor = Color.White;
            orderHistoryToolStripMenuItem.Name = "orderHistoryToolStripMenuItem";
            orderHistoryToolStripMenuItem.Size = new Size(210, 44);
            orderHistoryToolStripMenuItem.Text = "&Order History";
            orderHistoryToolStripMenuItem.Click += orderHistoryToolStripMenuItem_Click;
            // 
            // reportsToolStripMenuItem
            // 
            reportsToolStripMenuItem.ForeColor = Color.White;
            reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            reportsToolStripMenuItem.Size = new Size(134, 44);
            reportsToolStripMenuItem.Text = "&Reports";
            // 
            // lblRestaurantName
            // 
            lblRestaurantName.AutoSize = true;
            lblRestaurantName.BackColor = Color.Transparent;
            lblRestaurantName.Font = new Font("Georgia", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRestaurantName.ForeColor = Color.FromArgb(18, 62, 50);
            lblRestaurantName.Location = new Point(370, 184);
            lblRestaurantName.Name = "lblRestaurantName";
            lblRestaurantName.Size = new Size(658, 146);
            lblRestaurantName.TabIndex = 1;
            lblRestaurantName.Text = "Desi Zaika";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Georgia", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(154, 123, 67);
            lblSubtitle.Location = new Point(430, 364);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(552, 49);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Authentic Pakistani Cuisine";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(82, 102, 91);
            label1.Location = new Point(294, 465);
            label1.Name = "label1";
            label1.Size = new Size(822, 50);
            label1.TabIndex = 3;
            label1.Text = "Welcome to the Restaurant Management System";
            // 
            // btnFoodMenu
            // 
            btnFoodMenu.BackColor = Color.FromArgb(18, 62, 50);
            btnFoodMenu.Cursor = Cursors.Hand;
            btnFoodMenu.FlatStyle = FlatStyle.Flat;
            btnFoodMenu.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFoodMenu.ForeColor = Color.White;
            btnFoodMenu.Location = new Point(74, 653);
            btnFoodMenu.Name = "btnFoodMenu";
            btnFoodMenu.Size = new Size(370, 154);
            btnFoodMenu.TabIndex = 4;
            btnFoodMenu.Text = "Food Menu";
            btnFoodMenu.UseVisualStyleBackColor = false;
            btnFoodMenu.Click += btnFoodMenu_Click;
            // 
            // btnCustomerOrders
            // 
            btnCustomerOrders.BackColor = Color.FromArgb(18, 62, 50);
            btnCustomerOrders.Cursor = Cursors.Hand;
            btnCustomerOrders.FlatStyle = FlatStyle.Flat;
            btnCustomerOrders.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCustomerOrders.ForeColor = Color.White;
            btnCustomerOrders.Location = new Point(530, 653);
            btnCustomerOrders.Name = "btnCustomerOrders";
            btnCustomerOrders.Size = new Size(372, 154);
            btnCustomerOrders.TabIndex = 5;
            btnCustomerOrders.Text = "Customer Orders";
            btnCustomerOrders.UseVisualStyleBackColor = false;
            btnCustomerOrders.Click += btnCustomerOrders_Click;
            // 
            // btnOrderHistory
            // 
            btnOrderHistory.BackColor = Color.FromArgb(18, 62, 50);
            btnOrderHistory.Cursor = Cursors.Hand;
            btnOrderHistory.FlatStyle = FlatStyle.Flat;
            btnOrderHistory.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOrderHistory.ForeColor = Color.White;
            btnOrderHistory.Location = new Point(995, 653);
            btnOrderHistory.Name = "btnOrderHistory";
            btnOrderHistory.Size = new Size(376, 154);
            btnOrderHistory.TabIndex = 6;
            btnOrderHistory.Text = "Order History";
            btnOrderHistory.UseVisualStyleBackColor = false;
            btnOrderHistory.Click += btnOrderHistory_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(16F, 40F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 245, 238);
            ClientSize = new Size(1445, 838);
            Controls.Add(btnOrderHistory);
            Controls.Add(btnCustomerOrders);
            Controls.Add(btnFoodMenu);
            Controls.Add(label1);
            Controls.Add(lblSubtitle);
            Controls.Add(lblRestaurantName);
            Controls.Add(mainMenuStrip);
            Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MainMenuStrip = mainMenuStrip;
            Margin = new Padding(4);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Desi Zaika – Restaurant Management";
            mainMenuStrip.ResumeLayout(false);
            mainMenuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip mainMenuStrip;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem foodMenuToolStripMenuItem;
        private ToolStripMenuItem viewFoodItemsToolStripMenuItem;
        private ToolStripMenuItem updateFoodItemToolStripMenuItem;
        private ToolStripMenuItem customerOrdersToolStripMenuItem;
        private ToolStripMenuItem orderHistoryToolStripMenuItem;
        private ToolStripMenuItem reportsToolStripMenuItem;
        private ToolStripMenuItem updateFoodItemToolStripMenuItem1;
        private ToolStripMenuItem deleteFoodItemToolStripMenuItem;
        private ToolStripMenuItem scarchFoodItemsToolStripMenuItem;
        private Label lblRestaurantName;
        private Label lblSubtitle;
        private Label label1;
        private Button btnFoodMenu;
        private Button btnCustomerOrders;
        private Button btnOrderHistory;
        private ToolStripMenuItem exitToolStripMenuItem;
    }
}