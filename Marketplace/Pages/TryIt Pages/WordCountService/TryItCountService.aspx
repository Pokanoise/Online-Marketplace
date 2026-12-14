<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TryItCountService.aspx.cs" Inherits="CSE445_Group_Project_Fall_2025.Pages.TryIt_Pages.WordCountService.TryItCountService" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Word Count - TryIt</title>
    <link href="~/Style/Styles.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>Word Count Service - TryIt Page</h1>

            <div class="section">
                <h2>About This Service</h2>
                <p><strong>Service Type:</strong> WCF Web Service (.svc)</p>
                <p><strong>Service URL: http://webstrar11.fulton.asu.edu/page2/Service1.svc</strong> <asp:Label ID="lblServiceURL" runat="server"></asp:Label></p>
                <p><strong>Operations Available:</strong></p>
                <ul>
                    <li><strong>Count Words</strong> - Will count words that were entered into the textbox and list them</li>

                </ul>
            </div>

            <div class="section">
                <h3 id="WordCountTryIt">WordCount – WCF Web Service</h3>
            <p>Type any text into the text box seperated by spaces.  The service will count how many times each word appears and list it from most frequent words to least frequent words. It will also tell you how many times each word is used. All capitial letters will be converted to lower to avoid duplicated words. If non letters are used then they will be filtered out and not be included into the list</p>
            <p>Example input that will satisfy all conditions: "The big green house. the dog will big will be big and green!"</p>
            <!-- This will be the text box -->
            <asp:TextBox ID="Input_for_WordCount" runat="server" TextMode="MultiLine" Rows="10" Width="500px" Height="180px" Style="font-size:14px;" />
            <br /><br />
            <asp:Button ID="btnRunWordCount" runat="server" Text="Count Words" OnClick="WordCount" />
            <br /><br />
            <strong>Word Count:</strong><br />
            <asp:Label ID="Results_for_Word_Count" runat="server" />
            </div>

            <!-- Back Button -->
            <div class="section">
                <asp:Button ID="btnHome" runat="server" Text="← Back to Home" 
                    OnClick="btnHome_Click" CssClass="button" />
            </div>

        </div>
    </form>
</body>
</html>