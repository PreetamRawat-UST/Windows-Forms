using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;


namespace Day3Task1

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

    }
}
