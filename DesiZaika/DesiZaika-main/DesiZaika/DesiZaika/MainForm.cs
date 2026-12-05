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
    }
}
