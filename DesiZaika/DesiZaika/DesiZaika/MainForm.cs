using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DesiZaika
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnCustomerOrders_Click(object sender, EventArgs e)
        {
            BillingForm billingForm = new BillingForm();
            billingForm.ShowDialog();
        }

        private void btnOrderHistory_Click(object sender, EventArgs e)
        {
            OrderHistoryForm historyForm = new OrderHistoryForm();
            historyForm.ShowDialog();
        }

        private void btnFoodMenu_Click(object sender, EventArgs e)
        {
            MenuManagementForm menuForm = new MenuManagementForm();
            menuForm.ShowDialog();
        }

        private void viewFoodItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MenuManagementForm form = new MenuManagementForm();
            form.ShowDialog();
        }

        private void customerOrdersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BillingForm form = new BillingForm();
            form.ShowDialog();
        }

        private void orderHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OrderHistoryForm form = new OrderHistoryForm();
            form.ShowDialog();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
