using CSE445_Group_Project_Fall_2025.Store;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CSE445_Group_Project_Fall_2025.Store
{
    public class Inventory
    {
        private static Dictionary<string, Product> products;

        // Static constructor to initialize inventory
        static Inventory()
        {
            InitializeProducts();
        }

        private static void InitializeProducts()
        {
            products = new Dictionary<string, Product>
            {
                {
                    "TECH-001",
                    new Product(
                        "TECH-001",
                        "High-Performance Laptop",
                        "Intel i7, 16GB RAM, 512GB SSD",
                        "Electronics",
                        899.99,
                        4.5,
                        3,
                        "~/Store/Images/laptop.png"
                    )
                },
                {
                    "TECH-002",
                    new Product(
                        "TECH-002",
                        "Wireless Mouse",
                        "Ergonomic wireless mouse with USB receiver",
                        "Electronics",
                        29.99,
                        0.3,
                        50,
                        "~/Store/Images/mouse.png"
                    )
                },
                {
                    "TECH-003",
                    new Product(
                        "TECH-003",
                        "USB-C Hub (8-in-1)",
                        "Multi-port hub with HDMI, USB 3.0, SD card reader",
                        "Electronics",
                        49.99,
                        0.5,
                        30,
                        "~/Store/Images/hub.png"
                    )
                },
                {
                    "TECH-004",
                    new Product(
                        "TECH-004",
                        "Mechanical Gaming Keyboard",
                        "RGB backlit, Cherry MX switches",
                        "Electronics",
                        129.99,
                        2.8,
                        0,
                        "~/Store/Images/keyboard.png"
                    )
                },
                {
                    "TECH-005",
                    new Product(
                        "TECH-005",
                        "27-inch Monitor",
                        "4K UHD, IPS Panel, 144Hz",
                        "Electronics",
                        299.99,
                        12.5,
                        10,
                        "~/Store/Images/monitor.png"
                    )
                },
                {
                    "TECH-006",
                    new Product(
                        "TECH-006",
                        "Webcam HD 1080p",
                        "Full HD webcam with built-in microphone",
                        "Electronics",
                        79.99,
                        0.8,
                        40,
                        "~/Store/Images/webcam.png"
                    )
                }
            };
        }

        // Get all products
        public static List<Product> GetAllProducts()
        {
            return products.Values.ToList();
        }

        // Get product by ID
        public static Product GetProduct(string productId)
        {
            if (products.ContainsKey(productId))
            {
                return products[productId];
            }
            return null;
        }

        // Get products by category
        public static List<Product> GetProductsByCategory(string category)
        {
            return products.Values
                .Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Search products by name or description
        public static List<Product> SearchProducts(string searchTerm)
        {
            return products.Values
                .Where(p =>
                        p.Name?.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        p.Description?.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0
                    )

                .ToList();
        }

        // Check if product is in stock
        public static bool CheckStock(string productId, int quantity)
        {
            Product product = GetProduct(productId);
            return product != null && product.IsInStock(quantity);
        }

        // Get stock quantity
        public static int GetStockQuantity(string productId)
        {
            Product product = GetProduct(productId);
            return product?.StockQuantity ?? 0;
        }

        // Update stock (reduce when purchased)
        public static bool ReduceStock(string productId, int quantity)
        {
            Product product = GetProduct(productId);
            if (product != null && product.IsInStock(quantity))
            {
                product.ReduceStock(quantity);
                return true;
            }
            return false;
        }

        // Restore stock (when order is cancelled)
        public static void RestoreStock(string productId, int quantity)
        {
            Product product = GetProduct(productId);
            product?.RestoreStock(quantity);
        }

        // Get all categories
        public static List<string> GetCategories()
        {
            return products.Values
                .Select(p => p.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
        }
    }
}