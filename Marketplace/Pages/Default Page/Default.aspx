<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Assignment05.Default" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Online Store - Default Page</title>
    <link href="~/Style/Styles.css" rel="stylesheet" type="text/css" />
</head>
<body id="bodyTag" runat="server">
    <form id="form1" runat="server">
        <div class="container">
            
            <!-- Header -->
            <h1>Welcome to Our Online Store</h1>
            
            <!-- Introduction Section -->
            <div class="section">
                <h2>About This Application</h2>
                <p><strong>What this application offers:</strong></p>
                <ul>
                    <li>Browse and search products</li>
                    <li>Calculate prices with tax and discounts</li>
                    <li>Manage shopping cart (Member access)</li>
                    <li>Complete purchases (Member access)</li>
                    <li>Provide feedback (Member access)</li>
                    <li>Inventory management and analysis (Staff access)</li>
                </ul>
                
                <p><strong>How to sign up:</strong></p>
                <p>
                    Click <em>Access Member Page</em> to go to the login screen, then use the
                    <strong>Register</strong> link to create a new account. The registration page
                    uses the image CAPTCHA control and the Password Strength service. Your password must receive
                    a strength rating higher than "Weak" from the Password Strength Service. Passwords that include
                    a mix of uppercase and lowercase letters, numbers, special characters, and a length of at least
                    8 characters typically achieve stronger ratings and will be accepted.
                </p>
            </div>

            <!-- Navigation Buttons -->
            <div class="nav-buttons">
                <h2>Access Application Pages</h2>
                <asp:Button ID="btnMemberPage" runat="server" Text="Access Member Page" 
                    OnClick="btnMemberPage_Click" CssClass="button" />
                <asp:Button ID="btnStaffPage" runat="server" Text="Access Staff Page" 
                    OnClick="btnStaffPage_Click" CssClass="button" />
            </div>

            <!-- Testing Instructions -->
            <div class="section">
                <h2>How to Test This Application (For TA/Grader)</h2>
                
                <!-- 1. Authentication & Navigation -->
                <h3>1. Authentication & Navigation</h3>
                <ul>
                    <li>Click <strong>Access Member Page</strong> or <strong>Access Staff Page</strong> to open the login page.</li>
                    <li>Log in with a valid Member or Staff account. This creates the
                        <strong>OnlineStoreAuth</strong> cookie (stores <em>UserName</em> and <em>Role</em> for 30 minutes).</li>
                    <li>After logging in, you can open <strong>Member.aspx</strong> or
                        <strong>Staff.aspx</strong> directly as long as the cookie is valid.</li>
                    <li>Open a protected page without logging in: you should be redirected back to
                        <strong>Login.aspx</strong>.</li>
                    <li>Click <strong>Logout</strong> on Member or Staff page: the cookie is removed and
                        access to protected pages is blocked again.</li>
                </ul>

                <!-- 2. Global.asax counters -->
                <h3>2. Global.asax Counters</h3>
                <ul>
                    <li>
                        On this Default page, verify the values shown in the
                        <strong>Global.asax Page</strong> section:
                        <ul>
                            <li>Application Started (MST)</li>
                            <li>Total Sessions</li>
                            <li>Total Requests</li>
                            <li>Total WordCount Service Calls</li>
                            <li>Total Member Profiles</li>
                        </ul>
                    </li>
                    <li>
                        Interact with the site (log in, click buttons, call WordCount service) and
                        confirm that the counters update appropriately.
                    </li>
                </ul>

                <!-- 3. Try-It Pages for Services -->
                <h3>3. Try-It Pages</h3>
                <p>Each of the following components has a <strong>TryIt</strong> button in the
                   Application and Components Summary Table below:</p>
                <ul>
                    <li><strong>User Control (Captcha):</strong> TryIt page demonstrates generating
                        a random image and validating the user-entered code.</li>
                    <li><strong>ProductService:</strong> TryIt page calls the four
                        operations (CalculateTotal, ApplyDiscount, CheckInventory, GetShippingCost)
                        with sample inputs.</li>
                    <li><strong>PasswordStrengthService:</strong> TryIt page accepts a
                        password string and returns its strength rating (Weak, Medium, Strong, etc.).</li>
                    <li><strong>Password Hashing DLL:</strong> TryIt page hashes an input
                        password using the DLL and displays the SHA-256 hex string.</li>
                    <li><strong>WordCount Service:</strong> TryIt page sends a text string to
                        the service and shows the formatted <code>"word: count"</code> result.</li>
                </ul>
            </div>

            <!-- TryIt Page Testing Section -->
            <div class="section">
                <h2>TryIt Page Testing</h2>
                
                <!-- Captcha -->
                <p><strong>User Control (Captcha):</strong></p>
                <ul>
                    <li>Enter the numbers shown in the captcha image</li>
                    <li>Click "Validate" to verify your input</li>
                </ul>

                <!-- Product Service -->
                <p><strong>Product Service:</strong></p>
                <ul>
                    <li>Open the Product Service TryIt page from the table below.</li>
                    <li><em>CalculateTotal:</em> Enter a price, quantity, and tax rate, click
                        <em>Calculate Total</em>, and verify the total (including tax) is shown.</li>
                    <li><em>ApplyDiscount:</em> Enter an amount, choose a customer type, click
                        <em>Apply Discount</em>, and verify the discounted price and savings are displayed.</li>
                    <li><em>CheckInventory:</em> Enter a product ID and requested quantity, click
                        <em>Check Inventory</em>, and confirm the message indicates whether stock is sufficient.</li>
                    <li><em>GetShippingCost:</em> Enter a zip code and weight, click
                        <em>Calculate Shipping</em>, and verify that a shipping cost is returned.</li>
                </ul>

                <!-- Password Strength Service -->
                <p><strong>Password Strength Service:</strong></p>
                <ul>
                    <li>Enter a password in the text box on the TryIt page</li>
                    <li>Click "Check Strength"</li>
                    <li>Verify the result displays the correct rating (e.g., "Weak", "Medium", "Strong")</li>
                </ul>

                <!-- Password Hashing DLL -->
                <p><strong>Password Hashing DLL:</strong></p>
                <ul>
                    <li>Enter a password in the text box on the TryIt page.</li>
                    <li>(Optional) Check <em>Show password</em> if you want to see the characters as you type.</li>
                    <li>Click <em>Hash with DLL</em> to generate the hash using the local PasswordSecurity DLL.</li>
                    <li>Verify that the Result area shows a line starting with <code>SHA-256 hash:</code> followed by
                        the hex-encoded hash string.</li>
                </ul>
                
                <!-- Word Count Service -->
                <p><strong>Word Count Service:</strong></p>
                <ul>
                    <li>Enter a sentence or paragraph into the text box (words separated by spaces).</li>
                    <li>Click the <em>Run WordCount</em> button.</li>
                    <li>Verify that the result lists each word and how many times it appears,
                        sorted from most frequent to least frequent (one “word: count” per line).</li>
                </ul>
            </div>

            <!-- Global.asax Section -->
            <div class="section">
                <!-- This will be the start of the Global.asax service -->
                <h2>Global.asax Page</h2>
                <p><strong>Application Started (MST):</strong> <asp:Label ID="Time_of_startup" runat="server" /></p>

                <!-- Total number of sessions for Global.asax service -->
                <p><strong>Total Sessions:</strong> <asp:Label ID="total_sessionsactive" runat="server" /></p>

                <!-- Total number of requests for Global.asax service -->
                <p><strong>Total Requests:</strong> <asp:Label ID="total_number_of_requests" runat="server" /></p>

                <!-- Total number of times the Word Count Service is used and updated for Global.asax service -->
                <p><strong>Total WordCount Service Calls:</strong> <asp:Label ID="Calls_for_WordCount" runat="server" /></p>
                <p><strong>Total Member Profiles:</strong> <asp:Label ID="lblTotalMemberProfiles" runat="server" /></p>
            </div>

            <!-- Service Directory Table -->
            <div class="section">
                <h2>Application and Components Summary Table</h2>
                
                <!-- Contribution Percentages -->
                <p>
                    <strong>Percentage of overall contribution:</strong>
                    Adrian Hernandez – 34%, Isaiah Thomas – 33%, Mark Loffman – 33%
                </p>

                <!-- Deployment URL -->
                <p>
                    <strong>Deployment URL:</strong>
                    <asp:Label ID="lblDeploymentURL" runat="server"
                               Text="http://webstrar11.fulton.asu.edu/Page3/Pages/Default%20Page/Default.aspx"></asp:Label>
                </p>
    
                <table>
                    <tr>
                        <th>Provider Name</th>
                        <th>Page / Component Type</th>
                        <th>Component Description</th>
                        <th>Actual Resources and Methods Used</th>
                    </tr>
                    
                    <!-- Row 0: Default Page -->
                    <tr>
                        <td>Adrian Hernandez, Isaiah Thomas, Mark Loffman</td>
                        <td>Default Page (Default.aspx)</td>
                        <td>
                            Public landing page for the entire application.  
                            Introduces system features, explains how users can sign up,  
                            includes navigation buttons to Member and Staff pages,  
                            displays Global.asax counters, provides detailed testing instructions,  
                            and lists all components in the Application and Components Summary Table.
                        </td>
                        <td>
                            Page: Default.aspx + Default.aspx.cs<br />
                            Features: Application introduction, sign-up instructions, access buttons,  
                            authentication redirection behavior, Global.asax live counters, and TryIt links<br />
                            Components referenced: All services, DLLs, XML files, user controls,  
                            and application pages listed in the summary table
                        </td>
                    </tr>

                    <!-- Row 1: User Control -->
                    <tr>
                        <td>Isaiah Thomas</td>
                        <td>User Control (.ascx)</td>
                        <td>Image-based CAPTCHA control that generates random numbers and validates user input to prevent bot registrations. Used in member signup page.</td>
                        <td>
                            Project: CaptchaControl<br />
                            File: ImageCaptcha.ascx, ImageCaptcha.ascx.cs<br />
                            Methods: GenerateCaptcha(), ValidateCaptcha(string userInput)<br />
                            Used in: Member registration page<br />
                            <asp:Button ID="btnTryCaptcha" runat="server" Text="TryIt" OnClick="btnTryCaptcha_Click" />
                        </td>
                    </tr>
        
                    <!-- Row 2: Cookie -->
                    <tr>
                        <td>Isaiah Thomas</td>
                        <td>Cookie Component (Authentication)</td>
                        <td>
                            Creates and manages the authentication cookie (“OnlineStoreAuth”)  
                            that stores username and role.  
                            Used to guard access to Member and Staff pages.
                        </td>
                        <td>
                            Cookie name: OnlineStoreAuth<br />
                            Stored fields: UserName, Role<br />
                            Implemented in: Login.aspx.cs, Member.aspx.cs, Staff.aspx.cs<br />
                            Features: Login persistence, automatic redirect, logout clears cookie
                        </td>
                    </tr>

                    <!-- Row 3: Web Service -->
                    <tr>
                        <td>Isaiah Thomas</td>
                        <td>SVC (WCF Web Service)</td>
                        <td>ProductService - Multiple operations: CalculateTotal, ApplyDiscount, CheckInventory, GetShippingCost</td>
                        <td>
                            Project: ProductService<br />
                            Files: ProductService.svc, ProductService.svc.cs, IProductService.cs<br />
                            Operations: 4 methods for e-commerce calculations<br />
                            Deployed URL:
                            <a href="http://webstrar11.fulton.asu.edu/page1/ProductService.svc" target="_blank">
                                http://webstrar11.fulton.asu.edu/page1/ProductService.svc
                            </a><br />
                            <asp:Button ID="Button1" runat="server" Text="TryIt" OnClick="btnTryService1_Click" />
                        </td>
                    </tr>

                   <!-- Row 4: Member Page -->
                    <tr>
                        <td>Isaiah Thomas</td>
                        <td>Member Page (Member.aspx)</td>
                        <td>
                            Shopping portal for members to browse products, add items to cart, and complete purchases. 
                            Features search, category filtering, shopping cart, automatic 10% member discount, 
                            tax and shipping calculations, and order placement.
                        </td>
                        <td>
                            Page: /Pages/Member/Member.aspx + Member.aspx.cs<br />
                            Classes: Inventory.cs, Product.cs, ShoppingCart.cs, CartItem.cs<br />
                            Uses: ProductService.svc (all 4 operations)<br />
                            Features: Product catalog (6 items), search/filter, cart management, 
                            checkout with tax (8%) and shipping<br />
                            Storage: Session-based cart, static Inventory class<br />
                            Authentication: Member role required
                        </td>
                    </tr>

                    <!-- Row 5: PasswordStrength Service -->
                    <tr>
                        <td>Adrian Hernandez</td>
                        <td>SVC (WCF Web Service)</td>
                        <td>
                            PasswordStrengthService – Evaluates password strength using rules
                            for length, diversity, and character categories.  
                            Input: string password  
                            Output: string rating ("Weak", "Strong", etc.)
                        </td>
                        <td>
                            Project: PasswordStrengthService<br />
                            Files: IPasswordStrengthService.cs, PasswordStrengthService.svc,
                            PasswordStrengthService.svc.cs, Web.config<br />
                            Deployed URL:
                            <a href="http://webstrar11.fulton.asu.edu/page0/PasswordStrengthService.svc" target="_blank">
                                http://webstrar11.fulton.asu.edu/page0/PasswordStrengthService.svc
                            </a><br />
                            <asp:Button ID="btnTryPasswordStrength" runat="server"
                                        Text="TryIt" OnClick="btnTryPasswordStrength_Click" />
                        </td>
                    </tr>

                    <!-- Row 6: Password Hashing DLL -->
                    <tr>
                        <td>Adrian Hernandez</td>
                        <td>DLL: PasswordSecurity</td>
                        <td>
                            Local PasswordSecurity DLL used for hashing passwords  
                            using SHA-256.  
                            Input: string password  
                            Output: Hex-encoded hash string.
                        </td>
                        <td>
                            File: PasswordSecurity.cs (Class Library)<br />
                            Methods: HashPassword(string), VerifyPassword(string, string)<br />
                            Used in: Hash with DLL Try-It page<br />
                            <asp:Button ID="btnTryPasswordDll" runat="server"
                                        Text="TryIt" OnClick="btnTryPasswordDll_Click" />
                        </td>
                    </tr>

                    <!-- Row 7: Login Page -->
                    <tr>
                        <td>Adrian Hernandez</td>
                        <td>Login Page (Login.aspx)</td>
                        <td>
                            Login page UI that handles user authentication.  
                            Takes role selection ("Member" or "Staff"), username, and password.  
                            Validates credentials using XML files and redirects accordingly.
                        </td>
                        <td>
                            Page: Login.aspx + Login.aspx.cs<br />
                            Methods: btnLogin_Click(), ValidateUserFromXml()<br />
                            Redirects to: Member.aspx or Staff.aspx<br />
                            Uses: PasswordSecurity.VerifyPassword() for hash comparison
                        </td>
                    </tr>

                    <!-- Row 8: XML files -->
                    <tr>
                        <td>Adrian Hernandez</td>
                        <td>XML Files (Credential Storage)</td>
                        <td>
                            Stores Member and Staff account information in XML format.  
                            Passwords stored as SHA-256 hashes.  
                            Used by Login.aspx for credential validation.
                        </td>
                        <td>
                            Files: ~/App_Data/Member.xml, ~/App_Data/Staff.xml<br />
                            Elements: &lt;Member&gt;, &lt;StaffUser&gt;<br />
                            Fields: UserName, PasswordHash, DisplayName<br />
                            Loaded using: XDocument.Load() in Login.aspx.cs
                        </td>
                    </tr>

                    <!-- Row 9: Change Password Page -->
                    <tr>
                        <td>Adrian Hernandez</td>
                        <td>Change Password Page (ChangePassword.aspx)</td>
                        <td>
                            Allows existing Members or Staff users to securely update their password.  
                            Verifies the user's role, checks the current password against XML credential storage,  
                            enforces strong password rules through the PasswordStrengthService, and updates the  
                            SHA-256 hashed password in the XML file.
                        </td>
                        <td>
                            Page: /Pages/Change Password Page/ChangePassword.aspx + ChangePassword.aspx.cs<br />
                            Uses XML Files: ~/App_Data/Member.xml, ~/App_Data/Staff.xml<br />
                            Uses DLL: PasswordSecurity.HashPassword(), PasswordSecurity.VerifyPassword()<br />
                            Uses Service: PasswordStrengthService.EvaluatePassword(string newPassword)<br />
                            Functions: Validate current password, enforce strong new password, rewrite XML entry
                        </td>
                    </tr>

                    <!-- Row 10: Registration page -->
                    <tr>
                        <td>Mark Loffman</td>
                        <td>Member Registration Page (Register.aspx)</td>
                        <td>
                            Self-enrollment page for new Members.  
                            Collects username, optional display name, and password;  
                            checks password strength via web service, verifies an image captcha,  
                            and saves the new account into Member.xml using a SHA-256 hash.
                        </td>
                        <td>
                            Page: /Pages/Register Page/Register.aspx + Register.aspx.cs<br />
                            Data file: ~/App_Data/Member.xml (stores UserName, PasswordHash, DisplayName)<br />
                            Uses DLL: PasswordSecurity.HashPassword(), PasswordSecurity.VerifyPassword()<br />
                            Uses Service: PasswordStrengthService.EvaluatePassword(string password)<br />
                            Uses User Control: ImageCaptcha.ascx (IsCaptchaValid(), CaptchaInputText)<br />
                            Access path: From Default.aspx -> "Access Member Page" -> Login.aspx -> "Register here" link
                        </td>
                    </tr>

                    <!-- Row 11: Staff Page -->
                    <tr>
                        <td>Mark Loffman</td>
                        <td>Staff Page (Staff.aspx)</td>
                        <td>
                            Staff management dashboard for inventory control and revenue analysis. Displays inventory grid with real-time stock updates (add/remove/set quantities), 
                            key metrics dashboard (total products, inventory value, stock alerts), revenue calculator with customer discount analysis, and shipping cost calculator. 
                            Uses ProductService for all calculations. Automatic alerts for low stock and out-of-stock items.
                        </td>
                        <td>
                            Page: /Pages/Staff/Staff.aspx + Staff.aspx.cs<br />
                            Uses Classes: Inventory.cs, Product.cs<br />
                            Uses Service: ProductService.svc (CalculateTotal, ApplyDiscount, GetShippingCost)<br />
                            Features: Inventory GridView with inline stock editing, dashboard metrics (4 cards), 
                            revenue calculator with profit analysis, shipping cost calculator<br />
                            Stock Actions: Add/Remove/Set stock quantities via dropdown<br />
                            Alerts: Color-coded stock warnings (green/yellow/red)<br />
                            Authentication: Staff role required
                        </td>
                    </tr>

                    <!-- Row 12: Word Count Web Service -->
                    <tr>
                        <td>Mark Loffman</td>
                        <td>WordCount (WCF / SVC Web Service)</td>
                        <td>
                            WCF service that exposes the operation <code>WordCount(string entered_text)</code>.
                            The service splits the input into words, filters out non-letters/non-digits,
                            converts everything to lowercase for consistency, counts how many times each
                            word appears, orders them from most frequent to least frequent, and returns
                            a formatted <code>"word: count"</code> list (one per line).
                        </td>
                        <td>
                            Project: Word Count<br />
                            Files: Service1.svc, Service1.svc.cs, IService1.cs<br />
                            Logic: Implemented in Service1. Splits text, stores counts in a
                            <code>Dictionary&lt;string,int&gt;</code>, orders by descending frequency,
                            and returns the formatted string.<br />
                            Deployed URL:
                            <a href="http://webstrar11.fulton.asu.edu/page2/Service1.svc" target="_blank">
                                http://webstrar11.fulton.asu.edu/page2/Service1.svc
                            </a><br />
                            <asp:Button ID="Button3" runat="server"
                                        Text="TryIt" OnClick="btnWordCountService_Click" />
                       </td>
                    </tr>

                    <!-- Row 13: Global.aspx entry -->
                    <tr>
                        <td>Mark Loffman</td>
                        <td>Global.asax (Event Handlers)</td>
                        <td>
                            Runs when the application launches and when a new session begins. It will track Boot Time in Mountain Standard Time and the current date
                            Total Sessions that are currently open, Total Requests that have been given, Number of times the the WordCount – WCF Web Service is used,
                            and the total amount of Member Profiles saved. It will find total amount of Member Profiles saved by searching the Members.xml file and will list the amount of profiles created.
                    
                        </td>

                        <td>
                            Files: Global.asax, Global.asax.cs<br />
                            Methods Used: Application_Start, Session_Start, Application_BeginRequest <br />
                            Event Handlers: BootupTime, TotalSessions, TotalNumberOfRequests and TotalWordCountCalls
                        </td>
                    </tr>

                </table>
            </div>

        </div>
    </form>
</body>
</html>