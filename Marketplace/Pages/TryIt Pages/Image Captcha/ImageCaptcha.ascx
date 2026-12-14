<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ImageCaptcha.ascx.cs" Inherits="Assignment05.ImageCaptcha" %>

<div style="border: 2px solid #4CAF50; padding: 15px; background-color: #f9f9f9; border-radius: 5px; max-width: 400px;">
    <h3 style="color: #333; margin-top: 0;">Image Captcha Verification</h3>
    
    <!-- Captcha Image Display -->
    <div style="text-align: center; margin: 15px 0;">
        <asp:Image ID="imgCaptcha" runat="server" 
            Style="border: 1px solid #ccc; background-color: white;" />
    </div>
    
    <!-- Regenerate Button -->
    <div style="text-align: center; margin: 10px 0;">
        <asp:Button ID="btnRefresh" runat="server" Text="🔄 Regenerate Captcha" 
            OnClick="btnRefresh_Click" 
            Style="background-color: #2196F3; color: white; padding: 8px 15px; border: none; border-radius: 3px; cursor: pointer;" />
    </div>
    
    <!-- Input Field -->
    <div style="margin: 15px 0;">
        <label style="display: block; margin-bottom: 5px; font-weight: bold;">
            Enter the characters you see above:
        </label>
        <asp:TextBox ID="txtCaptchaInput" runat="server" 
            Style="width: 100%; padding: 8px; border: 1px solid #ccc; border-radius: 3px; box-sizing: border-box;"
            MaxLength="6" placeholder="Enter captcha code"></asp:TextBox>
    </div>
    
    <!-- Validate Button -->
    <div style="text-align: center; margin: 15px 0;">
        <asp:Button ID="btnValidate" runat="server" Text="✓ Validate Captcha" 
            OnClick="btnValidate_Click" 
            Style="background-color: #4CAF50; color: white; padding: 10px 20px; border: none; border-radius: 3px; cursor: pointer; font-size: 16px;" />
    </div>
    
    <!-- Result Message -->
    <div style="margin-top: 15px;">
        <asp:Label ID="lblMessage" runat="server" 
            Style="display: block; padding: 10px; border-radius: 3px; text-align: center; font-weight: bold;"></asp:Label>
    </div>
</div>