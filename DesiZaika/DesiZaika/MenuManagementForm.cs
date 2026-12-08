
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;

namespace DesiZaika
{
    /// <summary>
    /// Displays and manages the restaurant's food menu, including search and CRUD operations.
    /// </summary>
    public partial class MenuManagementForm : Form
    {
        private List<FoodItem> foodItems = new List<FoodItem>();
        private FoodItemRepository repository = new FoodItemRepository();

        public MenuManagementForm()
        {
            InitializeComponent();

            ApplyLanguage();
            LanguageManager.SetupCategories(cmbCategory, true);

            dgvFoodMenu.CellFormatting += dgvFoodMenu_CellFormatting;

            try
            {
                foodItems = repository.GetAllFoodItems();
                DisplayFoodItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show(LanguageManager.Translate(
                    "Database connection failed: ",
                    "Échec de la connexion à la base de données : ",
                    "Error de conexión a la base de datos: ",
                    "ڈیٹا بیس سے رابطہ ناکام ہو گیا: ") + ex.Message);

                btnAdd.Enabled = false;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
                btnSearch.Enabled = false;
                btnRefresh.Enabled = false;
            }
        }

        private void ApplyLanguage()
        {
            Text = LanguageManager.Translate(
                "Desi Zaika - Food Menu Management",
                "Desi Zaika - Gestion du menu",
                "Desi Zaika - Gestión del menú",
                "دیسی ذائقہ - کھانوں کے مینو کا انتظام");

            btnAdd.Text = LanguageManager.Translate(
                "Add", "Ajouter", "Agregar", "شامل کریں");

            btnUpdate.Text = LanguageManager.Translate(
                "Update", "Modifier", "Modificar", "تبدیل کریں");

            btnDelete.Text = LanguageManager.Translate(
                "Delete", "Supprimer", "Eliminar", "حذف کریں");

            btnSearch.Text = LanguageManager.Translate(
                "Search", "Rechercher", "Buscar", "تلاش کریں");

            btnRefresh.Text = LanguageManager.Translate(
                "Refresh", "Actualiser", "Actualizar", "تازہ کریں");

            btnClear.Text = LanguageManager.Translate(
                "Back", "Retour", "Volver", "واپس");

            txtSearch.PlaceholderText = LanguageManager.Translate(
                "Enter dish name...",
                "Entrez le nom du plat...",
                "Introduzca el nombre del plato...",
                "کھانے کا نام درج کریں...");

            TranslateLabels(this);

            bool isUrdu = LanguageManager.CurrentLanguage == "ur";

            RightToLeft direction = isUrdu
                ? RightToLeft.Yes
                : RightToLeft.No;

            txtSearch.RightToLeft = direction;
            cmbCategory.RightToLeft = direction;

            btnAdd.RightToLeft = direction;
            btnUpdate.RightToLeft = direction;
            btnDelete.RightToLeft = direction;
            btnSearch.RightToLeft = direction;
            btnRefresh.RightToLeft = direction;
            btnClear.RightToLeft = direction;
        }

        private void TranslateLabels(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Label)
                {
                    control.Text = control.Text switch
                    {
                        "Food Menu Management" =>
                            LanguageManager.Translate(
                                "Food Menu Management",
                                "Gestion du menu",
                                "Gestión del menú",
                                "کھانوں کے مینو کا انتظام"),

                        "Manage your restaurant's dishes, categories and prices." =>
                            LanguageManager.Translate(
                                "Manage your restaurant's dishes, categories and prices.",
                                "Gérez les plats, les catégories et les prix.",
                                "Administre los platos, las categorías y los precios.",
                                "اپنے ریستوران کے کھانوں، اقسام اور قیمتوں کا انتظام کریں۔"),

                        "Search food items" =>
                            LanguageManager.Translate(
                                "Search food items",
                                "Rechercher des plats",
                                "Buscar platos",
                                "کھانے تلاش کریں"),

                        "Search" or "Search:" =>
                            LanguageManager.Translate(
                                "Search:",
                                "Recherche:",
                                "Buscar:",
                                "تلاش:"),

                        "Category" or "Category:" =>
                            LanguageManager.Translate(
                                "Category:",
                                "Catégorie:",
                                "Categoría:",
                                "قسم:"),

                        "Food Menu" =>
                            LanguageManager.Translate(
                                "Food Menu",
                                "Menu des plats",
                                "Menú de platos",
                                "کھانوں کا مینو"),

                        _ => control.Text
                    };

                    control.RightToLeft =
                        LanguageManager.CurrentLanguage == "ur"
                        ? RightToLeft.Yes
                        : RightToLeft.No;
                }

