using Microsoft.Data.SqlClient;
using System.Globalization;


namespace DesiZaika
{
    public partial class BillingForm : Form
    {

        public BillingForm()
        {
            InitializeComponent();


            Button btnHistory = new Button
            {
                Text = "View Order History",
                Name = "btnHistory",
                Location = new Point(40, 530),
                Size = new Size(180, 45),
                BackColor = Color.DarkGreen,
                ForeColor = Color.White,
                UseVisualStyleBackColor = false
            };

            btnHistory.Click += btnHistory_Click;
            Controls.Add(btnHistory);


            btnCalculate.Click += btnCalculate_Click;
            btnReceipt.Click += btnReceipt_Click;
            btnSave.Click += btnSave_Click;


            //test sample
            dgvOrderItems.Rows.Add("Chicken Biryani", 2, 14.99m);
            dgvOrderItems.Rows.Add("Mango Lassi", 1, 5.99m);

        }


        //Calculate total
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            decimal subtotal = 0m;

            foreach (DataGridViewRow row in dgvOrderItems.Rows)
            {
                if (row.IsNewRow)
                    continue;

                if (!decimal.TryParse(
                        Convert.ToString(row.Cells["Price"].Value),
                        out decimal price) ||
                    !int.TryParse(
                        Convert.ToString(row.Cells["Quantity"].Value),
                        out int quantity) ||
                    price < 0 || quantity <= 0)
                {
                    MessageBox.Show("Please enter valid prices and quantities.");
                    return;
                }

                decimal amount = price * quantity;
                row.Cells["Amount"].Value = amount.ToString("F2");

                subtotal += amount;
            }

            decimal gst = Math.Round(subtotal * 0.05m, 2);
            decimal qst = Math.Round(subtotal * 0.09975m, 2);
            decimal total = subtotal + gst + qst;

            txtSubtotal.Text = subtotal.ToString("F2");
            txtGST.Text = gst.ToString("F2");
            txtQST.Text = qst.ToString("F2");
            txtTotal.Text = total.ToString("F2");
        }


