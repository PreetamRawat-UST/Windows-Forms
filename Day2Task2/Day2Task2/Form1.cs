using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;


namespace Day2Task2

{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void submit_Click(object sender, EventArgs e)
        {
            
            string name = textItem.Text;

            
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Item name is required");
                return;
             }


            int qty;
            if (!int.TryParse(textQty.Text, out qty))
             {
             MessageBox.Show("Quantity must be a number");
             return;
          }

            if (qty <= 0)
            {
              MessageBox.Show("Quantity must be greater than 0");
              return;
            }

       


            InventoryManager manager = new InventoryManager();
            manager.AddItems(name, qty);

            // Reload list from DB
            listBox1.Items.Clear();

            var items = manager.GetItems();   

            foreach (var item in items)
            {
                listBox1.Items.Add(item);
            }

            MessageBox.Show("Item Added");


        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }



        

      
    }
}
