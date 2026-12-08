
using Microsoft.Data.SqlClient;
using System.Globalization;

namespace DesiZaika
{
    /// <summary>
    /// Creates and updates customer orders, calculates totals
    /// and taxes, saves orders, and generates receipts.
    /// </summary>
    public partial class BillingForm : Form
    {
        public BillingForm()
        {
            InitializeComponent();

            Button btnHistory = new Button
            {
                Text = LanguageManager.Translate(
                    "View Order History",
                    "Historique",
                    "Ver historial",
                    "آرڈرز کا ریکارڈ دیکھیں"),

                Name = "btnHistory",
                Location = new Point(40, 530),
                Size = new Size(180, 45),
                BackColor = Color.FromArgb(18, 62, 50),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                ForeColor = Color.White,
                UseVisualStyleBackColor = false
            };

            btnHistory.Click += btnHistory_Click;
            Controls.Add(btnHistory);

            btnCalculate.Click += btnCalculate_Click;
            btnReceipt.Click += btnReceipt_Click;
            btnSave.Click += btnSave_Click;

            btnAddItem.Click += btnAddItem_Click;
            btnRemoveItem.Click += btnRemoveItem_Click;
            btnUpdateQuantity.Click += btnUpdateQuantity_Click;

            dgvOrderItems.CellClick += dgvOrderItems_CellClick;

            ApplyLanguage();
            LoadFoodItems();
        }

        private void ApplyLanguage()
        {
            Text = LanguageManager.Translate(
                "Desi Zaika - Customer Orders & Billing",
                "Desi Zaika - Commandes et facturation",
                "Desi Zaika - Pedidos y facturación",
                "دیسی ذائقہ - گاہکوں کے آرڈرز اور بل");

            lblTitle.Text = LanguageManager.Translate(
                "Customer Orders && Billing",
                "Commandes et facturation",
                "Pedidos y facturación",
                "گاہکوں کے آرڈرز اور بل");

            lblCustomer.Text = LanguageManager.Translate(
                "Customer Name:",
                "Nom du client :",
                "Cliente:",
                "گاہک کا نام:");

            lblSubtotal.Text = LanguageManager.Translate(
                "Subtotal ($):",
                "Sous-total ($) :",
                "Subtotal ($):",
                "ذیلی مجموعہ ($):");

            lblGST.Text = LanguageManager.Translate(
                "GST (5%):",
                "TPS (5 %) :",
                "GST (5%):",
                "جی ایس ٹی (5%):");

            lblQST.Text = LanguageManager.Translate(
                "QST (9.975%):",
                "TVQ (9,975 %) :",
                "QST (9.975%):",
                "کیو ایس ٹی (9.975%):");

            lblTotal.Text = LanguageManager.Translate(
                "Final Total ($):",
                "Total final ($) :",
                "Total final ($):",
                "کل رقم ($):");

            btnCalculate.Text = LanguageManager.Translate(
                "Calculate",
                "Calculer",
                "Calcular",
                "حساب کریں");

            btnReceipt.Text = LanguageManager.Translate(
                "Generate Receipt",
                "Créer le reçu",
                "Crear recibo",
                "رسید بنائیں");

            btnSave.Text = LanguageManager.Translate(
                "Save Order",
                "Enregistrer",
                "Guardar pedido",
                "آرڈر محفوظ کریں");

            btnAddItem.Text = LanguageManager.Translate(
                "Add Item",
                "Ajouter",
                "Agregar",
                "شامل کریں");

            btnUpdateQuantity.Text = LanguageManager.Translate(
                "Update Quantity",
                "Modifier quantité",
                "Cambiar cantidad",
                "تعداد تبدیل کریں");

            btnRemoveItem.Text = LanguageManager.Translate(
                "Remove Item",
                "Retirer",
                "Quitar",
                "ہٹا دیں");

            dgvOrderItems.Columns["Item"].HeaderText =
                LanguageManager.Translate(
                    "Item", "Plat", "Plato", "کھانا");

            dgvOrderItems.Columns["Quantity"].HeaderText =
                LanguageManager.Translate(
                    "Quantity", "Quantité", "Cantidad", "تعداد");

            dgvOrderItems.Columns["Price"].HeaderText =
                LanguageManager.Translate(
                    "Price", "Prix", "Precio", "قیمت");

            dgvOrderItems.Columns["Amount"].HeaderText =
                LanguageManager.Translate(
                    "Amount", "Montant", "Importe", "رقم");

            lblDescription.Text = LanguageManager.Translate(
                "Create customer orders, calculate bills and generate receipts.",
                "Créez des commandes, calculez les factures et générez des reçus.",
                "Cree pedidos, calcule cuentas y genere recibos.",
                "گاہکوں کے آرڈرز بنائیں، بل کا حساب کریں اور رسید بنائیں۔");

            txtCustomer.PlaceholderText = LanguageManager.Translate(
                "Enter customer name",
                "Entrez le nom du client",
                "Introduzca el nombre del cliente",
                "گاہک کا نام درج کریں");

            lblFoodItem.Text = LanguageManager.Translate(
                "Select Food Item:",
                "Choisir un plat :",
                "Seleccionar plato:",
                "کھانا منتخب کریں:");

            lblQuantity.Text = LanguageManager.Translate(
                "Quantity:",
                "Quantité :",
                "Cantidad:",
                "تعداد:");

            // Adjust text direction for Urdu
            bool isUrdu = LanguageManager.CurrentLanguage == "ur";

            RightToLeft direction = isUrdu
                ? RightToLeft.Yes
                : RightToLeft.No;

            lblTitle.RightToLeft = direction;
            lblDescription.RightToLeft = direction;
            lblCustomer.RightToLeft = direction;
            lblFoodItem.RightToLeft = direction;
            lblQuantity.RightToLeft = direction;
            lblSubtotal.RightToLeft = direction;
            lblGST.RightToLeft = direction;
            lblQST.RightToLeft = direction;
            lblTotal.RightToLeft = direction;

            txtCustomer.RightToLeft = direction;
            cmbFoodItems.RightToLeft = direction;

            btnCalculate.RightToLeft = direction;
            btnReceipt.RightToLeft = direction;
            btnSave.RightToLeft = direction;
            btnAddItem.RightToLeft = direction;
            btnUpdateQuantity.RightToLeft = direction;
            btnRemoveItem.RightToLeft = direction;

            if (Controls["btnHistory"] is Button historyButton)
                historyButton.RightToLeft = direction;
        }