        //Generate receipt
        private void btnReceipt_Click(object sender, EventArgs e)
        {
            // Calculate the latest bill before generating a receipt
            btnCalculate_Click(sender, e);

            if (string.IsNullOrWhiteSpace(txtTotal.Text))
            {
                MessageBox.Show("Please calculate the bill first.");
                return;
            }

            string customerName = txtCustomer.Text.Trim();

            if (string.IsNullOrWhiteSpace(customerName))
            {
                customerName = "Walk-in Customer";
            }

            System.Text.StringBuilder receipt =
                new System.Text.StringBuilder();

            receipt.AppendLine("==================================");
            receipt.AppendLine("             DESI ZAIKA");
            receipt.AppendLine("       Pakistani Restaurant");
            receipt.AppendLine("==================================");
            receipt.AppendLine($"Date: {DateTime.Now:yyyy-MM-dd HH:mm}");
            receipt.AppendLine($"Customer: {customerName}");
            receipt.AppendLine("----------------------------------");

            foreach (DataGridViewRow row in dgvOrderItems.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string item = Convert.ToString(
                    row.Cells["Item"].Value) ?? "";

                string quantity = Convert.ToString(
                    row.Cells["Quantity"].Value) ?? "";

                string amount = Convert.ToString(
                    row.Cells["Amount"].Value) ?? "";

                receipt.AppendLine($"{item} x {quantity}");
                receipt.AppendLine($"    Amount: ${amount}");
            }

            receipt.AppendLine("----------------------------------");
            receipt.AppendLine($"Subtotal: ${txtSubtotal.Text}");
            receipt.AppendLine($"GST (5%): ${txtGST.Text}");
            receipt.AppendLine($"QST (9.975%): ${txtQST.Text}");
            receipt.AppendLine($"TOTAL: ${txtTotal.Text}");
            receipt.AppendLine("==================================");
            receipt.AppendLine("       Thank you for visiting!");
            receipt.AppendLine("==================================");

            // Display receipt in a separate window
            Form receiptForm = new Form
            {
                Text = "Desi Zaika - Customer Receipt",
                Size = new Size(480, 620),
                StartPosition = FormStartPosition.CenterParent
            };

            TextBox receiptBox = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 11),
                Text = receipt.ToString()
            };

            receiptForm.Controls.Add(receiptBox);
            receiptForm.ShowDialog(this);
        }

        //Save orders 
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Calculate the latest bill
            btnCalculate_Click(sender, e);

            // Check that we have a valid calculated bill
            if (!decimal.TryParse(
                txtSubtotal.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal subtotal))
            {
                MessageBox.Show("Please calculate a valid bill first.");
                return;
            }

            if (dgvOrderItems.Rows.Count == 0)
            {
                MessageBox.Show("There are no items to save.");
                return;
            }

            // Prepare and validate all order items before saving
            var items = new List<(string Name, int Quantity,
                                  decimal Price, decimal Amount)>();

            foreach (DataGridViewRow row in dgvOrderItems.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string name = Convert.ToString(
                    row.Cells["Item"].Value)?.Trim() ?? "";

                bool validQuantity = int.TryParse(
                    Convert.ToString(row.Cells["Quantity"].Value),
                    out int quantity);

                bool validPrice = decimal.TryParse(
                    Convert.ToString(row.Cells["Price"].Value),
                    out decimal price);

                if (string.IsNullOrWhiteSpace(name) ||
                    !validQuantity || quantity <= 0 ||
                    !validPrice || price < 0)
                {
                    MessageBox.Show("Please check the order items.");
                    return;
                }

                decimal amount = price * quantity;

                items.Add((name, quantity, price, amount));
            }

            if (items.Count == 0)
            {
                MessageBox.Show("There are no items to save.");
                return;
            }

            decimal gst = Math.Round(subtotal * 0.05m, 2);
            decimal qst = Math.Round(subtotal * 0.09975m, 2);
            decimal total = subtotal + gst + qst;

            string customerName = txtCustomer.Text.Trim();

            if (string.IsNullOrWhiteSpace(customerName))
                customerName = "Walk-in Customer";

            if (customerName.Length > 100 ||
                items.Any(item => item.Name.Length > 100))
            {
                MessageBox.Show("Customer or food item name is too long.");
                return;
            }

            string connectionString =
                @"Server=(localdb)\MSSQLLocalDB;" +
                "Database=DesiZaikaDB;" +
                "Integrated Security=True;" +
                "TrustServerCertificate=True;";

            try
            {
                using SqlConnection connection =
                    new SqlConnection(connectionString);

                connection.Open();

                using SqlTransaction transaction =
                    connection.BeginTransaction();

                try
                {
                    string orderSql = @"
                INSERT INTO Orders
                    (CustomerName, Subtotal, GST, QST, Total)
                OUTPUT INSERTED.OrderID
                VALUES
                    (@CustomerName, @Subtotal, @GST, @QST, @Total);";

                    using SqlCommand orderCommand =
                        new SqlCommand(orderSql, connection, transaction);

                    orderCommand.Parameters.AddWithValue(
                        "@CustomerName", customerName);
                    orderCommand.Parameters.AddWithValue(
                        "@Subtotal", subtotal);
                    orderCommand.Parameters.AddWithValue(
                        "@GST", gst);
                    orderCommand.Parameters.AddWithValue(
                        "@QST", qst);
                    orderCommand.Parameters.AddWithValue(
                        "@Total", total);

                    int orderId = Convert.ToInt32(
                        orderCommand.ExecuteScalar());

                    string itemSql = @"
                INSERT INTO OrderItems
                    (OrderID, ItemName, Quantity, UnitPrice, Amount)
                VALUES
                    (@OrderID, @ItemName, @Quantity,
                     @UnitPrice, @Amount);";

                    foreach (var item in items)
                    {
                        using SqlCommand itemCommand =
                            new SqlCommand(itemSql, connection, transaction);

                        itemCommand.Parameters.AddWithValue(
                            "@OrderID", orderId);
                        itemCommand.Parameters.AddWithValue(
                            "@ItemName", item.Name);
                        itemCommand.Parameters.AddWithValue(
                            "@Quantity", item.Quantity);
                        itemCommand.Parameters.AddWithValue(
                            "@UnitPrice", item.Price);
                        itemCommand.Parameters.AddWithValue(
                            "@Amount", item.Amount);

                        itemCommand.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    MessageBox.Show(
                        $"Order #{orderId} saved successfully!",
                        "Desi Zaika",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not save the order:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void btnHistory_Click(object? sender, EventArgs e)
        {
            using OrderHistoryForm historyForm = new OrderHistoryForm();
            historyForm.ShowDialog(this);
        }




    }
}
