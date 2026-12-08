
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DesiZaika
{
    /// <summary>
    /// Provides the application's main navigation window and language selection menu.
    /// </summary>
    public partial class MainForm : Form
    {
        private ToolStripMenuItem languageMenu = new ToolStripMenuItem();

        private ToolStripMenuItem englishMenu = new ToolStripMenuItem("English");
        private ToolStripMenuItem frenchMenu = new ToolStripMenuItem("Français");
        private ToolStripMenuItem spanishMenu = new ToolStripMenuItem("Español");
        private ToolStripMenuItem urduMenu = new ToolStripMenuItem("اردو");

        public MainForm()
        {
            InitializeComponent();
            SetupLanguageMenu();
            ApplyLanguage();
        }

        private void SetupLanguageMenu()
        {
            languageMenu.ForeColor = Color.White;

            languageMenu.DropDownItems.Add(englishMenu);
            languageMenu.DropDownItems.Add(frenchMenu);
            languageMenu.DropDownItems.Add(spanishMenu);
            languageMenu.DropDownItems.Add(urduMenu);

            mainMenuStrip.Items.Add(languageMenu);

            englishMenu.Click += (sender, e) => ChangeLanguage("en");
            frenchMenu.Click += (sender, e) => ChangeLanguage("fr");
            spanishMenu.Click += (sender, e) => ChangeLanguage("es");
            urduMenu.Click += (sender, e) => ChangeLanguage("ur");
        }

        private void ChangeLanguage(string language)
        {
            LanguageManager.SetLanguage(language);
            ApplyLanguage();
        }

        private void ApplyLanguage()
        {
            Text = LanguageManager.Translate(
                "Desi Zaika - Restaurant Management",
                "Desi Zaika - Gestion du restaurant",
                "Desi Zaika - Gestión del restaurante",
                "دیسی ذائقہ - ریستوران کا انتظام");

            languageMenu.Text = LanguageManager.Translate(
                "Language", "Langue", "Idioma", "زبان");

            englishMenu.Checked = LanguageManager.CurrentLanguage == "en";
            frenchMenu.Checked = LanguageManager.CurrentLanguage == "fr";
            spanishMenu.Checked = LanguageManager.CurrentLanguage == "es";
            urduMenu.Checked = LanguageManager.CurrentLanguage == "ur";

            fileToolStripMenuItem.Text = LanguageManager.Translate(
                "File", "Fichier", "Archivo", "فائل");

            exitToolStripMenuItem.Text = LanguageManager.Translate(
                "Exit", "Quitter", "Salir", "بند کریں");

            foodMenuToolStripMenuItem.Text = LanguageManager.Translate(
                "Food Menu", "Menu", "Menú", "کھانوں کا مینو");

            viewFoodItemsToolStripMenuItem.Text = LanguageManager.Translate(
                "View Food Items",
                "Voir les plats",
                "Ver platos",
                "کھانے دیکھیں");

            updateFoodItemToolStripMenuItem.Text = LanguageManager.Translate(
                "Add Food Item",
                "Ajouter un plat",
                "Agregar plato",
                "نیا کھانا شامل کریں");

            updateFoodItemToolStripMenuItem1.Text = LanguageManager.Translate(
                "Update Food Item",
                "Modifier un plat",
                "Modificar plato",
                "کھانے میں تبدیلی کریں");

            deleteFoodItemToolStripMenuItem.Text = LanguageManager.Translate(
                "Delete Food Item",
                "Supprimer un plat",
                "Eliminar plato",
                "کھانا حذف کریں");

            scarchFoodItemsToolStripMenuItem.Text = LanguageManager.Translate(
                "Search Food Items",
                "Rechercher des plats",
                "Buscar platos",
                "کھانے تلاش کریں");

            customerOrdersToolStripMenuItem.Text = LanguageManager.Translate(
                "Customer Orders",
                "Commandes clients",
                "Pedidos de clientes",
                "گاہکوں کے آرڈرز");

            orderHistoryToolStripMenuItem.Text = LanguageManager.Translate(
                "Order History",
                "Historique",
                "Historial",
                "آرڈرز کا ریکارڈ");

            reportsToolStripMenuItem.Text = LanguageManager.Translate(
                "Reports", "Rapports", "Informes", "رپورٹس");

            lblRestaurantName.Text = LanguageManager.Translate(
                "Desi Zaika",
                "Desi Zaika",
                "Desi Zaika",
                "دیسی ذائقہ");

            lblSubtitle.Text = LanguageManager.Translate(
                "Authentic Pakistani Cuisine",
                "Cuisine pakistanaise authentique",
                "Auténtica cocina pakistaní",
                "روایتی پاکستانی کھانے");

            label1.Text = LanguageManager.Translate(
                "Welcome to the Restaurant Management System",
                "Bienvenue dans le système de gestion du restaurant",
                "Bienvenido al sistema de gestión del restaurante",
                "ریستوران کے انتظامی نظام میں خوش آمدید");

            btnFoodMenu.Text = LanguageManager.Translate(
                "Food Menu",
                "Menu des plats",
                "Menú de platos",
                "کھانوں کا مینو");

            btnCustomerOrders.Text = LanguageManager.Translate(
                "Customer Orders",
                "Commandes clients",
                "Pedidos de clientes",
                "گاہکوں کے آرڈرز");

            btnOrderHistory.Text = LanguageManager.Translate(
                "Order History",
                "Historique des commandes",
                "Historial de pedidos",
                "آرڈرز کا ریکارڈ");

            // Adjust text direction for Urdu.
            bool isUrdu = LanguageManager.CurrentLanguage == "ur";

            RightToLeft direction = isUrdu
                ? RightToLeft.Yes
                : RightToLeft.No;

            lblRestaurantName.RightToLeft = direction;
            lblSubtitle.RightToLeft = direction;
            label1.RightToLeft = direction;

            btnFoodMenu.RightToLeft = direction;
            btnCustomerOrders.RightToLeft = direction;
            btnOrderHistory.RightToLeft = direction;

            mainMenuStrip.RightToLeft = direction;

            CenterLabel(lblRestaurantName);
            CenterLabel(lblSubtitle);
            CenterLabel(label1);
        }

        private void CenterLabel(Label label)
        {
            label.Left = (ClientSize.Width - label.Width) / 2;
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