        private void LoadFoodItems()
        {
            try
            {
                FoodItemRepository repository =
                    new FoodItemRepository();

                List<FoodItem> foodItems =
                    repository.GetAllFoodItems();

                cmbFoodItems.DataSource = foodItems;
                cmbFoodItems.DisplayMember = "Name";
                cmbFoodItems.ValueMember = "Id";
                cmbFoodItems.SelectedIndex = -1;

                btnAddItem.Enabled = foodItems.Count > 0;
            }
            catch (Exception ex)
            {
                btnAddItem.Enabled = false;

                MessageBox.Show(
                    LanguageManager.Translate(
                        "Could not load the food menu:\n",
                        "Impossible de charger le menu :\n",
                        "No se pudo cargar el menú:\n",
                        "کھانوں کا مینو لوڈ نہیں ہو سکا:\n") + ex.Message,

                    LanguageManager.Translate(
                        "Database Error",
                        "Erreur de base de données",
                        "Error de base de datos",
                        "ڈیٹا بیس کی خرابی"),

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Add a food item to the customer order
        private void btnAddItem_Click(object? sender, EventArgs e)
        {
            if (!btnSave.Enabled)
                return;

            if (cmbFoodItems.SelectedItem is not FoodItem selectedFood)
            {
                MessageBox.Show(LanguageManager.Translate(
                    "Please select a food item.",
                    "Veuillez sélectionner un plat.",
                    "Seleccione un plato.",
                    "براہ کرم ایک کھانا منتخب کریں۔"));

                return;
            }

            int quantity = (int)nudQuantity.Value;
            decimal price = selectedFood.Price;
            decimal amount = quantity * price;

            dgvOrderItems.Rows.Add(
                selectedFood.Name,
                quantity,
                price,
                amount);

            btnCalculate_Click(this, EventArgs.Empty);

            cmbFoodItems.SelectedIndex = -1;
            nudQuantity.Value = 1;
        }

        // Display the selected item's current quantity
        private void dgvOrderItems_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (!btnSave.Enabled || e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvOrderItems.Rows[e.RowIndex];

            if (row.IsNewRow)
                return;

            if (int.TryParse(
                Convert.ToString(row.Cells["Quantity"].Value),
                out int quantity))
            {
                if (quantity >= nudQuantity.Minimum &&
                    quantity <= nudQuantity.Maximum)
                {
                    nudQuantity.Value = quantity;
                }
            }
        }

        // Update the quantity of an existing order item
        private void btnUpdateQuantity_Click(
            object? sender, EventArgs e)
        {
            if (!btnSave.Enabled)
                return;

            if (dgvOrderItems.SelectedRows.Count == 0)
            {
                MessageBox.Show(LanguageManager.Translate(
                    "Please select an item to update.",
                    "Veuillez sélectionner un article à modifier.",
                    "Seleccione un artículo para modificar.",
                    "براہ کرم تبدیل کرنے کے لیے ایک کھانا منتخب کریں۔"));

                return;
            }

            DataGridViewRow selectedRow =
                dgvOrderItems.SelectedRows[0];

            int newQuantity = (int)nudQuantity.Value;

            if (newQuantity < 1 || newQuantity > 100)
            {
                MessageBox.Show(LanguageManager.Translate(
                    "Please enter a quantity between 1 and 100.",
                    "Veuillez entrer une quantité entre 1 et 100.",
                    "Introduzca una cantidad entre 1 y 100.",
                    "براہ کرم 1 سے 100 کے درمیان تعداد درج کریں۔"));

                return;
            }

            if (!decimal.TryParse(
                Convert.ToString(selectedRow.Cells["Price"].Value),
                out decimal price) || price < 0)
            {
                MessageBox.Show(LanguageManager.Translate(
                    "Invalid item price.",
                    "Prix du plat invalide.",
                    "Precio del plato no válido.",
                    "کھانے کی قیمت درست نہیں ہے۔"));

                return;
            }

            decimal newAmount = newQuantity * price;

            selectedRow.Cells["Quantity"].Value = newQuantity;
            selectedRow.Cells["Amount"].Value = newAmount;

            // Recalculate subtotal, taxes and final total
            btnCalculate_Click(this, EventArgs.Empty);
        }

        // Remove an item from the customer order
        private void btnRemoveItem_Click(object? sender, EventArgs e)
        {
            if (!btnSave.Enabled)
                return;

            if (dgvOrderItems.SelectedRows.Count == 0)
            {
                MessageBox.Show(LanguageManager.Translate(
                    "Please select an item to remove.",
                    "Veuillez sélectionner un article à retirer.",
                    "Seleccione un artículo para quitar.",
                    "براہ کرم ہٹانے کے لیے ایک کھانا منتخب کریں۔"));

                return;
            }

            dgvOrderItems.Rows.Remove(
                dgvOrderItems.SelectedRows[0]);

            btnCalculate_Click(this, EventArgs.Empty);

            nudQuantity.Value = 1;
        }

        // Calculate subtotal, taxes and final total
        private void btnCalculate_Click(object? sender, EventArgs e)
        {
            txtSubtotal.Clear();
            txtGST.Clear();
            txtQST.Clear();
            txtTotal.Clear();

            if (!dgvOrderItems.Rows.Cast<DataGridViewRow>()
                .Any(row => !row.IsNewRow))
            {
                return;
            }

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
                    MessageBox.Show(LanguageManager.Translate(
                        "Please enter valid prices and quantities.",
                        "Veuillez entrer des prix et quantités valides.",
                        "Introduzca precios y cantidades válidos.",
                        "براہ کرم درست قیمت اور تعداد درج کریں۔"));

                    return;
                }

                decimal amount = price * quantity;

                row.Cells["Amount"].Value =
                    amount.ToString("F2");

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

        // Generate receipt
        private void btnReceipt_Click(object? sender, EventArgs e)
        {
            btnCalculate_Click(sender, e);

            if (string.IsNullOrWhiteSpace(txtTotal.Text))
            {
                MessageBox.Show(LanguageManager.Translate(
                    "Please calculate the bill first.",
                    "Veuillez calculer la facture.",
                    "Calcule primero la cuenta.",
                    "براہ کرم پہلے بل کا حساب کریں۔"));

                return;
            }

            string customerName = txtCustomer.Text.Trim();

            if (string.IsNullOrWhiteSpace(customerName))
            {
                customerName = LanguageManager.Translate(
                    "Walk-in Customer",
                    "Client de passage",
                    "Cliente sin reserva",
                    "عام گاہک");
            }

            System.Text.StringBuilder receipt =
                new System.Text.StringBuilder();

            receipt.AppendLine("==================================");

            receipt.AppendLine(LanguageManager.Translate(
                "             DESI ZAIKA",
                "             DESI ZAIKA",
                "             DESI ZAIKA",
                "دیسی ذائقہ"));

            receipt.AppendLine(LanguageManager.Translate(
                "       Pakistani Restaurant",
                "       Restaurant pakistanais",
                "       Restaurante pakistaní",
                "پاکستانی ریستوران"));

            receipt.AppendLine("==================================");

            receipt.AppendLine(
                $"{LanguageManager.Translate("Date", "Date", "Fecha", "تاریخ")}: {DateTime.Now:yyyy-MM-dd HH:mm}");

            receipt.AppendLine(
                $"{LanguageManager.Translate("Customer", "Client", "Cliente", "گاہک")}: {customerName}");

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

                receipt.AppendLine(
                    $"    {LanguageManager.Translate("Amount", "Montant", "Importe", "رقم")}: ${amount}");
            }

            receipt.AppendLine("----------------------------------");

            receipt.AppendLine(
                $"{LanguageManager.Translate("Subtotal", "Sous-total", "Subtotal", "ذیلی مجموعہ")}: ${txtSubtotal.Text}");

            receipt.AppendLine(
                $"{LanguageManager.Translate("GST (5%)", "TPS (5 %)", "GST (5%)", "جی ایس ٹی (5%)")}: ${txtGST.Text}");

            receipt.AppendLine(
                $"{LanguageManager.Translate("QST (9.975%)", "TVQ (9,975 %)", "QST (9.975%)", "کیو ایس ٹی (9.975%)")}: ${txtQST.Text}");

            receipt.AppendLine(
                $"{LanguageManager.Translate("TOTAL", "TOTAL", "TOTAL", "کل رقم")}: ${txtTotal.Text}");

            receipt.AppendLine("==================================");

            receipt.AppendLine(LanguageManager.Translate(
                "       Thank you for visiting!",
                "       Merci de votre visite !",
                "       ¡Gracias por su visita!",
                "تشریف لانے کا شکریہ!"));

            receipt.AppendLine("==================================");

            bool isUrdu = LanguageManager.CurrentLanguage == "ur";

            // Display receipt in a separate window
            using Form receiptForm = new Form
            {
                Text = LanguageManager.Translate(
                    "Desi Zaika - Customer Receipt",
                    "Desi Zaika - Reçu client",
                    "Desi Zaika - Recibo del cliente",
                    "دیسی ذائقہ - گاہک کی رسید"),

                Size = new Size(480, 620),
                StartPosition = FormStartPosition.CenterParent
            };

            TextBox receiptBox = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,

                Font = isUrdu
                    ? new Font("Segoe UI", 12)
                    : new Font("Consolas", 11),

                RightToLeft = isUrdu
                    ? RightToLeft.Yes
                    : RightToLeft.No,

                TextAlign = isUrdu
                    ? HorizontalAlignment.Right
                    : HorizontalAlignment.Left,

                Text = receipt.ToString()
            };

            receiptForm.Controls.Add(receiptBox);
            receiptForm.ShowDialog(this);
        }

        // Save customer orders
        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (!btnSave.Enabled)
                return;

            btnCalculate_Click(sender, e);

            if (!decimal.TryParse(
                txtSubtotal.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal subtotal))
            {
                MessageBox.Show(LanguageManager.Translate(
                    "Please calculate a valid bill first.",
                    "Veuillez calculer une facture valide.",
                    "Calcule primero una cuenta válida.",
                    "براہ کرم پہلے درست بل کا حساب کریں۔"));

                return;
            }

            if (dgvOrderItems.Rows.Count == 0)
            {
                MessageBox.Show(LanguageManager.Translate(
                    "There are no items to save.",
                    "Aucun article à enregistrer.",
                    "No hay artículos para guardar.",
                    "محفوظ کرنے کے لیے کوئی کھانا موجود نہیں ہے۔"));

                return;
            }

            // Prepare and validate order items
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
                    MessageBox.Show(LanguageManager.Translate(
                        "Please check the order items.",
                        "Veuillez vérifier les articles de la commande.",
                        "Revise los artículos del pedido.",
                        "براہ کرم آرڈر میں شامل کھانوں کو چیک کریں۔"));

                    return;
                }

