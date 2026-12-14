using CSE445_Group_Project_Fall_2025.PasswordStrengthProxy;
using PasswordStrengthLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace CSE445_Group_Project_Fall_2025.Pages.Register_Page
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                // keep password fields after button clicks (Check Password Strength, Register, Regenerate Captcha, etc.)
                txtPassword.Attributes["value"] = txtPassword.Text;
                txtConfirmPassword.Attributes["value"] = txtConfirmPassword.Text;
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            // read user input
            string userName = txtUserName.Text.Trim();
            string displayName = txtDisplayName.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirmPassword.Text;
            string captchaInput = imgCaptcha.CaptchaInputText;

            // basic input checks
            if (string.IsNullOrWhiteSpace(userName) ||
                string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(confirm))
            {
                lblMessage.Text = "Please fill in username and both password fields.";
                return;
            }

            // passwords must match
            if (!string.Equals(password, confirm))
            {
                lblMessage.Text = "Password and confirmation do not match.";
                return;
            }

            // check captcha
            if (!imgCaptcha.IsCaptchaValid(captchaInput))
            {
                lblMessage.Text = "Captcha verification failed. Please try again.";
                imgCaptcha.ResetCaptcha();
                return;
            }

            // check password strength using remote service
            string strengthResult;
            try
            {
                using (var client = new PasswordStrengthServiceClient())
                {
                    strengthResult = client.EvaluatePassword(password);
                }
            }
            catch (Exception)
            {
                // if the service call fails, error message
                lblMessage.Text = "Password strength service is not available right now.";
                return;
            }

            // reject clearly weak passwords
            if (strengthResult != null &&
                strengthResult.IndexOf("weak", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                lblMessage.Text = "Password is too weak. Please choose a stronger password.";
                return;
            }

            // save new member into Member.xml
            try
            {
                // map virtual path to physical path
                string path = Server.MapPath("~/App_Data/Member.xml");

                // load existing xml
                XDocument doc = XDocument.Load(path);

                // check if username already exists
                var existing =
                    doc.Descendants("Member")
                       .FirstOrDefault(m =>
                           (string)m.Element("UserName") == userName);

                if (existing != null)
                {
                    lblMessage.Text = "That username is already taken. Please choose another one.";
                    return;
                }

                // hash password using DLL
                string hash = PasswordSecurity.HashPassword(password);

                // create new <Member> element
                XElement newMember = new XElement("Member",
                    new XElement("UserName", userName),
                    new XElement("PasswordHash", hash),
                    new XElement("DisplayName",
                        string.IsNullOrWhiteSpace(displayName)
                            ? userName
                            : displayName)
                );

                // add to document and save
                doc.Root.Add(newMember);
                doc.Save(path);

                // clear fields and show success
                txtUserName.Text = string.Empty;
                txtDisplayName.Text = string.Empty;
                txtPassword.Text = string.Empty;
                txtConfirmPassword.Text = string.Empty;

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text =
                    "Registration successful! You can now log in as a Member. " +
                    $"<a href='{ResolveUrl("~/Pages/Login Page/Login.aspx")}' style='color:#00ff9c; text-decoration:underline;'>Click here to log in</a>.";
            }
            catch (Exception)
            {
                lblMessage.Text = "There was a problem saving your registration. Please try again later.";
            }
        }

        protected void btnCheckStrength_Click(object sender, EventArgs e)
        {
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(password))
            {
                lblStrengthResult.Text = "Please enter a password first.";
                return;
            }

            try
            {
                // call password strength service
                using (var client = new PasswordStrengthProxy.PasswordStrengthServiceClient())
                {
                    string strengthResult = client.EvaluatePassword(password);

                    if (string.IsNullOrEmpty(strengthResult))
                    {
                        lblStrengthResult.Text = "Password strength could not be evaluated.";
                    }
                    else
                    {
                        lblStrengthResult.Text = $"Password strength: {strengthResult}";
                    }
                }
            }
            catch (Exception)
            {
                // error
                lblStrengthResult.Text = "Error calling password strength service.";
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            // go back to home page
            Response.Redirect("~/Pages/Default%20Page/Default.aspx");
        }
    }
}