
using System;
using System.Windows.Forms;

namespace DesiZaika
{
    /// <summary>
    /// Collects and validates the details for adding or updating a food item.
    /// </summary>
    public partial class AddFoodForm : Form
    {
        public FoodItem NewFoodItem { get; private set; } = null!;

        public AddFoodForm()
        {
            InitializeComponent();

            LanguageManager.SetupCategories(cmbCategory, false);

            ApplyLanguage(false);
        }

        public AddFoodForm(FoodItem item) : this()
        {
            ApplyLanguage(true);

            txtName.Text = item.Name;
            cmbCategory.SelectedValue = item.Category;
            nudPrice.Value = item.Price;
            txtDescription.Text = item.Description;
        }

        private void ApplyLanguage(bool isUpdate)
        {
            if (isUpdate)
            {
                Text = LanguageManager.Translate(
                    "Desi Zaika - Update Food Item",
                    "Desi Zaika - Modifier un plat",
                    "Desi Zaika - Modificar plato");

                lblTitle.Text = LanguageManager.Translate(
                    "Update Food Item",
                    "Modifier un plat",
                    "Modificar plato");

                btnSave.Text = LanguageManager.Translate(
                    "Save Changes",
                    "Enregistrer",
                    "Guardar cambios");
            }
            else
            {
                Text = LanguageManager.Translate(
                    "Desi Zaika - Add Food Item",
                    "Desi Zaika - Ajouter un plat",
                    "Desi Zaika - Agregar plato");

                lblTitle.Text = LanguageManager.Translate(
                    "Add Food Item",
                    "Ajouter un plat",
                    "Agregar plato");

                btnSave.Text = LanguageManager.Translate(
                    "Save", "Enregistrer", "Guardar");
            }

            btnCancel.Text = LanguageManager.Translate(
                "Cancel", "Annuler", "Cancelar");

            TranslateLabels(this);
        }

        private void TranslateLabels(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Label && control != lblTitle)
                {
                    control.Text = control.Text switch
                    {
                        "Name" or "Name:" or "Food Name" or "Food Name:" =>
                            LanguageManager.Translate(
                                "Food Name:", "Nom du plat:", "Nombre del plato:"),

                        "Category" or "Category:" =>
                            LanguageManager.Translate(
                                "Category:", "Catégorie:", "Categoría:"),

                        "Price" or "Price:" or "Price ($)" or "Price ($):" =>
                            LanguageManager.Translate(
                                "Price ($):", "Prix ($):", "Precio ($):"),

                        "Description" or "Description:" =>
                            LanguageManager.Translate(
                                "Description:", "Description:", "Descripción:"),

                        _ => control.Text
                    };
                }

                if (control.HasChildren)
                    TranslateLabels(control);
            }
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show(LanguageManager.Translate(
                    "Please enter a food name.",
                    "Veuillez entrer le nom du plat.",
                    "Introduzca el nombre del plato."));
                return;
            }

            if (cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show(LanguageManager.Translate(
                    "Please select a category.",
                    "Veuillez sélectionner une catégorie.",
                    "Seleccione una categoría."));
                return;
            }

            if (nudPrice.Value <= 0)
            {
                MessageBox.Show(LanguageManager.Translate(
                    "Please enter a valid price.",
                    "Veuillez entrer un prix valide.",
                    "Introduzca un precio válido."));
                return;
            }

            NewFoodItem = new FoodItem
            {
                Name = txtName.Text.Trim(),
                Category = Convert.ToString(cmbCategory.SelectedValue) ?? "",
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
