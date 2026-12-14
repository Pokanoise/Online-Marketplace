using System;

namespace Assignment05
{
    public class ProductService : IProductService
    {
        // Calculate total price including tax
        public double CalculateTotal(double price, int quantity, double taxRate)
        {
            if (price < 0 || quantity < 0 || taxRate < 0)
            {
                throw new ArgumentException("Price, quantity, and tax rate must be positive");
            }

            double subtotal = price * quantity;
            double tax = subtotal * taxRate;
            return Math.Round(subtotal + tax, 2);
        }

        // Apply discount based on customer type
        public double ApplyDiscount(double total, string customerType)
        {
            if (total < 0)
            {
                throw new ArgumentException("Total must be positive");
            }

            customerType = customerType?.ToLower() ?? "regular";

            switch (customerType)
            {
                case "vip":
                    return Math.Round(total * 0.80, 2); // 20% off
                case "member":
                    return Math.Round(total * 0.90, 2); // 10% off
                case "employee":
                    return Math.Round(total * 0.70, 2); // 30% off
                default:
                    return total; // No discount
            }
        }

        // Check if product is in stock
        public string CheckInventory(string productId, int requestedQuantity)
        {
            // Simulate inventory check
            Random random = new Random();
            int availableStock = random.Next(0, 100);

            if (availableStock >= requestedQuantity)
            {
                return $"✓ In Stock! Product {productId}: {availableStock} units available. You can order {requestedQuantity} units.";
            }
            else if (availableStock > 0)
            {
                return $"⚠ Limited Stock! Product {productId}: Only {availableStock} units available. You requested {requestedQuantity}.";
            }
            else
            {
                return $"✗ Out of Stock! Product {productId} is currently unavailable.";
            }
        }

        // Calculate shipping cost based on zip code and weight
        public double GetShippingCost(string zipCode, double weight)
        {
            if (weight <= 0)
            {
                return 0;
            }

            // Base shipping cost
            double baseCost = 5.00;

            // Weight-based cost ($0.50 per pound)
            double weightCost = weight * 0.50;

            // Zone-based cost (first digit of zip code)
            double zoneCost = 0;
            if (!string.IsNullOrEmpty(zipCode) && zipCode.Length >= 1)
            {
                char firstDigit = zipCode[0];
                if (char.IsDigit(firstDigit))
                {
                    int zone = int.Parse(firstDigit.ToString());
                    zoneCost = zone * 1.5; // $1.50 per zone
                }
            }

            return Math.Round(baseCost + weightCost + zoneCost, 2);
        }
    }
}