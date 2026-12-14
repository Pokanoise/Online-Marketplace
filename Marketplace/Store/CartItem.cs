using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CSE445_Group_Project_Fall_2025.Store
{
    [Serializable]
    public class CartItem
    {
        public string ProductID { get; set; }
        public int Quantity { get; set; }
        public double StoredPrice { get; set; }

        public CartItem(string productId, int quantity, double price)
        {
            ProductID = productId;
            Quantity = quantity;
            StoredPrice = price;
        }

        public double GetSubtotal()
        {
            return StoredPrice * Quantity;
        }   
    }
}