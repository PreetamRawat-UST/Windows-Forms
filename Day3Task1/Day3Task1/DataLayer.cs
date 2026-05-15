using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Text;
using System.Data;


namespace Day3Task1

{
    class DataLayer
    {
        // public static List<string> items = new List<string>();
        // Earlier used List collection , now using the database.
        static string connectionString = "Server=localhost;Database=demo;User Id=preetam;Password=password;";
  


        // INSERT
        public static void SaveItem(string name, int qty, DateTime expiryDate)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
               

                string query = "INSERT INTO Inventory (ItemName, Quantity, ExpiryDate) VALUES (@name, @qty, @exp)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@qty", qty); 
                cmd.Parameters.AddWithValue("@exp", expiryDate);
                
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }

        // READ    
        public static DataTable GetItems()
        {

            DataTable dt = new DataTable(); // Creates a table structure (rows + columns)

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT ItemName, Quantity, ExpiryDate FROM Inventory";
                SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                adapter.Fill(dt); // fills data into table
            }

            return dt;

        }

    }


 }

