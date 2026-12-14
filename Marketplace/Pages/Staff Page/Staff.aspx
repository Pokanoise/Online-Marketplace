<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Staff.aspx.cs" Inherits="Assignment05.Staff" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Staff Dashboard</title>
    <link href="~/Style/Styles.css" rel="stylesheet" type="text/css" />
    <style>
        .dashboard-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
            gap: 20px;
            margin: 20px 0;
        }
        .dashboard-card {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 20px;
            border-radius: 10px;
            text-align: center;
        }
        .dashboard-card h3 {
            margin: 0 0 10px 0;
            color: white;
        }
        .dashboard-value {
            font-size: 2.5em;
            font-weight: bold;
            margin: 10px 0;
        }
        .inventory-table {
            width: 100%;
            border-collapse: collapse;
        }
        .inventory-table th, .inventory-table td {
            padding: 12px;
            text-align: left;
            border-bottom: 1px solid #ddd;
        }
        .inventory-table th {
            background-color: #4CAF50;
            color: white;
        }
        .inventory-table tr:hover {
            background-color: #f5f5f5;
        }
        .low-stock {
            color: #ff9800;
            font-weight: bold;
        }
        .out-of-stock {
            color: #f44336;
            font-weight: bold;
        }
        .good-stock {
            color: #4CAF50;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <!-- Header -->
            <div class="section">
                <h1>Staff Management Dashboard</h1>
                <asp:Label ID="lblWelcome" runat="server" Font-Bold="true" ForeColor="Blue" />
                <div style="float: right;">
                    <!-- Return Home -->
                    <asp:Button ID="btnReturnHome" runat="server" 
                        Text="Return to Home" 
                        CssClass="button" 
                        OnClick="btnReturnHome_Click" />
                    <!-- Toggle Member View -->
                    <asp:Button ID="btnGoToMember" runat="server"
                        Text="Toggle Member View"
                        CssClass="button"
                        OnClick="btnGoToMember_Click" />
                    <!-- Logout -->
                    <asp:Button ID="btnLogout" runat="server" Text="Logout"
                        OnClick="btnLogout_Click" CssClass="button" />
                </div>
                <div style="clear: both;"></div>
            </div>

            <!-- Dashboard Metrics -->
            <div class="section">
                <h2>Overview</h2>
                <div class="dashboard-grid">
                    <div class="dashboard-card">
                        <h3>Total Products</h3>
                        <div class="dashboard-value">
                            <asp:Label ID="lblTotalProducts" runat="server" />
                        </div>
                    </div>
                    <div class="dashboard-card" style="background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);">
                        <h3>Total Inventory Value</h3>
                        <div class="dashboard-value">
                            <asp:Label ID="lblInventoryValue" runat="server" />
                        </div>
                    </div>
                    <div class="dashboard-card" style="background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);">
                        <h3>Low Stock Items</h3>
                        <div class="dashboard-value">
                            <asp:Label ID="lblLowStockCount" runat="server" />
                        </div>
                    </div>
                    <div class="dashboard-card" style="background: linear-gradient(135deg, #43e97b 0%, #38f9d7 100%);">
                        <h3>Out of Stock</h3>
                        <div class="dashboard-value">
                            <asp:Label ID="lblOutOfStockCount" runat="server" />
                        </div>
                    </div>
                </div>
            </div>

            <!-- Inventory Management -->
            <div class="section">
                <h2>Inventory Management</h2>
                <asp:Button ID="btnRefreshInventory" runat="server" Text="Refresh Data" 
                    OnClick="btnRefreshInventory_Click" CssClass="button" />

                <br /><br />
                <asp:GridView ID="gvInventory" runat="server" 
                    CssClass="inventory-table"
                    AutoGenerateColumns="False"
                    OnRowCommand="gvInventory_RowCommand"
                    OnRowDataBound="gvInventory_RowDataBound">
                    <Columns>
                        <asp:BoundField DataField="ProductID" HeaderText="Product ID" />
                        <asp:BoundField DataField="Name" HeaderText="Product Name" />
                        <asp:BoundField DataField="Category" HeaderText="Category" />
                        <asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="${0:F2}" />
                        <asp:BoundField DataField="StockQuantity" HeaderText="Stock" />
                        <asp:BoundField DataField="Weight" HeaderText="Weight (lbs)" DataFormatString="{0:F1}" />
                        <asp:TemplateField HeaderText="Stock Value">
                            <ItemTemplate>
                                $<%# String.Format("{0:F2}", Convert.ToDouble(Eval("Price")) * Convert.ToInt32(Eval("StockQuantity"))) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <div style="display: flex; gap: 5px; align-items: center;">
                                    <asp:TextBox ID="txtRestockQty" runat="server" 
                                        Text="10" 
                                        Width="50px" 
                                        style="text-align: center;" />
            
                                    <asp:DropDownList ID="ddlStockAction" runat="server" Width="100px">
                                        <asp:ListItem Value="add">Add Stock</asp:ListItem>
                                        <asp:ListItem Value="remove">Remove</asp:ListItem>
                                        <asp:ListItem Value="set">Set To</asp:ListItem>
                                    </asp:DropDownList>
            
                                    <asp:Button ID="btnUpdateStock" runat="server" 
                                        Text="Update" 
                                        CommandName="UpdateStock" 
                                        CommandArgument='<%# Eval("ProductID") %>'
                                        CssClass="button" 
                                        style="padding: 5px 10px;" />
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

            <!-- Revenue Calculator -->
            <div class="section">
                <h2>Revenue Calculator</h2>
                <p>Calculate potential revenue based on selling specific products</p>
                
                <table style="width: auto; border: none;">
                    <tr>
                        <td style="border: none;">Product:</td>
                        <td style="border: none;">
                            <asp:DropDownList ID="ddlRevenueProduct" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td style="border: none;">Units to Sell:</td>
                        <td style="border: none;">
                            <asp:TextBox ID="txtUnitsToSell" runat="server" Text="10" />
                        </td>
                    </tr>
                    <tr>
                        <td style="border: none;">Customer Type:</td>
                        <td style="border: none;">
                            <asp:DropDownList ID="ddlRevenueCustomerType" runat="server">
                                <asp:ListItem Value="regular">Regular (No Discount)</asp:ListItem>
                                <asp:ListItem Value="member" Selected="True">Member (10% off)</asp:ListItem>
                                <asp:ListItem Value="vip">VIP (20% off)</asp:ListItem>
                                <asp:ListItem Value="employee">Employee (30% off)</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>
                
                <br />
                <asp:Button ID="btnCalculateRevenue" runat="server" Text="Calculate Revenue" 
                    OnClick="btnCalculateRevenue_Click" CssClass="button" />
                
                <br /><br />
                <asp:Label ID="lblRevenueResult" runat="server" Font-Bold="true" />
            </div>

            <!-- Shipping Cost Analysis -->
            <div class="section">
                <h2>Shipping Cost Analysis</h2>
                <p>Calculate shipping costs for inventory distribution</p>
                
                <table style="width: auto; border: none;">
                    <tr>
                        <td style="border: none;">Product:</td>
                        <td style="border: none;">
                            <asp:DropDownList ID="ddlShippingProduct" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td style="border: none;">Quantity:</td>
                        <td style="border: none;">
                            <asp:TextBox ID="txtShippingQty" runat="server" Text="5" />
                        </td>
                    </tr>
                    <tr>
                        <td style="border: none;">Destination Zip:</td>
                        <td style="border: none;">
                            <asp:TextBox ID="txtShippingZip" runat="server" Text="85281" />
                        </td>
                    </tr>
                </table>
                
                <br />
                <asp:Button ID="btnCalculateShipping" runat="server" Text="Calculate Shipping Cost" 
                    OnClick="btnCalculateShipping_Click" CssClass="button" />
                
                <br /><br />
                <asp:Label ID="lblShippingResult" runat="server" Font-Bold="true" />
            </div>

            <!-- Inventory Alerts -->
            <div class="section">
                <h2>Inventory Alerts</h2>
                <asp:Label ID="lblInventoryAlerts" runat="server" />
            </div>

        </div>
    </form>
</body>
</html>