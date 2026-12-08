
using System;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace DesiZaika
{
    /// <summary>
    /// Loads and displays saved customer orders and the items in a selected order.
    /// </summary>
    public partial class OrderHistoryForm : Form
    {
        public OrderHistoryForm()
        {
            InitializeComponent();

            ApplyLanguage();

            dgvOrders.SelectionChanged += dgvOrders_SelectionChanged;
            btnRefresh.Click += btnRefresh_Click;

            LoadOrders();
        }

        private void ApplyLanguage()
        {
            Text = LanguageManager.Translate(
                "Desi Zaika - Order History",
                "Desi Zaika - Historique des commandes",
                "Desi Zaika - Historial de pedidos",
                "دیسی ذائقہ - آرڈرز کا ریکارڈ");

            lblTitle.Text = LanguageManager.Translate(
                "DESI ZAIKA - ORDER HISTORY",
                "DESI ZAIKA - HISTORIQUE DES COMMANDES",
                "DESI ZAIKA - HISTORIAL DE PEDIDOS",
                "دیسی ذائقہ - آرڈرز کا ریکارڈ");

            lblOrders.Text = LanguageManager.Translate(
                "Previous Orders",
                "Commandes précédentes",
                "Pedidos anteriores",
                "پچھلے آرڈرز");

            lblItems.Text = LanguageManager.Translate(
                "Items in Selected Order",
                "Articles de la commande sélectionnée",
                "Artículos del pedido seleccionado",
                "منتخب آرڈر میں شامل کھانے");

            btnRefresh.Text = LanguageManager.Translate(
                "Refresh Orders",
                "Actualiser",
                "Actualizar",
                "آرڈرز تازہ کریں");

            // Adjust text direction for Urdu.
            bool isUrdu = LanguageManager.CurrentLanguage == "ur";

            RightToLeft direction = isUrdu
                ? RightToLeft.Yes
                : RightToLeft.No;

            lblTitle.RightToLeft = direction;
            lblOrders.RightToLeft = direction;
            lblItems.RightToLeft = direction;
            btnRefresh.RightToLeft = direction;

            lblTitle.Left =
                (ClientSize.Width - lblTitle.Width) / 2;
        }

        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;" +
            "Database=DesiZaikaDB;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";

        private void LoadOrders()
        {
            try
            {
                using SqlConnection connection =
                    new SqlConnection(connectionString);

                connection.Open();

                string query = @"
                    SELECT
                        OrderID,
                        CustomerName,
                        OrderDate,
                        Subtotal,
                        GST,
                        QST,
                        Total
                    FROM Orders
                    ORDER BY OrderDate DESC, OrderID DESC;";

                using SqlDataAdapter adapter =
                    new SqlDataAdapter(query, connection);

                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvOrders.DataSource = table;

                dgvOrders.Columns["OrderID"]!.HeaderText =
                    LanguageManager.Translate(
                        "Order #",
                        "Commande #",
                        "Pedido #",
                        "آرڈر نمبر");

                dgvOrders.Columns["CustomerName"]!.HeaderText =
                    LanguageManager.Translate(
                        "Customer",
                        "Client",
                        "Cliente",
                        "گاہک");

                dgvOrders.Columns["OrderDate"]!.HeaderText =
                    LanguageManager.Translate(
                        "Date",
                        "Date",
                        "Fecha",
                        "تاریخ");

                dgvOrders.Columns["Subtotal"]!.HeaderText =
                    LanguageManager.Translate(
                        "Subtotal",
                        "Sous-total",
                        "Subtotal",
                        "ذیلی مجموعہ");

                dgvOrders.Columns["GST"]!.HeaderText =
                    LanguageManager.Translate(
                        "GST",
                        "TPS",
                        "GST",
                        "جی ایس ٹی");

                dgvOrders.Columns["QST"]!.HeaderText =
                    LanguageManager.Translate(
                        "QST",
                        "TVQ",
                        "QST",
                        "کیو ایس ٹی");

                dgvOrders.Columns["Total"]!.HeaderText =
                    LanguageManager.Translate(
                        "Total ($)",
                        "Total ($)",
                        "Total ($)",
                        "کل رقم ($)");

                dgvOrders.ClearSelection();
                dgvItems.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    LanguageManager.Translate(
                        "Could not load orders:\n",
                        "Impossible de charger les commandes :\n",
                        "No se pudieron cargar los pedidos:\n",
                        "آرڈرز لوڈ نہیں ہو سکے:\n") + ex.Message,

                    LanguageManager.Translate(
                        "Database Error",
                        "Erreur de base de données",
                        "Error de base de datos",
                        "ڈیٹا بیس کی خرابی"),

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadOrderItems(int orderId)
        {
            try
            {
                using SqlConnection connection =
                    new SqlConnection(connectionString);

                connection.Open();

                string query = @"
                    SELECT
                        ItemName,
                        Quantity,
                        UnitPrice,
                        Amount
                    FROM OrderItems
                    WHERE OrderID = @OrderID
                    ORDER BY OrderItemID;";

                using SqlCommand command =
                    new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@OrderID", orderId);

                using SqlDataAdapter adapter =
                    new SqlDataAdapter(command);

                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvItems.DataSource = table;

                dgvItems.Columns["ItemName"]!.HeaderText =
                    LanguageManager.Translate(
                        "Food Item",
                        "Plat",
                        "Plato",
                        "کھانے کا نام");

                dgvItems.Columns["Quantity"]!.HeaderText =
                    LanguageManager.Translate(
                        "Quantity",
                        "Quantité",
                        "Cantidad",
                        "تعداد");

                dgvItems.Columns["UnitPrice"]!.HeaderText =
                    LanguageManager.Translate(
                        "Unit Price ($)",
                        "Prix unitaire ($)",
                        "Precio unitario ($)",
                        "فی عدد قیمت ($)");

                dgvItems.Columns["Amount"]!.HeaderText =
                    LanguageManager.Translate(
                        "Amount ($)",
                        "Montant ($)",
                        "Importe ($)",
                        "رقم ($)");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    LanguageManager.Translate(
                        "Could not load order items:\n",
                        "Impossible de charger les articles :\n",
                        "No se pudieron cargar los artículos:\n",
                        "آرڈر میں شامل کھانے لوڈ نہیں ہو سکے:\n") + ex.Message,

                    LanguageManager.Translate(
                        "Database Error",
                        "Erreur de base de données",
                        "Error de base de datos",
                        "ڈیٹا بیس کی خرابی"),

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvOrders_SelectionChanged(
            object? sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                dgvItems.DataSource = null;
                return;
            }

            object? value =
                dgvOrders.SelectedRows[0].Cells["OrderID"].Value;

            if (value != null && value != DBNull.Value)
            {
                int orderId = Convert.ToInt32(value);
                LoadOrderItems(orderId);
            }
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            LoadOrders();
        }
    }
}
