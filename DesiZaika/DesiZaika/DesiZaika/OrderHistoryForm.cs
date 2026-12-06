using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DesiZaika
{
    public partial class OrderHistoryForm : Form
    {

        public OrderHistoryForm()
        {
            InitializeComponent();

            dgvOrders.SelectionChanged += dgvOrders_SelectionChanged;
            btnRefresh.Click += btnRefresh_Click;

            LoadOrders();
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

                dgvOrders.Columns["OrderID"]!.HeaderText = "Order #";
                dgvOrders.Columns["CustomerName"]!.HeaderText = "Customer";
                dgvOrders.Columns["OrderDate"]!.HeaderText = "Date";
                dgvOrders.Columns["Total"]!.HeaderText = "Total ($)";

                dgvOrders.ClearSelection();
                dgvItems.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load orders:\n" + ex.Message,
                    "Database Error",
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

                dgvItems.Columns["ItemName"]!.HeaderText = "Food Item";
                dgvItems.Columns["UnitPrice"]!.HeaderText = "Unit Price ($)";
                dgvItems.Columns["Amount"]!.HeaderText = "Amount ($)";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load order items:\n" + ex.Message,
                    "Database Error",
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
