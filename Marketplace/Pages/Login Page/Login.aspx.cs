using PasswordStrengthLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using System.Web.Security;

namespace CSE445_Group_Project_Fall_2025.Pages.Login_Page
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // only run this the first time the page loads
            if (!IsPostBack)
            {
                // get role from query string... for example: Login.aspx?role=Member
                string roleFromQuery = Request.QueryString["role"];

                // pre-select role radio button if the value is valid
                if (!string.IsNullOrEmpty(roleFromQuery) &&
                    (roleFromQuery == "Member" || roleFromQuery == "Staff"))
                {
                    rblRole.SelectedValue = roleFromQuery;
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            // read selected role and user input
            string role = rblRole.SelectedValue; // "Member" or "Staff"
            string userName = txtUserName.Text.Trim();
            string password = txtPassword.Text;

            // simple input check
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Please enter both username and password.";
                return;
            }

            bool ok = false;

            // validate against the right xml file and element tag
            if (role == "Member")
            {
                ok = ValidateUserFromXml("~/App_Data/Member.xml", "Member", userName, password);
            }
            else if (role == "Staff")
            {
                ok = ValidateUserFromXml("~/App_Data/Staff.xml", "StaffUser", userName, password);
            }

            if (!ok)
            {
                lblMessage.Text = "Invalid username or password.";
                return;
            }

            // mark the user as authenticated for Forms Security (Web.config)
            FormsAuthentication.SetAuthCookie(userName, false);

            // create an authentication cookie with username and role
            var authCookie = new HttpCookie("OnlineStoreAuth");
            authCookie["UserName"] = userName;
            authCookie["Role"] = role;
            authCookie.Expires = DateTime.Now.AddMinutes(30); // session lifetime is 30 minutes
            Response.Cookies.Add(authCookie);

            // send user to the correct page based on role
            if (role == "Member")
                Response.Redirect("~/Pages/Member%20Page/Member.aspx");
            else
                Response.Redirect("~/Pages/Staff%20Page/Staff.aspx");
        }

        // looks up a user in an XML file and verifies the password hash
        private bool ValidateUserFromXml(string virtualPath, string elementName, string userName, string plainPassword)
        {
            // map virtual path (~/App_Data/...) to physical file
            string path = Server.MapPath(virtualPath);

            // load xml document from disk
            XDocument doc = XDocument.Load(path);

            // find the <Member> or <StaffUser> with matching <UserName>
            var userElement =
                doc.Descendants(elementName)
                   .FirstOrDefault(x =>
                       (string)x.Element("UserName") == userName);

            if (userElement == null)
                return false;

            // read the stored password hash
            string storedHash = (string)userElement.Element("PasswordHash");
            if (string.IsNullOrEmpty(storedHash))
                return false;

            // verify plain-text password against stored hash using dll
            return PasswordSecurity.VerifyPassword(plainPassword, storedHash);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            // go back to the home page
            Response.Redirect("~/Pages/Default%20Page/Default.aspx");
        }
    }
}