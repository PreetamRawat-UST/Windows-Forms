using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Text;

namespace InventoryApp
{
    class DataLayer
    {
        // public static List<string> items = new List<string>();
        // Earlier used List collection , now using the database.
        static string connectionString = "Server=localhost;Database=demo;User Id=preetam;Password=password;";
  


        // INSERT
        public static void SaveItem(string name, int qty)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "INSERT INTO Items (Name, Quantity) VALUES (@name, @qty)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@qty", qty);

                cmd.ExecuteNonQuery();
            }
        }

        // READ    
        public static List<string> GetItems()
        {
            List<string> items = new List<string>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT Name, Quantity FROM Items";
                SqlCommand cmd = new SqlCommand(query, con);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    items.Add(reader["Name"].ToString() + " - " + reader["Quantity"].ToString());
                }
            }

            return items;
        }

    }


 }

