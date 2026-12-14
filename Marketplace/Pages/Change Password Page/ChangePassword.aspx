<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChangePassword.aspx.cs" Inherits="CSE445_Group_Project_Fall_2025.Pages.Change_Password_Page.ChangePassword" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Change Password</title>

    <!-- styling -->
    <link href="~/Style/Styles.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="section">
                <h1>Change Password</h1>
                <p>Use this page to update your password for an existing account.</p>

                <!-- Role selection -->
                <h3>Select role</h3>
                <asp:RadioButtonList ID="rblRole" runat="server"
                                     RepeatDirection="Horizontal">
                    <asp:ListItem Text="Member" Value="member" Selected="True" />
                    <asp:ListItem Text="Staff" Value="staff" />
                </asp:RadioButtonList>

                <br />

                <table style="width: auto; border: none;">
                    <tr>
                        <td style="border: none;">Username:</td>
                        <td style="border: none;">
                            <asp:TextBox ID="txtUsername" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td style="border: none;">Current password:</td>
                        <td style="border: none;">
                            <asp:TextBox ID="txtCurrentPassword" runat="server"
                                         TextMode="Password" />
                        </td>
                    </tr>
                    <tr>
                        <td style="border: none;">New password:</td>
                        <td style="border: none;">
                            <asp:TextBox ID="txtNewPassword" runat="server"
                                         TextMode="Password" />
                        </td>
                    </tr>
                    <tr>
                        <td style="border: none;">Confirm new password:</td>
                        <td style="border: none;">
                            <asp:TextBox ID="txtConfirmPassword" runat="server"
                                         TextMode="Password" />
                        </td>
                    </tr>
                </table>

                <br />

                <asp:Button ID="btnChangePassword" runat="server"
                            Text="Change Password"
                            CssClass="button"
                            OnClick="btnChangePassword_Click" />

                <asp:Button ID="btnBackToLogin" runat="server"
                            Text="Back to Login"
                            CssClass="button"
                            OnClick="btnBackToLogin_Click"
                            style="margin-left: 10px;" />

                <br /><br />

                <asp:Label ID="lblStatus" runat="server" />
            </div>
        </div>
    </form>
</body>
</html>
