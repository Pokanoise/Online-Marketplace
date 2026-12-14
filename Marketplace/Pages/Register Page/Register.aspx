<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="CSE445_Group_Project_Fall_2025.Pages.Register_Page.Register" %>
<%@ Register Src="~/Pages/TryIt Pages/Image Captcha/ImageCaptcha.ascx" TagPrefix="uc" TagName="Captcha" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Member Registration</title>
    <link href="~/Style/Styles.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript">
    function togglePasswordVisibility(chk, txtId1, txtId2) {
        var t1 = document.getElementById(txtId1);
        if (t1) {
            t1.type = chk.checked ? "text" : "password";
        }

        var t2 = document.getElementById(txtId2);
        if (t2) {
            t2.type = chk.checked ? "text" : "password";
        }
    }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">

            <h1>Register as Member</h1>

            <div class="section">
                <h2>Create your account</h2>
                <p>All passwords are stored as SHA-256 hashes in Member.xml.</p>

                <!-- Username -->
                <asp:Label ID="lblUserName" runat="server" Text="Username:" />
                <br />
                <asp:TextBox ID="txtUserName" runat="server" Width="220px" />
                <br /><br />

                <!-- Display name (optional, for welcome message) -->
                <asp:Label ID="lblDisplayName" runat="server" Text="Display name (optional):" />
                <br />
                <asp:TextBox ID="txtDisplayName" runat="server" Width="220px" />
                <br /><br />

                <!-- Password -->
                <asp:Label ID="lblPassword" runat="server" Text="Password:" />
                <br />
                <asp:TextBox ID="txtPassword" runat="server"
                             TextMode="Password" Width="220px"
                             ClientIDMode="Static" />
                <br /><br />

                <!-- Confirm password -->
                <asp:Label ID="lblConfirm" runat="server" Text="Confirm password:" />
                <br />
                <asp:TextBox ID="txtConfirmPassword" runat="server"
                             TextMode="Password" Width="220px"
                             ClientIDMode="Static" />
                <br />

                <!-- Single Show / Hide Password Checkbox -->
                <asp:CheckBox ID="chkShowPasswords"
                              runat="server"
                              Text=" Show password"
                              onclick="togglePasswordVisibility(this, 'txtPassword', 'txtConfirmPassword')" />
                <br /><br />

                <!-- Password strength check -->
                <asp:Button ID="btnCheckStrength"
                            runat="server"
                            Text="Check Password Strength"
                            CssClass="button"
                            OnClick="btnCheckStrength_Click" />
                <br /><br />

                <asp:Label ID="lblStrengthResult"
                           runat="server"
                           ForeColor="Blue"
                           Font-Bold="true" />
                <br /><br />

                <!-- Captcha user control and input -->
                <h3>Captcha verification</h3>
                <p>Enter the numbers shown in the image to prove you are human.</p>

                <uc:Captcha ID="imgCaptcha" runat="server" />
                <br /><br />

                <p style="font-size: 0.9em; opacity: 0.8;">
                    You can click “Validate Captcha” to check it, or just click “Register” —
                    the captcha will be verified automatically.
                </p>

                <!-- Buttons -->
                <asp:Button ID="btnRegister" runat="server"
                            Text="Register"
                            CssClass="button"
                            OnClick="btnRegister_Click" />

                <asp:Button ID="btnCancel" runat="server"
                            Text="Cancel"
                            CssClass="button"
                            OnClick="btnCancel_Click" />
                <br /><br />

                <!-- Status / error message -->
                <asp:Label ID="lblMessage" runat="server"
                           ForeColor="Red" Font-Bold="true" EnableViewState="false" />
            </div>

        </div>
    </form>
</body>
</html>
