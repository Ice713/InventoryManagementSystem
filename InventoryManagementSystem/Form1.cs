using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryManagementSystem
{
    public partial class Form1 : Form
    {

        InventoryItem item;
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonUpdateStock_Click(object sender, EventArgs e)
        {
            try
            {
                item = new InventoryItem(textBoxItemName.Text, Convert.ToInt32(textBoxStock.Text), Convert.ToDecimal(textBoxPrice.Text));
                MessageBox.Show("Stock updated successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }

        private void buttonCheckStock_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show(item.CheckStock());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }
    }
}