                decimal amount = price * quantity;

                items.Add((name, quantity, price, amount));
            }

            if (items.Count == 0)
            {
                MessageBox.Show(LanguageManager.Translate(
                    "There are no items to save.",
                    "Aucun article à enregistrer.",
                    "No hay artículos para guardar.",
                    "محفوظ کرنے کے لیے کوئی کھانا موجود نہیں ہے۔"));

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
                MessageBox.Show(LanguageManager.Translate(
                    "Customer or food item name is too long.",
                    "Le nom du client ou du plat est trop long.",
                    "El nombre del cliente o del plato es demasiado largo.",
                    "گاہک یا کھانے کا نام بہت لمبا ہے۔"));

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

                int orderId;

                try
                {
                    string orderSql = @"
                    INSERT INTO Orders
                        (CustomerName, Subtotal, GST, QST, Total)
                    OUTPUT INSERTED.OrderID
                    VALUES
                        (@CustomerName, @Subtotal, @GST, @QST, @Total);";

                    using SqlCommand orderCommand =
                        new SqlCommand(
                            orderSql, connection, transaction);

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

                    orderId = Convert.ToInt32(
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
                            new SqlCommand(
                                itemSql, connection, transaction);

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

                    // Commit the completed transaction
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }

                // Prevent changes after saving
                dgvOrderItems.ReadOnly = true;
                dgvOrderItems.AllowUserToAddRows = false;
                dgvOrderItems.AllowUserToDeleteRows = false;

                btnSave.Enabled = false;
                btnAddItem.Enabled = false;
                btnUpdateQuantity.Enabled = false;
                btnRemoveItem.Enabled = false;

                txtCustomer.ReadOnly = true;
                cmbFoodItems.Enabled = false;
                nudQuantity.Enabled = false;

                MessageBox.Show(
                    LanguageManager.Translate(
                        $"Order #{orderId} saved successfully!",
                        $"Commande #{orderId} enregistrée !",
                        $"¡Pedido #{orderId} guardado correctamente!",
                        $"آرڈر نمبر {orderId} کامیابی سے محفوظ ہو گیا!"),

                    "Desi Zaika",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    LanguageManager.Translate(
                        "Could not save the order:\n",
                        "Impossible d’enregistrer la commande :\n",
                        "No se pudo guardar el pedido:\n",
                        "آرڈر محفوظ نہیں ہو سکا:\n") + ex.Message,

                    LanguageManager.Translate(
                        "Database Error",
                        "Erreur de base de données",
                        "Error de base de datos",
                        "ڈیٹا بیس کی خرابی"),

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Open order history
        private void btnHistory_Click(object? sender, EventArgs e)
        {
            using OrderHistoryForm historyForm =
                new OrderHistoryForm();

            historyForm.ShowDialog(this);
        }
    }
}
