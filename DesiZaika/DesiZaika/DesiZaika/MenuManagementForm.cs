using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;

namespace DesiZaika
{
    public partial class MenuManagementForm : Form
    {
        private List<FoodItem> foodItems = new List<FoodItem>();
        private FoodItemRepository repository = new FoodItemRepository();
        public MenuManagementForm()
        {
            InitializeComponent();

            cmbCategory.SelectedIndex = 0;

            try
            {
                foodItems = repository.GetAllFoodItems();
                DisplayFoodItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection failed: " + ex.Message);

                btnAdd.Enabled = false;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
                btnSearch.Enabled = false;
                btnRefresh.Enabled = false;
            }
        }
        private void DisplayFoodItems()
        {
            dgvFoodMenu.DataSource = null;
            dgvFoodMenu.DataSource = foodItems;

            dgvFoodMenu.Columns["Name"].HeaderText = "Food Name";
            dgvFoodMenu.Columns["Price"].DefaultCellStyle.Format = "C2";

            dgvFoodMenu.Columns["Id"].FillWeight = 30;
            dgvFoodMenu.Columns["Name"].FillWeight = 120;
            dgvFoodMenu.Columns["Category"].FillWeight = 90;
            dgvFoodMenu.Columns["Description"].FillWeight = 200;
            dgvFoodMenu.Columns["Price"].FillWeight = 60;

            dgvFoodMenu.Columns["Description"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            dgvFoodMenu.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            AddFoodForm form = new AddFoodForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    repository.AddFoodItem(form.NewFoodItem);
                    foodItems = repository.GetAllFoodItems();
                    DisplayFoodItems();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to add food item: " + ex.Message);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvFoodMenu.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a food item.");
                return;
            }

            FoodItem item =
                (FoodItem)dgvFoodMenu.SelectedRows[0].DataBoundItem;

            AddFoodForm form = new AddFoodForm(item);

            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    FoodItem updatedItem = form.NewFoodItem;
                    updatedItem.Id = item.Id;

                    repository.UpdateFoodItem(updatedItem);
                    foodItems = repository.GetAllFoodItems();
                    DisplayFoodItems();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to update food item: " + ex.Message);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFoodMenu.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a food item.");
                return;
            }

            FoodItem item =
                (FoodItem)dgvFoodMenu.SelectedRows[0].DataBoundItem;

            DialogResult result = MessageBox.Show(
                "Do you want to delete " + item.Name + "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                try
                {
                    repository.DeleteFoodItem(item.Id);
                    foodItems = repository.GetAllFoodItems();
                    DisplayFoodItems();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to delete food item: " + ex.Message);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim().ToLower();
            string category = cmbCategory.Text;

            var results = foodItems.Where(item =>
                item.Name.ToLower().Contains(search) &&
                (category == "All" || item.Category == category)
            ).ToList();

            dgvFoodMenu.DataSource = null;
            dgvFoodMenu.DataSource = results;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                txtSearch.Clear();
                cmbCategory.SelectedIndex = 0;

                foodItems = repository.GetAllFoodItems();
                DisplayFoodItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load food items: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
