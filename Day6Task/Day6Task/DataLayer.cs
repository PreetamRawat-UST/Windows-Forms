using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Text;
using System.Data;


namespace Day6Task

{
    class DataLayer
    {
 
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

                string query = "SELECT ItemName, Quantity, ExpiryDate FROM Inventory";

                // SqlDataAdapter fetches data and fills DataTable
                SqlDataAdapter adapter = new SqlDataAdapter(query, con);

                adapter.Fill(dt); // fills data into table
            }

            return dt;

        }

        // STOCK IN 
        public static void IncreaseItemCount(string name, int qty)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    string query = "UPDATE Inventory SET Quantity = Quantity + @qty WHERE ItemName = @name";

                    SqlCommand cmd = new SqlCommand(query, con, transaction);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.Parameters.AddWithValue("@name", name);

                    cmd.ExecuteNonQuery();
                    SaveStockTransaction(name, qty, "IN", con, transaction);
                    transaction.Commit();
                }
                catch(Exception)
                {
                    transaction.Rollback();
                    throw new Exception("An error occurred, no change in DB");

                }
            }
        }
        // STOCK OUT
        public static void DecreaseItemCount(string name, int qty)
        {

            
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                   
                    string query = "UPDATE Inventory SET Quantity = Quantity - @qty WHERE ItemName = @name";

                    SqlCommand cmd = new SqlCommand(query, con, transaction);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.Parameters.AddWithValue("@name", name);


                    cmd.ExecuteNonQuery();
                    SaveStockTransaction(name, qty, "OUT", con, transaction);
                    transaction.Commit();
                }
                catch (Exception) {
                    transaction.Rollback();
                    throw new Exception("An error occurred, no change in DB");
                }
              
            }

        }

        // ITEM COUNT
        public static int GetItemQuantity(string name)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Quantity FROM Inventory WHERE ItemName = @name";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", name);

                con.Open();
                object result = cmd.ExecuteScalar();               //ExecuteScaler is used when only 1 value is returned
                con.Close();
                return result == null ? 0 : Convert.ToInt32(result);
                
            }
        }


        public static void SaveStockTransaction(string itemName, int qty, string type, SqlConnection con, SqlTransaction transaction)
        {

            string query = @"INSERT INTO StockTransactions 
                     (ItemId, ItemName, Quantity, TransactionType, TransactionDate)
                     VALUES (
                         (SELECT Id FROM Inventory WHERE ItemName = @name),
                         @name,
                         @qty,
                         @type,
                         @date
                     )";

            SqlCommand cmd = new SqlCommand(query, con, transaction);

            cmd.Parameters.AddWithValue("@name", itemName);
            cmd.Parameters.AddWithValue("@qty", qty);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@date", DateTime.Now);
            cmd.ExecuteNonQuery();
        }




        public static DataTable GetStockSummary()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                                SELECT 
                                COUNT(*) AS TotalItems,
                                SUM(Quantity) AS TotalQuantity,
                                SUM(CASE
                                        WHEN ExpiryDate < GETDATE() THEN 1 ELSE 0 
                                    END) AS ExpiredItems,
                                SUM(CASE
                                        WHEN ExpiryDate BETWEEN GETDATE() AND DATEADD(DAY,7,GETDATE()) THEN 1 ELSE 0 
                                    END) AS ExpiringSoon
                                FROM Inventory";

                SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                adapter.Fill(dt);
            }

            return dt;
        }



    }

}

