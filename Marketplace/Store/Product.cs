using System;

namespace CSE445_Group_Project_Fall_2025.Store
{
    public class Product
    {
        // Product Descriptors
        public string ProductID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
        public double Weight { get; set; }
        public int StockQuantity { get; set; }
        public string ImageUrl { get; set; }

        public Product(string productId, string name, string description, string category,
                      double price, double weight, int stockQuantity, string imageUrl = "")
        {
            ProductID = productId;
            Name = name;
            Description = description;
            Category = category;
            Price = price;
            Weight = weight;
            StockQuantity = stockQuantity;
            ImageUrl = imageUrl;
        }

        public bool IsInStock(int requestedQuantity)
        {
            return StockQuantity >= requestedQuantity;
        }

        public void ReduceStock(int quantity)
        {
            if (IsInStock(quantity))
            {
                StockQuantity -= quantity;
            }
            else
            {
                throw new InvalidOperationException($"Insufficient stock for {Name}");
            }
        }

        public void RestoreStock(int quantity)
        {
            StockQuantity += quantity;
        }
    }
}