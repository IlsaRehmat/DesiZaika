using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DesiZaika
{
    public partial class AddFoodForm : Form
    {
        public FoodItem NewFoodItem { get; private set; }
        public AddFoodForm()
        {
            InitializeComponent();
            cmbCategory.SelectedIndex = 0;
        }
        public AddFoodForm(FoodItem item) : this()
        {
            Text = "Desi Zaika — Update Food Item";
            lblTitle.Text = "Update Food Item";
            btnSave.Text = "Save Changes";

            txtName.Text = item.Name;
            cmbCategory.SelectedItem = item.Category;
            nudPrice.Value = item.Price;
            txtDescription.Text = item.Description;
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a food name.");
                return;
            }

            if (cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a category.");
                return;
            }

            if (nudPrice.Value <= 0)
            {
                MessageBox.Show("Please enter a valid price.");
                return;
            }

            NewFoodItem = new FoodItem
            {
                Name = txtName.Text.Trim(),
                Category = cmbCategory.Text,
                Description = txtDescription.Text.Trim(),
                Price = nudPrice.Value
            };

            DialogResult = DialogResult.OK;
            Close();

        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
