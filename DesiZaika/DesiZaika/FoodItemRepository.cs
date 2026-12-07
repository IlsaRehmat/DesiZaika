using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace DesiZaika
{
    /// <summary>
    /// Provides database operations for creating, reading, updating, and deleting food items.
    /// </summary>
    internal class FoodItemRepository
    {
        private string connectionString =
           @"Server=(localdb)\MSSQLLocalDB;Database=DesiZaikaDB;Integrated Security=True;TrustServerCertificate=True;";

        public List<FoodItem> GetAllFoodItems()
        {
            List<FoodItem> items = new List<FoodItem>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM FoodItems";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    FoodItem item = new FoodItem
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Category = reader["Category"].ToString(),
                        Description = reader["Description"].ToString(),
                        Price = Convert.ToDecimal(reader["Price"])
                    };

                    items.Add(item);
                }
            }

            return items;
        }

        public void AddFoodItem(FoodItem item)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"INSERT INTO FoodItems
                        (Name, Category, Description, Price)
                        VALUES
                        (@Name, @Category, @Description, @Price)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Name", item.Name);
                cmd.Parameters.AddWithValue("@Category", item.Category);
                cmd.Parameters.AddWithValue("@Description", item.Description);
                cmd.Parameters.AddWithValue("@Price", item.Price);

                cmd.ExecuteNonQuery();
            }
        }
        public void UpdateFoodItem(FoodItem item)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"UPDATE FoodItems
                         SET Name = @Name,
                             Category = @Category,
                             Description = @Description,
                             Price = @Price
                         WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Name", item.Name);
                cmd.Parameters.AddWithValue("@Category", item.Category);
                cmd.Parameters.AddWithValue("@Description", item.Description);
                cmd.Parameters.AddWithValue("@Price", item.Price);
                cmd.Parameters.AddWithValue("@Id", item.Id);

                cmd.ExecuteNonQuery();
            }
        }
        public void DeleteFoodItem(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "DELETE FROM FoodItems WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", id);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
