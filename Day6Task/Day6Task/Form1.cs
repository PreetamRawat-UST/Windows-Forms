using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;


namespace Day6Task

{
    public partial class Form1 : Form
    {

        InventoryManager manager = new InventoryManager();
        
        public Form1()
        {
            InitializeComponent();
            LoadItems();
            LoadDashboard();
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
                        row.Cells["ExpiryDate"].Style.BackColor = Color.Yellow; // Expiring soon
                    }

                    if (expiryDate < DateTime.Today)
                    {
                        row.Cells["ExpiryDate"].Style.BackColor = Color.Red; // Already expired
                    }
                }

                if (row.Cells["Quantity"].Value != null)
                {
                    int qty = Convert.ToInt32(row.Cells["Quantity"].Value);

                    if (qty <= 10)
                    {
                        row.Cells["Quantity"].Style.BackColor = Color.Yellow; // Expiring soon
                    }

                    if (qty <=5 )
                    {
                        row.Cells["Quantity"].Style.BackColor = Color.Red;
                    }
                }
            }

        }

        private void stockInBtn_Click(object sender, EventArgs e)
        {

            string name = cmbItems.Text;
            int qty;

            if (!int.TryParse(textQty.Text, out qty) || qty <= 0)
            {
                MessageBox.Show("Enter valid quantity");
                return;
            }

            InventoryManager manager = new InventoryManager();

            try
            {
                manager.StockIn(name, qty);
                MessageBox.Show("Stock updated");
                dataGridView1.DataSource = manager.GetItems();
            }
            catch(Exception ex) {
                MessageBox.Show("Error: "+ex.Message);
            }

        }

        private void stockOutBtn_Click(object sender, EventArgs e)
        {

            string name = cmbItems.Text;
            int qty;

            if (!int.TryParse(textQty.Text, out qty) || qty <= 0)
            {
                MessageBox.Show("Enter valid quantity");
                return;
            }

            InventoryManager manager = new InventoryManager();

            try
            {
                manager.StockOut(name, qty);
                MessageBox.Show("Stock updated");
                dataGridView1.DataSource = manager.GetItems();
            }
            catch (InsufficientStockException ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

     


        private void LoadItems()
        {
            InventoryManager manager = new InventoryManager();
            cmbItems.DataSource = manager.GetItems();
            cmbItems.DisplayMember = "ItemName"; // column name from DB
        }



        private void LoadDashboard()
        {

            InventoryManager manager = new InventoryManager();
            DataTable dt = manager.GetDashboardData();


            if (dt.Rows.Count > 0)
            {
                lblTotalItems.Text = "Total Items: " + dt.Rows[0]["TotalItems"].ToString();

                lblTotalQty.Text = "Total Quantity: " + dt.Rows[0]["TotalQuantity"].ToString();

                lblExpired.Text = "Expired Items: " + dt.Rows[0]["ExpiredItems"].ToString();

                lblExpiringSoon.Text = "Expiring Soon: " + dt.Rows[0]["ExpiringSoon"].ToString();
            }

        }


        private void cmbItems_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV Files (*.csv)|*.csv";
            sfd.FileName = "StockSummary.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    manager.ExportSummaryToCSV(sfd.FileName);
                    MessageBox.Show("CSV exported successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
    
        }
      
    }
}
