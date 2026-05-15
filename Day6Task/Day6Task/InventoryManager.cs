using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.IO;


namespace Day6Task

{
    class InventoryManager
    {
        public void AddItems(string name, int qty, DateTime expiryDate)
        {
            DataLayer.SaveItem(name, qty, expiryDate);
        }

        public DataTable GetItems()
        {
            return DataLayer.GetItems();
        }

        public void StockIn(string name ,int qty) {
            DataLayer.IncreaseItemCount(name ,qty);
        }

        public void StockOut(string name, int qty)
        {
            int currentStock = DataLayer.GetItemQuantity(name);
            if (qty > currentStock)
            {
                throw new InsufficientStockException("Insufficient stock available!");
            }
            DataLayer.DecreaseItemCount(name, qty);
        }


        public  DataTable GetDashboardData()
        {
            return DataLayer.GetStockSummary();
        }
        

        public void ExportSummaryToCSV(string filePath)
        {
            DataTable dt = DataLayer.GetStockSummary();       

            if (dt.Rows.Count == 0)
            {

                throw new Exception("No data to export");
            }

            DataRow row = dt.Rows[0];

            StringBuilder sb = new StringBuilder();

            // Header
            sb.AppendLine("Metric,Value");

            // Data (no $ interpolation – using concatenation)
            sb.AppendLine("Total Items," + row["TotalItems"]);
            sb.AppendLine("Total Quantity," + row["TotalQuantity"]);
            sb.AppendLine("Expired Items," + row["ExpiredItems"]);
            sb.AppendLine("Expiring Soon," + row["ExpiringSoon"]);

          
            File.WriteAllText(filePath, sb.ToString());

        }


    }
}
