<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Member.aspx.cs" Inherits="Assignment05.Member" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Shopping Portal - Member</title>
    <link href="~/Style/Styles.css" rel="stylesheet" type="text/css" />
    <style>
        .product-grid {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
            gap: 20px;
            margin: 20px 0;
        }
        .product-card {
            border: 1px solid #ddd;
            border-radius: 8px;
            padding: 15px;
            background: #0a0f1a;
            transition: box-shadow 0.3s;
        }
        .product-card:hover {
            box-shadow: 0 4px 8px rgba(0,0,0,0.1);
        }
        .product-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 10px;
        }
        .stock-badge {
            padding: 5px 10px;
            border-radius: 4px;
            font-size: 0.85em;
            font-weight: bold;
        }
        .in-stock {
            background: #d4edda;
            color: #155724;
        }
        .low-stock {
            background: #fff3cd;
            color: #856404;
        }
        .out-of-stock {
            background: #f8d7da;
            color: #721c24;
        }
        .price-tag {
            font-size: 1.5em;
            color: lawngreen;
            font-weight: bold;
        }
        .cart-summary-box {
            top: 20px;
            background: #0a0f1a;
            border: 2px solid #0066c0;
            border-radius: 8px;
            padding: 20px;
            margin-bottom: 20px;
        }
        .search-bar {
            width: 98%;
            padding: 10px;
            font-size: 1.1em;
            margin-bottom: 20px;
            border: 2px solid #ddd;
            border-radius: 4px;
        }

        /* Unified button style */
        .button {
            padding: 8px 15px;
            font-size: 1em;
            border-radius: 5px;
            background-color: #0066c0;
            color: white;
            border: none;
            cursor: pointer;
            height: 40px;
            margin-left: 5px;
        }

        .button:hover {
            background-color: #00509e;
        }
    </style>

    <!-- JavaScript for dynamic word count -->
    <script type="text/javascript">
        function updateWordCount() {
            var txt = document.getElementById('<%= txtFeedback.ClientID %>');
            var lbl = document.getElementById('<%= lblWordCount.ClientID %>');

            var words = txt.value.trim().split(/\s+/).filter(function (w) { return w.length > 0; });
            var count = words.length;

            // Limit to 500 words
            if (count > 500) {
                words = words.slice(0, 500);
                txt.value = words.join(" ");
                count = 500;
            }

            lbl.textContent = "Word Count: " + count + " / 500";
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <div class="container">
            <!-- Header -->
            <div class="section">
                <h1>Member Shopping Portal</h1>
                <asp:Label ID="lblWelcome" runat="server" Font-Bold="true" ForeColor="Blue" />
                <div style="float: right;">
                    <asp:Button ID="btnSwitchToStaff" runat="server"
                        Text="Switch to Staff Portal"
                        CssClass="button"
                        Visible="false"
                        OnClick="btnSwitchToStaff_Click" />
                    <asp:Button ID="btnReturnHome" runat="server" 
                        Text="Return to Home" 
                        CssClass="button" 
                        OnClick="btnReturnHome_Click" />
                    <asp:Button ID="btnLogout" runat="server" Text="Logout"
                        OnClick="btnLogout_Click" CssClass="button" />
                </div>
                <div style="clear: both;"></div>
            </div>

            <!-- Search Bar -->
            <div class="section">
                <asp:TextBox ID="txtSearch" runat="server" CssClass="search-bar" 
                    placeholder="Search products..." />
                <asp:Button ID="btnSearch" runat="server" Text="Search" 
                    OnClick="btnSearch_Click" CssClass="button" />
                <asp:Button ID="btnShowAll" runat="server" Text="Show All Products" 
                    OnClick="btnShowAll_Click" CssClass="button" />
                
                <br /><br />
                <label>Filter by Category: </label>
                <asp:DropDownList ID="ddlCategory" runat="server" AutoPostBack="true" 
                    OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
                </asp:DropDownList>
            </div>

            <!-- Shopping Cart Summary -->
            <div class="cart-summary-box">
                <h2>Your Cart</h2>
                <asp:Label ID="lblCartSummary" runat="server" Font-Size="Large" />
                <br /><br />
                <asp:Button ID="btnViewCart" runat="server" Text="View Cart Details" 
                    OnClick="btnViewCart_Click" CssClass="button" Visible="false" />
                <asp:Button ID="btnCheckout" runat="server" 
                    Text="Proceed to Checkout →" 
                    OnClick="btnCheckout_Click" 
                    CssClass="button" 
                    Visible="false"
                    style="background-color: #ff9900; font-weight: bold;" />
                <asp:Button ID="btnClearCart" runat="server" Text="Clear Cart" 
                    OnClick="btnClearCart_Click" CssClass="button" Visible="false" />
            </div>

            <!-- Product Listing -->
            <div class="section">
                <h2>Browse Products</h2>
                <asp:Label ID="lblProductCount" runat="server" />
                
               <asp:Repeater ID="rptProducts" runat="server" OnItemCommand="rptProducts_ItemCommand">
                    <HeaderTemplate>
                        <div class="product-grid">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <div class="product-card">
                            <div style="text-align: center; margin-bottom: 10px;">
                                <asp:Image ID="imgProduct" runat="server" 
                                           ImageUrl='<%# ResolveUrl(Eval("ImageUrl").ToString()) %>' 
                                           AlternateText='<%# Eval("Name") %>'
                                           style="max-width: 100%; height: 150px; object-fit: contain; border-radius: 5px;" />
                            </div>
            
                            <div class="product-header">
                                <h3><%# Eval("Name") %></h3>
                                <span class='<%# GetStockClass(Convert.ToInt32(Eval("StockQuantity"))) %>'>
                                    <%# GetStockLabel(Convert.ToInt32(Eval("StockQuantity"))) %>
                                </span>
                            </div>
            
                            <p><strong>ID:</strong> <%# Eval("ProductID") %></p>
                            <p><%# Eval("Description") %></p>
                            <p><strong>Category:</strong> <%# Eval("Category") %></p>
                            <p><strong>Weight:</strong> <%# Eval("Weight") %> lbs</p>
                            <p class="price-tag">$<%# String.Format("{0:F2}", Eval("Price")) %></p>
            
                            <div style="margin-top: 10px;">
                                <label>Qty: </label>
                                <asp:TextBox ID="txtQuantity" runat="server" Text="1" Width="50px" 
                                    style="text-align: center;" />
                                <asp:Button ID="btnAddToCart" runat="server" 
                                    Text="Add to Cart" 
                                    CommandName="AddToCart" 
                                    CommandArgument='<%# Eval("ProductID") %>'
                                    CssClass="button"
                                    Enabled='<%# Convert.ToInt32(Eval("StockQuantity")) > 0 %>' />
                            </div>
            
                            <asp:Label ID="lblStatus" runat="server" ForeColor="Green" />
                        </div>
                    </ItemTemplate>
                    <FooterTemplate>
                        </div>
                    </FooterTemplate>
                </asp:Repeater>
            </div>

            <!-- Checkout Section -->
            <div class="section" id="checkoutSection" runat="server" visible="false">
                <h2>Checkout</h2>

                <asp:UpdatePanel ID="upCheckout" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblCheckoutDetails" runat="server" />

                        <br /><br />
                        <h3>Shipping Information</h3>
                        <table style="width: auto; border: none;">
                            <tr>
                                <td style="border: none;">Zip Code:</td>
                                <td style="border: none;">
                                    <asp:TextBox ID="txtCheckoutZip" runat="server" Text="85281" />
                                </td>
                            </tr>
                        </table>

                        <br />
                        <asp:Button ID="btnCalculateTotal" runat="server" 
                                    Text="Calculate Total" 
                                    OnClick="btnCalculateTotal_Click" 
                                    CssClass="button" />

                        <asp:Button ID="btnPlaceOrder" runat="server" Text="Place Order" 
                                    OnClick="btnPlaceOrder_Click" CssClass="button" 
                                    style="background-color: #ff9900; font-weight: bold;" />

                       <asp:Button ID="btnContinueShopping" runat="server" 
                                    Text="⬆️ Continue Shopping" 
                                    CssClass="button"
                                    OnClientClick="window.scrollTo({ top: 0, behavior: 'smooth' }); return false;" />

                        <br /><br />
                        <asp:Label ID="lblOrderSummary" runat="server" Font-Bold="true" />
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnCalculateTotal" EventName="Click" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>

            <!-- Feedback Section -->
            <div class="section" style="margin-top: 40px;">
                <h3>Feedback</h3>

                <asp:TextBox ID="txtFeedback" runat="server"
                    TextMode="MultiLine"
                    Rows="5"
                    Columns="60"
                    CssClass="search-bar"
                    onkeyup="updateWordCount()"
                    placeholder="Write your feedback here (max 500 words)..." />

                <br />

                <asp:Label ID="lblWordCount" runat="server"
                           Text="Word Count: 0 / 500"
                           ForeColor="LightGreen"
                           Font-Size="Medium" />

                <br /><br />

                <asp:Button ID="btnSubmitFeedback" runat="server"
                            Text="Submit Feedback"
                            CssClass="button"
                            OnClick="btnSubmitFeedback_Click" />

                <br /><br />

                <asp:Label ID="lblFeedbackMessage" runat="server"
                           ForeColor="Yellow" />
            </div>
        </div>
    </form>
</body>
</html>