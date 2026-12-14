using CSE445_Group_Project_Fall_2025.Store;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Assignment05
{
    public partial class Staff : Page
    {
        private ProductService service = new ProductService();
        protected void Page_Load(object sender, EventArgs e)
        {
            // retrieve the authentication/login cookie
            HttpCookie auth = Request.Cookies["OnlineStoreAuth"];

            // only staff users are allowed
            if (auth == null ||
                !string.Equals(auth["Role"], "Staff", StringComparison.OrdinalIgnoreCase))
            {
                // redirect to Login with role pre-selected
                Response.Redirect("~/Pages/Login%20Page/Login.aspx?role=Staff");
                return;
            }

            // show staff username
            if (!IsPostBack)
            {
                string userName = auth["UserName"];
                if (!string.IsNullOrEmpty(userName))
                {
                    lblWelcome.Text = $"Welcome, {userName}!";
                    lblWelcome.ForeColor = System.Drawing.Color.Yellow;
                }

                LoadDashboardMetrics();
                LoadInventoryGrid();
                LoadProductDropdowns();
                GenerateInventoryAlerts();
            }
        }

        private void LoadDashboardMetrics()
        {
            List<Product> products = Inventory.GetAllProducts();

            // Total products
            lblTotalProducts.Text = products.Count.ToString();

            // Total inventory value
            double totalValue = products.Sum(p => p.Price * p.StockQuantity);
            lblInventoryValue.Text = $"${totalValue:F2}";

            // Low stock count (5 or fewer)
            int lowStockCount = products.Count(p => p.StockQuantity > 0 && p.StockQuantity <= 5);
            lblLowStockCount.Text = lowStockCount.ToString();

            // Out of stock count
            int outOfStockCount = products.Count(p => p.StockQuantity == 0);
            lblOutOfStockCount.Text = outOfStockCount.ToString();
        }

        private void LoadInventoryGrid()
        {
            gvInventory.DataSource = Inventory.GetAllProducts();
            gvInventory.DataBind();
        }
        private void LoadProductDropdowns()
        {
            List<Product> products = Inventory.GetAllProducts();

            ddlRevenueProduct.DataSource = products;
            ddlRevenueProduct.DataTextField = "Name";
            ddlRevenueProduct.DataValueField = "ProductID";
            ddlRevenueProduct.DataBind();

            ddlShippingProduct.DataSource = products;
            ddlShippingProduct.DataTextField = "Name";
            ddlShippingProduct.DataValueField = "ProductID";
            ddlShippingProduct.DataBind();
        }

        private void GenerateInventoryAlerts()
        {
            List<Product> products = Inventory.GetAllProducts();
            string alerts = "<ul>";
            bool hasAlerts = false;

            foreach (Product product in products)
            {
                if (product.StockQuantity == 0)
                {
                    alerts += $"<li style='color: red;'><strong>OUT OF STOCK:</strong> {product.Name} (ID: {product.ProductID})</li>";
                    hasAlerts = true;
                }
                else if (product.StockQuantity <= 5)
                {
                    alerts += $"<li style='color: orange;'><strong>LOW STOCK:</strong> {product.Name} - Only {product.StockQuantity} units remaining</li>";
                    hasAlerts = true;
                }
            }

            alerts += "</ul>";

            if (hasAlerts)
            {
                lblInventoryAlerts.Text = alerts;
            }
            else
            {
                lblInventoryAlerts.Text = "<p style='color: green;'>All products are adequately stocked!</p>";
            }
        }

        protected void gvInventory_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Product product = (Product)e.Row.DataItem;

                // Find the stock quantity cell (index 4)
                TableCell stockCell = e.Row.Cells[4];

                if (product.StockQuantity == 0)
                {
                    stockCell.CssClass = "out-of-stock";
                    stockCell.Text += " (OUT)";
                }
                else if (product.StockQuantity <= 5)
                {
                    stockCell.CssClass = "low-stock";
                    stockCell.Text += " (LOW)";
                }
                else
                {
                    stockCell.CssClass = "good-stock";
                }
            }
        }

        protected void gvInventory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string productId = e.CommandArgument.ToString();

            if (e.CommandName == "UpdateStock")
            {
                // Find the row that triggered the command
                GridViewRow row = (GridViewRow)((Button)e.CommandSource).NamingContainer;

                // Get controls from the row
                TextBox txtRestockQty = (TextBox)row.FindControl("txtRestockQty");
                DropDownList ddlStockAction = (DropDownList)row.FindControl("ddlStockAction");

                if (txtRestockQty != null && ddlStockAction != null)
                {
                    try
                    {
                        int quantity = Convert.ToInt32(txtRestockQty.Text);
                        string action = ddlStockAction.SelectedValue;

                        Product product = Inventory.GetProduct(productId);
                        if (product == null)
                        {
                            // Show error message
                            return;
                        }

                        int currentStock = product.StockQuantity;
                        int newStock = currentStock;

                        switch (action)
                        {
                            case "add":
                                newStock = currentStock + quantity;
                                Inventory.RestoreStock(productId, quantity);
                                break;

                            case "remove":
                                newStock = Math.Max(0, currentStock - quantity); // Don't go below 0
                                if (Inventory.ReduceStock(productId, quantity))
                                {
                                    // Success
                                }
                                else
                                {
                                    // Not enough stock to remove
                                    newStock = currentStock;
                                }
                                break;

                            case "set":
                                // Set to exact value
                                int difference = quantity - currentStock;
                                if (difference > 0)
                                {
                                    Inventory.RestoreStock(productId, difference);
                                }
                                else if (difference < 0)
                                {
                                    Inventory.ReduceStock(productId, Math.Abs(difference));
                                }
                                newStock = quantity;
                                break;
                        }

                        // Refresh the display
                        LoadDashboardMetrics();
                        LoadInventoryGrid();
                        GenerateInventoryAlerts();
                    }
                    catch (Exception ex)
                    {
                        // Handle error - you could add a label to show error messages
                    }
                }
            }
        }

        protected void btnRefreshInventory_Click(object sender, EventArgs e)
        {
            LoadDashboardMetrics();
            LoadInventoryGrid();
            GenerateInventoryAlerts();
        }

        protected void btnCalculateRevenue_Click(object sender, EventArgs e)
        {
            try
            {
                string productId = ddlRevenueProduct.SelectedValue;
                int units = Convert.ToInt32(txtUnitsToSell.Text);
                string customerType = ddlRevenueCustomerType.SelectedValue;

                Product product = Inventory.GetProduct(productId);
                if (product == null)
                {
                    lblRevenueResult.Text = "Product not found!";
                    lblRevenueResult.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                // Calculate total with tax (8%)
                double totalWithTax = service.CalculateTotal(product.Price, units, 0.08);

                // Apply discount based on customer type
                double finalPrice = service.ApplyDiscount(totalWithTax, customerType);
                double discount = totalWithTax - finalPrice;

                // Calculate profit margin (assume 40% cost of goods)
                double costOfGoods = product.Price * units * 0.40;
                double profit = finalPrice - costOfGoods;
                double profitMargin = (profit / finalPrice) * 100;

                string result = $"<h3>Revenue Analysis for {product.Name}</h3>";
                result += $"<p><strong>Base Price:</strong> ${product.Price:F2} × {units} units = ${product.Price * units:F2}</p>";
                result += $"<p><strong>With Tax (8%):</strong> ${totalWithTax:F2}</p>";
                result += $"<p><strong>Customer Discount ({customerType}):</strong> -${discount:F2}</p>";
                result += $"<p><strong>Final Revenue:</strong> <span style='color: green; font-size: 1.3em;'>${finalPrice:F2}</span></p>";
                result += $"<p><strong>Estimated Cost of Goods:</strong> ${costOfGoods:F2}</p>";
                result += $"<p><strong>Estimated Profit:</strong> <span style='color: blue;'>${profit:F2}</span> ({profitMargin:F1}% margin)</p>";

                lblRevenueResult.Text = result;
                lblRevenueResult.ForeColor = System.Drawing.Color.Black;
            }
            catch (Exception ex)
            {
                lblRevenueResult.Text = "Error: " + ex.Message;
                lblRevenueResult.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnCalculateShipping_Click(object sender, EventArgs e)
        {
            try
            {
                string productId = ddlShippingProduct.SelectedValue;
                int quantity = Convert.ToInt32(txtShippingQty.Text);
                string zipCode = txtShippingZip.Text;

                Product product = Inventory.GetProduct(productId);
                if (product == null)
                {
                    lblShippingResult.Text = "Product not found!";
                    lblShippingResult.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                double totalWeight = product.Weight * quantity;
                double shippingCost = service.GetShippingCost(zipCode, totalWeight);

                string result = $"<h3>Shipping Analysis</h3>";
                result += $"<p><strong>Product:</strong> {product.Name}</p>";
                result += $"<p><strong>Quantity:</strong> {quantity} units</p>";
                result += $"<p><strong>Unit Weight:</strong> {product.Weight:F1} lbs</p>";
                result += $"<p><strong>Total Weight:</strong> {totalWeight:F1} lbs</p>";
                result += $"<p><strong>Destination:</strong> {zipCode}</p>";
                result += $"<p><strong>Shipping Cost:</strong> <span style='color: green; font-size: 1.3em;'>${shippingCost:F2}</span></p>";
                result += $"<p><strong>Cost per Unit:</strong> ${(shippingCost / quantity):F2}</p>";

                lblShippingResult.Text = result;
                lblShippingResult.ForeColor = System.Drawing.Color.Black;
            }
            catch (Exception ex)
            {
                lblShippingResult.Text = "Error: " + ex.Message;
                lblShippingResult.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            if (Request.Cookies["OnlineStoreAuth"] != null)
            {
                HttpCookie expired = new HttpCookie("OnlineStoreAuth");
                expired.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Add(expired);
            }

            lblWelcome.Text = string.Empty;
            Session.Clear();
            Response.Redirect("~/Pages/Default%20Page/Default.aspx");
        }

        protected void btnGoToMember_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Member%20Page/Member.aspx");
        }

        protected void btnReturnHome_Click(object sender, EventArgs e)
        {
            // return to homepage
            Response.Redirect("~/Pages/Default%20Page/Default.aspx");
        }
    }
}