                if (control.HasChildren)
                    TranslateLabels(control);
            }
        }

        private void DisplayFoodItems()
        {
            BindFoodItems(foodItems);
        }

        private void BindFoodItems(List<FoodItem> items)
        {
            dgvFoodMenu.DataSource = null;
            dgvFoodMenu.DataSource = items;

            dgvFoodMenu.Columns["Id"].HeaderText = "ID";

            dgvFoodMenu.Columns["Name"].HeaderText =
                LanguageManager.Translate(
                    "Food Name",
                    "Nom du plat",
                    "Nombre del plato",
                    "کھانے کا نام");

            dgvFoodMenu.Columns["Category"].HeaderText =
                LanguageManager.Translate(
                    "Category",
                    "Catégorie",
                    "Categoría",
                    "قسم");

            dgvFoodMenu.Columns["Description"].HeaderText =
                LanguageManager.Translate(
                    "Description",
                    "Description",
                    "Descripción",
                    "تفصیل");

            dgvFoodMenu.Columns["Price"].HeaderText =
                LanguageManager.Translate(
                    "Price",
                    "Prix",
                    "Precio",
                    "قیمت");

            dgvFoodMenu.Columns["Price"].DefaultCellStyle.Format = "C2";

            dgvFoodMenu.Columns["Id"].FillWeight = 30;
            dgvFoodMenu.Columns["Name"].FillWeight = 120;
            dgvFoodMenu.Columns["Category"].FillWeight = 90;
            dgvFoodMenu.Columns["Description"].FillWeight = 200;
            dgvFoodMenu.Columns["Price"].FillWeight = 60;

            dgvFoodMenu.Columns["Description"].DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            dgvFoodMenu.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void dgvFoodMenu_CellFormatting(
            object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex >= 0 &&
                dgvFoodMenu.Columns[e.ColumnIndex].Name == "Category" &&
                e.Value is string category)
            {
                e.Value = LanguageManager.CategoryText(category);
                e.FormattingApplied = true;
            }
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            using AddFoodForm form = new AddFoodForm();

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
                    MessageBox.Show(LanguageManager.Translate(
                        "Unable to add food item: ",
                        "Impossible d'ajouter le plat : ",
                        "No se pudo agregar el plato: ",
                        "کھانا شامل نہیں کیا جا سکا: ") + ex.Message);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvFoodMenu.SelectedRows.Count == 0)
            {
                MessageBox.Show(LanguageManager.Translate(
                    "Please select a food item.",
                    "Veuillez sélectionner un plat.",
                    "Seleccione un plato.",
                    "براہ کرم ایک کھانا منتخب کریں۔"));

                return;
            }

            FoodItem item =
                (FoodItem)dgvFoodMenu.SelectedRows[0].DataBoundItem;

            using AddFoodForm form = new AddFoodForm(item);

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
                    MessageBox.Show(LanguageManager.Translate(
                        "Unable to update food item: ",
                        "Impossible de modifier le plat : ",
                        "No se pudo modificar el plato: ",
                        "کھانے میں تبدیلی نہیں کی جا سکی: ") + ex.Message);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFoodMenu.SelectedRows.Count == 0)
            {
                MessageBox.Show(LanguageManager.Translate(
                    "Please select a food item.",
                    "Veuillez sélectionner un plat.",
                    "Seleccione un plato.",
                    "براہ کرم ایک کھانا منتخب کریں۔"));

                return;
            }

            FoodItem item =
                (FoodItem)dgvFoodMenu.SelectedRows[0].DataBoundItem;

            DialogResult result = MessageBox.Show(
                LanguageManager.Translate(
                    $"Do you want to delete {item.Name}?",
                    $"Voulez-vous supprimer {item.Name}?",
                    $"¿Desea eliminar {item.Name}?",
                    $"کیا آپ {item.Name} کو حذف کرنا چاہتے ہیں؟"),

                LanguageManager.Translate(
                    "Confirm Delete",
                    "Confirmer la suppression",
                    "Confirmar eliminación",
                    "حذف کرنے کی تصدیق"),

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
                    MessageBox.Show(LanguageManager.Translate(
                        "Unable to delete food item: ",
                        "Impossible de supprimer le plat : ",
                        "No se pudo eliminar el plato: ",
                        "کھانا حذف نہیں کیا جا سکا: ") + ex.Message);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            string category =
                Convert.ToString(cmbCategory.SelectedValue) ?? "All";

            var results = foodItems.Where(item =>
                item.Name.Contains(
                    search, StringComparison.OrdinalIgnoreCase) &&
                (category == "All" || item.Category == category)
            ).ToList();

            BindFoodItems(results);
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
                MessageBox.Show(LanguageManager.Translate(
                    "Unable to load food items: ",
                    "Impossible de charger les plats : ",
                    "No se pudieron cargar los platos: ",
                    "کھانوں کی فہرست لوڈ نہیں ہو سکی: ") + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
