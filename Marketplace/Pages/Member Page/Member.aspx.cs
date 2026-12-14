using CSE445_Group_Project_Fall_2025.Store;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Assignment05
{
    public partial class Member : Page
    {
        private ProductService service = new ProductService();
        private ShoppingCart cart;
        private 
        protected void Page_Load(object sender, EventArgs e)
        {
            // Authentication check
            HttpCookie auth = Request.Cookies["OnlineStoreAuth"];
            if (auth == null ||
                !(auth["Role"].Equals("Member", StringComparison.OrdinalIgnoreCase) ||
                  auth["Role"].Equals("Staff", StringComparison.OrdinalIgnoreCase)))
            {
                Response.Redirect("~/Pages/Login%20Page/Login.aspx?role=Member");
                return;
            }


            // Get or create shopping cart
            if (Session["ShoppingCart"] == null)
            {
                Session["ShoppingCart"] = new ShoppingCart();
            }
            cart = (ShoppingCart)Session["ShoppingCart"];

            if (!IsPostBack)
            {
                string userName = auth["UserName"];
                if (!string.IsNullOrEmpty(userName))
                {
                    lblWelcome.Text = $"Welcome back, {userName}! 🎉 Enjoy your 10% Member Discount!";
                    lblWelcome.ForeColor = System.Drawing.Color.Yellow;
                }

                if (auth["Role"].Equals("Staff", StringComparison.OrdinalIgnoreCase))
                {
                    btnSwitchToStaff.Visible = true;
                }


                LoadCategories();
                LoadProducts();
            }

            UpdateCartDisplay();
        }

        private void LoadCategories()
        {
            ddlCategory.Items.Clear();
            ddlCategory.Items.Add(new ListItem("All Categories", ""));

            foreach (string category in Inventory.GetCategories())
            {
                ddlCategory.Items.Add(new ListItem(category, category));
            }
        }

        private void LoadProducts(string category = "", string searchTerm = "")
        {
            List<Product> products;

            if (!string.IsNullOrEmpty(searchTerm))
            {
                products = Inventory.SearchProducts(searchTerm);
            }
            else if (!string.IsNullOrEmpty(category))
            {
                products = Inventory.GetProductsByCategory(category);
            }
            else
            {
                products = Inventory.GetAllProducts();
            }

            rptProducts.DataSource = products;
            rptProducts.DataBind();

            lblProductCount.Text = $"Showing {products.Count} product(s)";
        }

        // Helper methods for stock display
        protected string GetStockClass(int stockQuantity)
        {
            if (stockQuantity == 0) return "stock-badge out-of-stock";
            if (stockQuantity <= 5) return "stock-badge low-stock";
            return "stock-badge in-stock";
        }

        protected string GetStockLabel(int stockQuantity)
        {
            if (stockQuantity == 0) return "Out of Stock";
            if (stockQuantity <= 5) return $"Only {stockQuantity} left!";
            return $"In Stock ({stockQuantity})";
        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProducts(ddlCategory.SelectedValue);
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadProducts("", txtSearch.Text);
        }

        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlCategory.SelectedIndex = 0;
            LoadProducts();
        }

        protected void rptProducts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "AddToCart")
            {
                string productId = e.CommandArgument.ToString();

                // Find the quantity textbox in this item
                TextBox txtQty = e.Item.FindControl("txtQuantity") as TextBox;
                Label lblStatus = e.Item.FindControl("lblStatus") as Label;

                int quantity = 1;
                if (txtQty != null)
                {
                    int.TryParse(txtQty.Text, out quantity);
                }

                try
                {
                    Product product = Inventory.GetProduct(productId);
                    if (product == null)
                    {
                        if (lblStatus != null)
                        {
                            lblStatus.Text = "Product not found!";
                            lblStatus.ForeColor = System.Drawing.Color.Red;
                        }
                        return;
                    }

                    // Check inventory
                    string inventoryCheck = service.CheckInventory(productId, quantity);

                    if (inventoryCheck.Contains("✓"))
                    {
                        cart.AddItem(productId, quantity);
                        if (lblStatus != null)
                        {
                            lblStatus.Text = $"✓ Added to cart!";
                            lblStatus.ForeColor = System.Drawing.Color.Green;
                        }
                        UpdateCartDisplay();
                    }
                    else
                    {
                        if (lblStatus != null)
                        {
                            lblStatus.Text = inventoryCheck;
                            lblStatus.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (lblStatus != null)
                    {
                        lblStatus.Text = "Error: " + ex.Message;
                        lblStatus.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }
        }

        private void UpdateCartDisplay()
        {
            if (cart.IsEmpty())
            {
                lblCartSummary.Text = "Your cart is empty";
                btnViewCart.Visible = false;
                btnCheckout.Visible = false;
                btnClearCart.Visible = false;
            }
            else
            {
                int totalItems = cart.GetTotalItems();
                double subtotal = cart.GetSubtotal();

                lblCartSummary.Text = $"<strong>{totalItems}</strong> item(s)<br/>Subtotal: <strong>${subtotal:F2}</strong>";
                btnViewCart.Visible = true;
                btnCheckout.Visible = true;
                btnClearCart.Visible = true;
            }
        }

        protected void btnViewCart_Click(object sender, EventArgs e)
        {
            string cartDetails = "<h3>Cart Contents:</h3><table border='1' cellpadding='10'>";
            cartDetails += "<tr><th>Product</th><th>Price</th><th>Qty</th><th>Subtotal</th></tr>";

            foreach (CartItem item in cart.GetItems())
            {
                Product product = Inventory.GetProduct(item.ProductID);
                if (product != null)
                {
                    double itemTotal = item.GetSubtotal();
                    cartDetails += $"<tr><td>{product.Name}</td><td>${product.Price:F2}</td>" +
                                  $"<td>{item.Quantity}</td><td>${itemTotal:F2}</td></tr>";
                }
            }

            cartDetails += $"<tr><td colspan='3' align='right'><strong>Subtotal:</strong></td>" +
                          $"<td><strong>${cart.GetSubtotal():F2}</strong></td></tr>";
            cartDetails += "</table>";

            lblCheckoutDetails.Text = cartDetails;
            checkoutSection.Visible = true;

            ScriptManager.RegisterStartupScript(this, this.GetType(), "scroll",
                "document.getElementById('" + checkoutSection.ClientID + "').scrollIntoView({behavior:'smooth'});", true);
        }

        protected void btnCheckout_Click(object sender, EventArgs e)
        {
            btnViewCart_Click(sender, e); // show cart and scroll
        }


        protected void btnContinueShopping_Click(object sender, EventArgs e)
        {
            checkoutSection.Visible = false;
        }

        protected void btnClearCart_Click(object sender, EventArgs e)
        {
            cart.Clear();
            UpdateCartDisplay();
            checkoutSection.Visible = false;
            lblCheckoutDetails.Text = "";
            lblOrderSummary.Text = "Cart cleared!";
        }

        protected void btnCalculateTotal_Click(object sender, EventArgs e)
        {
            if (cart.IsEmpty())
            {
                lblOrderSummary.Text = "<span style='color:#ff6666; font-weight:bold;'>Your cart is empty!</span>";
                return;
            }

            try
            {
                string orderSummary = "<div style='background-color:#0a0f1a; color:#e0e0e0; border:1px solid #0066c0; padding:15px; border-radius:8px; font-family:Arial, sans-serif;'>";
                orderSummary += "<h3 style='color:#ffd700;'>🧾 Order Summary</h3>";

                double subtotalWithTax = 0;

                foreach (CartItem item in cart.GetItems())
                {
                    Product product = Inventory.GetProduct(item.ProductID);
                    if (product != null)
                    {
                        double itemTotal = service.CalculateTotal(product.Price, item.Quantity, 0.08);
                        subtotalWithTax += itemTotal;
                    }
                }

                double discountedTotal = service.ApplyDiscount(subtotalWithTax, "member");
                double savings = subtotalWithTax - discountedTotal;

                double totalWeight = cart.GetTotalWeight();
                double shippingCost = service.GetShippingCost(txtCheckoutZip.Text, totalWeight);

                double finalTotal = discountedTotal + shippingCost;

                orderSummary += $"<p><strong>Subtotal (8% tax):</strong> ${subtotalWithTax:F2}</p>";
                orderSummary += $"<p><strong>Member Discount (10%):</strong> <span style='color:#00ccff;'>-${savings:F2}</span></p>";
                orderSummary += $"<p><strong>Shipping to {txtCheckoutZip.Text}:</strong> ${shippingCost:F2}</p>";
                orderSummary += $"<p><strong>Total Weight:</strong> {totalWeight:F1} lbs</p>";
                orderSummary += $"<h2 style='color:#ff9900;'>TOTAL: ${finalTotal:F2}</h2>";
                orderSummary += "</div>";

                lblOrderSummary.Text = orderSummary;

                UpdateCartDisplay();

                // Smooth scroll to checkout section
                ScriptManager.RegisterStartupScript(this, GetType(), "scrollToCheckout",
                    $"document.getElementById('{checkoutSection.ClientID}').scrollIntoView({{behavior:'smooth', block:'start'}});", true);
            }
            catch (Exception ex)
            {
                lblOrderSummary.Text = $"<span style='color:#ff6666; font-weight:bold;'>Error: {ex.Message}</span>";
            }
        }



        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (cart == null || cart.IsEmpty())
            {
                lblOrderSummary.Text = "Your cart is empty!";
                lblOrderSummary.ForeColor = System.Drawing.Color.Red;
                return;
            }

            bool stockIssue = false;
            foreach (CartItem item in cart.GetItems())
            {
                Product product = Inventory.GetProduct(item.ProductID);
                if (product == null || !product.IsInStock(item.Quantity))
                {
                    stockIssue = true;
                    lblOrderSummary.Text = $"❌ Insufficient stock for {product?.Name ?? item.ProductID}";
                    lblOrderSummary.ForeColor = System.Drawing.Color.Red;
                    break;
                }
            }

            if (!stockIssue)
            {
                // Reduce stock for each item
                foreach (CartItem item in cart.GetItems())
                {
                    Inventory.ReduceStock(item.ProductID, item.Quantity);
                }

                // Clear cart
                cart.Clear();
                UpdateCartDisplay();

                // Refresh product repeater so stock changes appear
                rptProducts.DataSource = Inventory.GetAllProducts();
                rptProducts.DataBind();

                // Show confirmation
                lblOrderSummary.Text = "<h2 style='color: green;'>✓ Order Placed Successfully!</h2>" +
                                       "<p>Thank you for your order! You will receive a confirmation email shortly.</p>" +
                                       "<p>Order Number: #" + DateTime.Now.Ticks.ToString().Substring(0, 8) + "</p>";
                lblOrderSummary.ForeColor = System.Drawing.Color.Yellow;

                // Smooth scroll to confirmation
                ScriptManager.RegisterStartupScript(this, this.GetType(), "scroll",
                    "document.getElementById('" + lblOrderSummary.ClientID + "').scrollIntoView({behavior:'smooth'});", true);
            }
        }

        protected void txtFeedback_TextChanged(object sender, EventArgs e)
        {
            string text = txtFeedback.Text.Trim();

            // Count words locally (no service needed)
            int totalWords = 0;

            if (!string.IsNullOrWhiteSpace(text))
            {
                totalWords = text
                    .Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                    .Length;
            }

            // Update label
            lblWordCount.Text = $"Word Count: {totalWords} / 500";

            if (totalWords > 500)
            {
                lblWordCount.ForeColor = System.Drawing.Color.Red;
                lblWordCount.Text += " (Too long!)";
            }
            else
            {
                lblWordCount.ForeColor = System.Drawing.Color.LightGreen;
            }
        }


        protected void btnSubmitFeedback_Click(object sender, EventArgs e)
        {
            string text = txtFeedback.Text.Trim();

            int wordCount = 0;
            if (!string.IsNullOrWhiteSpace(text))
            {
                wordCount = text
                    .Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                    .Length;
            }

            if (wordCount > 500)
            {
                lblFeedbackMessage.ForeColor = System.Drawing.Color.Red;
                lblFeedbackMessage.Text = "Feedback too long. Please reduce to 500 words or less.";
                return;
            }

            // 🔥 SAVE FEEDBACK HERE (database, file, email, whatever you want)

            lblFeedbackMessage.ForeColor = System.Drawing.Color.LightGreen;
            lblFeedbackMessage.Text = "Thank you! Your feedback has been submitted.";
        }

        protected void btnSwitchToStaff_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Staff%20Page/Staff.aspx");
        }

        protected void btnReturnHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Default%20Page/Default.aspx");
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            if (Request.Cookies["OnlineStoreAuth"] != null)
            {
                HttpCookie expired = new HttpCookie("OnlineStoreAuth");
                expired.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Add(expired);
            }

            Session.Clear();
            Response.Redirect("~/Pages/Default%20Page/Default.aspx");
        }
    }
}