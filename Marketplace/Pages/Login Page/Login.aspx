<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="CSE445_Group_Project_Fall_2025.Pages.Login_Page.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login - Online Store</title>
    <!-- styling -->
    <link href="~/Style/Styles.css" rel="stylesheet" type="text/css" />
</head>
<body id="bodyTag" runat="server">
    <form id="form1" runat="server">
        <div class="container">
            <!-- Page header -->
            <h1>Login</h1>

            <!-- Login panel -->
            <div class="section">
                <h2>Sign in to continue</h2>

                <asp:Label ID="lblRolePrompt" runat="server" Text="Select role:" />
                <br />
                <asp:RadioButtonList ID="rblRole" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Text="Member" Value="Member" Selected="True" />
                    <asp:ListItem Text="Staff" Value="Staff" />
                </asp:RadioButtonList>
                <br />

                <asp:Label ID="lblUserName" runat="server" Text="Username:" />
                <br />
                <asp:TextBox ID="txtUserName" runat="server" Width="220px" />
                <br /><br />

                <asp:Label ID="lblPassword" runat="server" Text="Password:" />
                <br />
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" Width="220px" />
                <br /><br />

                <asp:Button ID="btnLogin" runat="server"
                            Text="Login"
                            CssClass="button"
                            OnClick="btnLogin_Click" />

                <asp:Button ID="btnCancel" runat="server"
                            Text="Back to Home"
                            CssClass="button"
                            OnClick="btnCancel_Click" />
                <br /><br />

                <!-- New user registration link -->
                <p>
                    New here?
                    <asp:HyperLink ID="lnkRegister" runat="server"
                        NavigateUrl="~/Pages/Register Page/Register.aspx">
                        Register as a new Member
                    </asp:HyperLink>
                </p>

                <!-- Change Password link -->
                <p>
                    Want to change your password?
                    <asp:HyperLink ID="lnkChangePassword" runat="server"
                        NavigateUrl="~/Pages/Change Password Page/ChangePassword.aspx">
                        Change your password here
                    </asp:HyperLink>
                </p>

                <br />

                <asp:Label ID="lblMessage" runat="server"
                           ForeColor="Red"
                           Font-Bold="true" />
            </div>
        </div>
    </form>
</body>
</html>