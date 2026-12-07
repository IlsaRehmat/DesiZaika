using System;

namespace DesiZaika
{
    /// <summary>
    /// Represents a food item available in the restaurant menu.
    /// </summary>
    public class FoodItem
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Category { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }
    }
}