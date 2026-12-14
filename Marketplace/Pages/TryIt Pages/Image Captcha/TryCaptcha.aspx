<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TryCaptcha.aspx.cs" Inherits="Assignment05.TryCaptcha" %>
<%@ Register Src="~/Pages/TryIt Pages/Image Captcha/ImageCaptcha.ascx" TagPrefix="uc" TagName="Captcha" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Try Captcha - User Control Demo</title>
    <link href="~/Style/Styles.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>Image Captcha User Control - TryIt Page</h1>
            
            <div class="section">
                <h2>About This Component</h2>
                <p><strong>Component Type:</strong> User Control (.ascx)</p>
                <p><strong>Purpose:</strong> Prevent bot registrations by verifying human users</p>
                <p><strong>Features:</strong></p>
                <ul>
                    <li>Generates random 6-digit captcha code</li>
                    <li>Displays code as image with distortion and noise</li>
                    <li>Validates user input against generated code</li>
                    <li>Can be regenerated if hard to read</li>
                    <li>Reusable across multiple pages</li>
                </ul>
            </div>

            <div class="section">
                <h2>Test the Captcha</h2>
                <p><strong>Instructions:</strong></p>
                <ol>
                    <li>Look at the numbers displayed in the image below</li>
                    <li>Type those numbers into the text box</li>
                    <li>Click "Validate Captcha" to verify</li>
                    <li>If the image is hard to read, click "Regenerate Captcha"</li>
                </ol>
                
                <!-- Include the User Control -->
                <div style="display: flex; justify-content: center; margin: 20px 0;">
                    <uc:Captcha ID="captchaControl" runat="server" />
                </div>
            </div>

            <div class="section">
                <h2>Technical Details</h2>
                <p><strong>Implementation:</strong></p>
                <ul>
                    <li><strong>File:</strong> ImageCaptcha.ascx, ImageCaptcha.ascx.cs</li>
                    <li><strong>Methods:</strong> GenerateNewCaptcha(), CreateCaptchaImage(), IsCaptchaValid()</li>
                    <li><strong>Technology:</strong> System.Drawing for image generation</li>
                    <li><strong>Storage:</strong> ViewState for captcha code persistence</li>
                    <li><strong>Usage:</strong> Can be embedded in any ASPX page using Register directive</li>
                </ul>
                
                <asp:Button ID="btnBackToHome" runat="server" Text="← Back to Home" 
                    OnClick="btnBackToHome_Click" CssClass="button" />
            </div>
        </div>
    </form>
</body>
</html>