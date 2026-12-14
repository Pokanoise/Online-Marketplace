<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TryItPasswordStrength.aspx.cs" Inherits="CSE445_Group_Project_Fall_2025.Pages.TryIt_Pages.PasswordStrength.TryItPasswordStrength" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Password Strength - TryIt</title>
    <!-- styling -->
    <link href="~/Style/Styles.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript">
        function togglePasswordVisibility(chk, txtId) {
            var txt = document.getElementById(txtId);
            if (txt) {
                txt.type = chk.checked ? "text" : "password";
            }
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">

        <div class="container">
            <!-- Page title -->
            <h1>Password Strength - TryIt Page</h1>

            <!-- About section -->
            <div class="section">
                <h2>About This Service</h2>
                <p><strong>Service Type:</strong> WCF Web Service (.svc)</p>
                <p>
                    <strong>Description:</strong>
                    This TryIt page demonstrates a remote password strength web service.
                </p>
            </div>

            <!-- Test section -->
            <div class="section">
                <h2>Test the Password Strength Service</h2>

                <asp:Label ID="lblPrompt" runat="server" Text="Enter a password:" />
                <br />
                <asp:TextBox ID="txtPassword"
                             runat="server"
                             TextMode="Password"
                             Width="250px"
                             ClientIDMode="Static" />
                <br />
                
                <!-- Show / hide password checkbox -->
                <asp:CheckBox ID="chkShowPassword"
                              runat="server"
                              Text=" Show password"
                              onclick="togglePasswordVisibility(this, 'txtPassword')" />
                <br /><br />

                <asp:Button ID="btnCheckStrength"
                            runat="server"
                            Text="Check Strength"
                            OnClick="btnCheckStrength_Click"
                            CssClass="button" />
                <br /><br />

                <strong>Result:</strong>
                <asp:Label ID="lblResult"
                           runat="server"
                           Text=""
                           ForeColor="Blue"
                           Font-Bold="true" />
            </div>

            <!-- Back button section -->
            <div class="section">
                <asp:Button ID="btnBack"
                            runat="server"
                            Text="← Back to Home"
                            OnClick="btnBack_Click"
                            CssClass="button" />
            </div>
        </div>

    </form>
</body>
</html>