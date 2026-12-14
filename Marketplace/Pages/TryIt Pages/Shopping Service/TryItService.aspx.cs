using System;
using System.Web.UI;

namespace Assignment05
{
    public partial class TryItService : Page
    {
        // Create instance of the service
        private ProductService service = new ProductService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Display service URL
                string baseUrl = Request.Url.GetLeftPart(UriPartial.Authority);
                lblServiceURL.Text = baseUrl + "/ProductService.svc";
            }
        }

        // Test CalculateTotal operation
        protected void btnCalculateTotal_Click(object sender, EventArgs e)
        {
            try
            {
                double price = Convert.ToDouble(txtPrice.Text);
                int quantity = Convert.ToInt32(txtQuantity.Text);
                double taxRate = Convert.ToDouble(txtTaxRate.Text);

                double total = service.CalculateTotal(price, quantity, taxRate);

                lblTotalResult.Text = $"Total (including tax): ${total:F2}";
                lblTotalResult.ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception ex)
            {
                lblTotalResult.Text = "Error: " + ex.Message;
                lblTotalResult.ForeColor = System.Drawing.Color.Red;
            }
        }

        // Test ApplyDiscount operation
        protected void btnApplyDiscount_Click(object sender, EventArgs e)
        {
            try
            {
                double amount = Convert.ToDouble(txtDiscountAmount.Text);
                string customerType = ddlCustomerType.SelectedValue;

                double discountedPrice = service.ApplyDiscount(amount, customerType);
                double savings = amount - discountedPrice;

                lblDiscountResult.Text = $"Original: ${amount:F2}, Discounted: ${discountedPrice:F2}, You Save: ${savings:F2}";
                lblDiscountResult.ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception ex)
            {
                lblDiscountResult.Text = "Error: " + ex.Message;
                lblDiscountResult.ForeColor = System.Drawing.Color.Red;
            }
        }

        // Test CheckInventory operation
        protected void btnCheckInventory_Click(object sender, EventArgs e)
        {
            try
            {
                string productId = txtProductID.Text;
                int requestedQty = Convert.ToInt32(txtRequestedQty.Text);

                string result = service.CheckInventory(productId, requestedQty);

                lblInventoryResult.Text = result;

                if (result.Contains("✓"))
                    lblInventoryResult.ForeColor = System.Drawing.Color.Green;
                else if (result.Contains("⚠"))
                    lblInventoryResult.ForeColor = System.Drawing.Color.Orange;
                else
                    lblInventoryResult.ForeColor = System.Drawing.Color.Red;
            }
            catch (Exception ex)
            {
                lblInventoryResult.Text = "Error: " + ex.Message;
                lblInventoryResult.ForeColor = System.Drawing.Color.Red;
            }
        }

        // Test GetShippingCost operation
        protected void btnGetShipping_Click(object sender, EventArgs e)
        {
            try
            {
                string zipCode = txtZipCode.Text;
                double weight = Convert.ToDouble(txtWeight.Text);

                double shippingCost = service.GetShippingCost(zipCode, weight);

                lblShippingResult.Text = $"Shipping Cost: ${shippingCost:F2} (Zip: {zipCode}, Weight: {weight} lbs)";
                lblShippingResult.ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception ex)
            {
                lblShippingResult.Text = "Error: " + ex.Message;
                lblShippingResult.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnBackToHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Default%20Page/Default.aspx");
        }
    }
}