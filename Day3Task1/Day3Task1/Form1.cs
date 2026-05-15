using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;


namespace Day3Task1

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
            int qty;
            DateTime expiryDate = dateTimePicker1.Value;

            
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Item name is required");
                return;
             }


          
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


            if (dateTimePicker1.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Expiry date cannot be in the past");
                return;
            }


            InventoryManager manager = new InventoryManager();
            manager.AddItems(name, qty, expiryDate);
            
        // Reload data into DataGridView
           dataGridView1.DataSource = null;
           dataGridView1.DataSource = manager.GetItems();
           MessageBox.Show("Item Added");



        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void showDataBtn_Click(object sender, EventArgs e)
        {
            InventoryManager manager = new InventoryManager();
           
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = manager.GetItems();


            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["ExpiryDate"].Value != null)
                {
                    DateTime expiryDate = Convert.ToDateTime(row.Cells["ExpiryDate"].Value);

                    if (expiryDate <= DateTime.Today.AddDays(7))
                    {
                        row.DefaultCellStyle.BackColor = Color.Yellow; // Expiring soon
                    }

                    if (expiryDate < DateTime.Today)
                    {
                        row.DefaultCellStyle.BackColor = Color.Red; // Already expired
                    }
                }
            }

        }



        

      
    }
}
