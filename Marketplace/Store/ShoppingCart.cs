using System;
using System.Collections.Generic;
using System.Linq;

namespace CSE445_Group_Project_Fall_2025.Store
{
    [Serializable]
    public class ShoppingCart
    {
        private List<CartItem> items;

        public ShoppingCart()
        {
            items = new List<CartItem>();
        }

        public List<CartItem> GetItems()
        {
            return items;
        }   

        public int GetTotalItems()
        {
            return items.Sum(i => i.Quantity);
        }   

        public double GetSubtotal()
        {
            return items.Sum(i => i.GetSubtotal());
        }   

        public void AddItem(string productId, int quantity)
        {
            Product product = Inventory.GetProduct(productId);
            if (product == null)
            {
                throw new ArgumentException("Invalid product ID");
            }
            CartItem existingItem = items.FirstOrDefault(i => i.ProductID == productId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                items.Add(new CartItem(productId, quantity, product.Price));
            }
        }

        public void UpdateQuantity(string productId, int quantity)
        {
            if (quantity < 0)
            {
                RemoveItem(productId);
                return;
            }

            CartItem existingItem = items.FirstOrDefault(i => i.ProductID == productId);
            if (existingItem != null)
            {
                if (quantity <= 0)
                {
                    items.Remove(existingItem);
                }
                else
                {
                    existingItem.Quantity = quantity;
                }
            }
        }

        public void RemoveItem(string productId)
        {
            items.RemoveAll(item => item.ProductID == productId);
        }

        public void Clear()
        {
            items.Clear();
        }

        public bool IsEmpty()
        {
            return items.Count == 0;
        }

        public double GetTotalWeight()
        {
            double totalWeight = 0;
            foreach (CartItem item in items)
            {
                Product product = Inventory.GetProduct(item.ProductID);
                if (product != null)
                {
                    totalWeight += product.Weight * item.Quantity;
                }
            }
            return totalWeight;
        }
    }
}