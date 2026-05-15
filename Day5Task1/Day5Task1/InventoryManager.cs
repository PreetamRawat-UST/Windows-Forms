using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;


namespace Day5Task1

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

    }
}
