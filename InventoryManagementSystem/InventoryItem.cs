using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagementSystem
{
    internal class InventoryItem
    {
        private string itemName;
        private int stock;
        private decimal price;

        public InventoryItem(string itemName, int stock, decimal price)
        {
            this.itemName = itemName;
            this.stock = stock;
            this.price = price;
        }

        public string CheckStock()
        {
            return $"Item: {itemName} \nStock Available: {stock} \nPrice: $ {price}";
        }
    }
}
