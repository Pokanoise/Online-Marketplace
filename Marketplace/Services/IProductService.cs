using System.ServiceModel;

namespace Assignment05
{
    [ServiceContract]
    public interface IProductService
    {
        // The serice operations are below

        [OperationContract]
        double CalculateTotal(double price, int quantity, double taxRate);  // Calculate total price including tax

        [OperationContract]
        double ApplyDiscount(double total, string customerType);            // Apply discount based on customer type

        [OperationContract]
        string CheckInventory(string productId, int requestedQuantity);     // Check if the requested quantity is available

        [OperationContract]
        double GetShippingCost(string zipCode, double weight);              // Calculate shipping cost based on location and weight
    }
}