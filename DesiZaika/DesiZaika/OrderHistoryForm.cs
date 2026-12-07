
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
                "Desi Zaika - Historial de pedidos");

            lblTitle.Text = LanguageManager.Translate(
                "DESI ZAIKA - ORDER HISTORY",
                "DESI ZAIKA - HISTORIQUE DES COMMANDES",
                "DESI ZAIKA - HISTORIAL DE PEDIDOS");

            lblOrders.Text = LanguageManager.Translate(
                "Previous Orders",
                "Commandes précédentes",
                "Pedidos anteriores");

            lblItems.Text = LanguageManager.Translate(
                "Items in Selected Order",
                "Articles de la commande sélectionnée",
                "Artículos del pedido seleccionado");

            btnRefresh.Text = LanguageManager.Translate(
                "Refresh Orders",
                "Actualiser",
                "Actualizar");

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
                        "Order #", "Commande #", "Pedido #");

                dgvOrders.Columns["CustomerName"]!.HeaderText =
                    LanguageManager.Translate(
                        "Customer", "Client", "Cliente");

                dgvOrders.Columns["OrderDate"]!.HeaderText =
                    LanguageManager.Translate(
                        "Date", "Date", "Fecha");

                dgvOrders.Columns["Subtotal"]!.HeaderText =
                    LanguageManager.Translate(
                        "Subtotal", "Sous-total", "Subtotal");

                dgvOrders.Columns["GST"]!.HeaderText =
                    LanguageManager.Translate(
                        "GST", "TPS", "GST");

                dgvOrders.Columns["QST"]!.HeaderText =
                    LanguageManager.Translate(
                        "QST", "TVQ", "QST");

                dgvOrders.Columns["Total"]!.HeaderText = "Total ($)";

                dgvOrders.ClearSelection();
                dgvItems.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    LanguageManager.Translate(
                        "Could not load orders:\n",
                        "Impossible de charger les commandes :\n",
                        "No se pudieron cargar los pedidos:\n") + ex.Message,
                    LanguageManager.Translate(
                        "Database Error",
                        "Erreur de base de données",
                        "Error de base de datos"),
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
                        "Food Item", "Plat", "Plato");

                dgvItems.Columns["Quantity"]!.HeaderText =
                    LanguageManager.Translate(
                        "Quantity", "Quantité", "Cantidad");

                dgvItems.Columns["UnitPrice"]!.HeaderText =
                    LanguageManager.Translate(
                        "Unit Price ($)",
                        "Prix unitaire ($)",
                        "Precio unitario ($)");

                dgvItems.Columns["Amount"]!.HeaderText =
                    LanguageManager.Translate(
                        "Amount ($)", "Montant ($)", "Importe ($)");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    LanguageManager.Translate(
                        "Could not load order items:\n",
                        "Impossible de charger les articles :\n",
                        "No se pudieron cargar los artículos:\n") + ex.Message,
                    LanguageManager.Translate(
                        "Database Error",
                        "Erreur de base de données",
                        "Error de base de datos"),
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
