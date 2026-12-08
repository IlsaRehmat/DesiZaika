
using System;
using System.Globalization;
using System.Threading;
using System.Linq;
using System.Windows.Forms;

namespace DesiZaika
{
    /// <summary>
    /// Manages the selected application language and translates user interface text.
    /// </summary>
    public static class LanguageManager
    {
        public static string CurrentLanguage { get; private set; } = "en";

        public static void SetLanguage(string language)
        {
            CurrentLanguage = language;

            string cultureName = language switch
            {
                "fr" => "fr-CA",
                "es" => "es-MX",
                "ur" => "ur-PK",
                _ => "en-CA"
            };

            Thread.CurrentThread.CurrentUICulture =
                new CultureInfo(cultureName);
        }

        public static string Translate(
            string english, string french, string spanish,
            string urdu = "")
        {
            return CurrentLanguage switch
            {
                "fr" => french,
                "es" => spanish,
                "ur" => string.IsNullOrEmpty(urdu) ? english : urdu,
                _ => english
            };
        }

        public static string CategoryText(string category)
        {
            return category switch
            {
                "All" => Translate("All", "Toutes", "Todas", "تمام"),
                "Starter" => Translate("Starter", "Entrée", "Entrada", "ابتدائی پکوان"),
                "Main Course" => Translate("Main Course", "Plat principal", "Plato principal", "مرکزی پکوان"),
                "Bread" => Translate("Bread", "Pain", "Pan", "روٹی اور نان"),
                "Dessert" => Translate("Dessert", "Dessert", "Postre", "میٹھے پکوان"),
                "Beverage" => Translate("Beverage", "Boisson", "Bebida", "مشروبات"),
                _ => category
            };
        }

        public static void SetupCategories(
            ComboBox comboBox, bool includeAll)
        {
            string[] categories = includeAll
                ? new[] { "All", "Starter", "Main Course",
                          "Bread", "Dessert", "Beverage" }
                : new[] { "Starter", "Main Course",
                          "Bread", "Dessert", "Beverage" };

            comboBox.DataSource = null;
            comboBox.Items.Clear();
            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;

            comboBox.DisplayMember = "Display";
            comboBox.ValueMember = "Value";

            comboBox.DataSource = categories.Select(category =>
                new
                {
                    Display = CategoryText(category),
                    Value = category
                }).ToList();

            comboBox.SelectedIndex = 0;
        }
    }
}
