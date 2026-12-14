<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TryItService.aspx.cs" Inherits="Assignment05.TryItService" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Product Service - TryIt</title>
    <link href="~/Style/Styles.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>Product Service - TryIt Page</h1>

            <div class="section">
                <h2>About This Service</h2>
                <p><strong>Service Type:</strong> WCF Web Service (.svc)</p>
                <p><strong>Service URL:</strong> <asp:Label ID="lblServiceURL" runat="server"></asp:Label></p>
                <p><strong>Operations Available:</strong></p>
                <ul>
                    <li><strong>CalculateTotal</strong> - Calculate price with tax</li>
                    <li><strong>ApplyDiscount</strong> - Apply discount based on customer type</li>
                    <li><strong>CheckInventory</strong> - Check product availability</li>
                    <li><strong>GetShippingCost</strong> - Calculate shipping cost</li>
                </ul>
            </div>

            <!-- Operation 1: Calculate Total -->
            <div class="section">
                <h2>1. Calculate Total (with Tax)</h2>
                <p><strong>Description:</strong> Calculates total price including tax</p>
                
                <table style="width: auto; border: none;">
                    <tr>
                        <td style="border: none;">Price ($):</td>
                        <td style="border: none;">
                            <asp:TextBox ID="txtPrice" runat="server" Text="100.00"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="border: none;">Quantity:</td>
                        <td style="border: none;">
                            <asp:TextBox ID="txtQuantity" runat="server" Text="2"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="border: none;">Tax Rate:</td>
                        <td style="border: none;">
                            <asp:TextBox ID="txtTaxRate" runat="server" Text="0.08"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                
                <asp:Button ID="btnCalculateTotal" runat="server" Text="Calculate Total" 
                    OnClick="btnCalculateTotal_Click" CssClass="button" />
                <br /><br />
                <strong>Result:</strong> <asp:Label ID="lblTotalResult" runat="server" ForeColor="Blue"></asp:Label>
            </div>

            <!-- Operation 2: Apply Discount -->
            <div class="section discount-section">

                <div class="discount-left">
                    <h2>2. Apply Discount</h2>
                    <p><strong>Description:</strong> Apply discount based on customer type.</p>

                    <table style="width: auto; border: none;">
                        <tr>
                            <td style="border: none;">Total Amount ($):</td>
                            <td style="border: none;">
                                <asp:TextBox ID="txtDiscountAmount" runat="server" Text="216.00"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td style="border: none;">Customer Type:</td>
                            <td style="border: none;">
                                <asp:DropDownList ID="ddlCustomerType" runat="server">
                                    <asp:ListItem Value="regular">Regular</asp:ListItem>
                                    <asp:ListItem Value="member" Selected="True">Member</asp:ListItem>
                                    <asp:ListItem Value="vip">VIP</asp:ListItem>
                                    <asp:ListItem Value="employee">Employee</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                    </table>

                    <asp:Button ID="btnApplyDiscount" runat="server" Text="Apply Discount"
                        OnClick="btnApplyDiscount_Click" CssClass="button" />

                    <br /><br />
                    <strong>Result:</strong>
                    <asp:Label ID="lblDiscountResult" runat="server" ForeColor="Blue"></asp:Label>
                </div>

                <!-- RIGHT SIDEBAR WITH DISCOUNTS -->
                <div class="discount-info-box">
                    <h3>Discount Rates</h3>
                    <ul>
                        <li><strong>Regular:</strong> No discount</li>
                        <li><strong>Member:</strong> 10% off</li>
                        <li><strong>VIP:</strong> 20% off</li>
                        <li><strong>Employee:</strong> 30% off</li>
                    </ul>
                </div>

            </div>

            <!-- Operation 3: Check Inventory -->
            <div class="section">
                <h2>3. Check Inventory</h2>
                <p><strong>Description:</strong> Check if product is in stock</p>
                
                <table style="width: auto; border: none;">
                    <tr>
                        <td style="border: none;">Product ID:</td>
                        <td style="border: none;">
                            <asp:TextBox ID="txtProductID" runat="server" Text="TECH-001"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="border: none;">Requested Quantity:</td>
                        <td style="border: none;">
                            <asp:TextBox ID="txtRequestedQty" runat="server" Text="5"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                
                <asp:Button ID="btnCheckInventory" runat="server" Text="Check Inventory" 
                    OnClick="btnCheckInventory_Click" CssClass="button" />
                <br /><br />
                <strong>Result:</strong> <asp:Label ID="lblInventoryResult" runat="server" ForeColor="Blue"></asp:Label>
            </div>

            <!-- Operation 4: Get Shipping Cost -->
            <div class="section">
                <h2>4. Get Shipping Cost</h2>
                <p><strong>Description:</strong> Calculate shipping cost based on zip code and weight</p>
                
                <table style="width: auto; border: none;">
                    <tr>
                        <td style="border: none;">Zip Code:</td>
                        <td style="border: none;">
                            <asp:TextBox ID="txtZipCode" runat="server" Text="85281"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="border: none;">Weight (lbs):</td>
                        <td style="border: none;">
                            <asp:TextBox ID="txtWeight" runat="server" Text="10.5"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                
                <asp:Button ID="btnGetShipping" runat="server" Text="Calculate Shipping" 
                    OnClick="btnGetShipping_Click" CssClass="button" />
                <br /><br />
                <strong>Result:</strong> <asp:Label ID="lblShippingResult" runat="server" ForeColor="Blue"></asp:Label>
            </div>

            <!-- Back Button -->
            <div class="section">
                <asp:Button ID="btnBackToHome" runat="server" Text="← Back to Home" 
                    OnClick="btnBackToHome_Click" CssClass="button" />
            </div>

        </div>
    </form>
</body>
</html>