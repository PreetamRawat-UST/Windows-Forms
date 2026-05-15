using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace Day2Task2

{
    class InventoryManager
    {
        public void AddItems(string name, int qty) {
            DataLayer.SaveItem(name, qty);
        }

        public List<string> GetItems()
        {
            return DataLayer.GetItems();
        }

    }
}
