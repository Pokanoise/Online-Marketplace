<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="TryItPasswordDll.aspx.cs"
    Inherits="CSE445_Group_Project_Fall_2025.Pages.TryIt_Pages.PasswordStrength.TryItPasswordDll" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Password Hashing DLL – TryIt</title>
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
            <h1 class="page-title">Password Hashing DLL – TryIt Page</h1>

            <!-- About section -->
            <div class="section">
                <h2>About This Component</h2>
                <p><strong>Component Type:</strong> Local DLL (Class Library)</p>
                <p>
                    <strong>Description:</strong>
                    This TryIt page demonstrates the local PasswordSecurity DLL
                    that hashes a password using SHA-256.
                </p>
            </div>

            <!-- Test section -->
            <div class="section">
                <h2>Test the Password Hashing DLL</h2>
                <p>Enter a password and click <strong>Hash with DLL</strong> to see its SHA-256 hash.</p>

                <asp:Label ID="lblDllPrompt" runat="server" Text="Enter a password to hash:" />
                <br />
                <asp:TextBox ID="txtDllPassword"
                             runat="server"
                             TextMode="Password"
                             Width="250px"
                             ClientIDMode="Static" />
                <br />

                <!-- Show / hide password checkbox -->
                <asp:CheckBox ID="chkShowDllPassword"
                              runat="server"
                              Text=" Show password"
                              onclick="togglePasswordVisibility(this, 'txtDllPassword')" />
                <br /><br />

                <asp:Button ID="btnHashWithDll"
                            runat="server"
                            Text="Hash with DLL"
                            CssClass="button"
                            OnClick="btnHashWithDll_Click" />
                <br /><br />

                <strong>Result:</strong>
                <asp:Label ID="lblDllHashResult"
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
                            CssClass="button"
                            OnClick="btnBack_Click" />
            </div>

        </div>
    </form>
</body>
</html>