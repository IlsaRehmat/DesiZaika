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
        public MenuManagementForm()
        {
            InitializeComponent();
            LoadFoodItems();
            DisplayFoodItems();

            cmbCategory.SelectedIndex = 0;
        }

        private void LoadFoodItems()
        {
            foodItems.Add(new FoodItem
            {
                Id = 1,
                Name = "Chicken Biryani",
                Category = "Main Course",
                Description = "Spiced chicken and rice",
                Price = 14.99m
            });

            foodItems.Add(new FoodItem
            {
                Id = 2,
                Name = "Chicken Karahi",
                Category = "Main Course",
                Description = "Traditional chicken curry",
                Price = 19.99m
            });

            foodItems.Add(new FoodItem
            {
                Id = 3,
                Name = "Samosa",
                Category = "Starter",
                Description = "Crispy pastry with filling",
                Price = 3.49m
            });

            foodItems.Add(new FoodItem
            {
                Id = 4,
                Name = "Mango Lassi",
                Category = "Beverage",
                Description = "Mango yogurt drink",
                Price = 5.99m
            });

            foodItems.Add(new FoodItem
            {
                Id = 5,
                Name = "Gulab Jamun",
                Category = "Dessert",
                Description = "Traditional milk dumplings",
                Price = 4.99m
            });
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
            AddFoodForm addForm = new AddFoodForm();

            if (addForm.ShowDialog(this) == DialogResult.OK)
            {
                FoodItem newItem = addForm.NewFoodItem;

                newItem.Id = foodItems.Count == 0
                    ? 1
                    : foodItems.Max(item => item.Id) + 1;

                foodItems.Add(newItem);

                DisplayFoodItems();

                MessageBox.Show("Food item added successfully!");
            }
        }
    }
}
