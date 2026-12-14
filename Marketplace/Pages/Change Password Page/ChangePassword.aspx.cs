using CSE445_Group_Project_Fall_2025.PasswordStrengthProxy;
using PasswordStrengthLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace CSE445_Group_Project_Fall_2025.Pages.Change_Password_Page
{
    public partial class ChangePassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                // keep password fields after postback
                txtCurrentPassword.Attributes["value"] = txtCurrentPassword.Text;
                txtNewPassword.Attributes["value"] = txtNewPassword.Text;
                txtConfirmPassword.Attributes["value"] = txtConfirmPassword.Text;
            }
        }
        
        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            lblStatus.ForeColor = System.Drawing.Color.Red;
            lblStatus.Text = string.Empty;

            string role = rblRole.SelectedValue; // "member" or "staff"
            string userName = txtUsername.Text.Trim();
            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;
            string confirm = txtConfirmPassword.Text;

            // basic input checks
            if (string.IsNullOrWhiteSpace(userName) ||
                string.IsNullOrEmpty(currentPassword) ||
                string.IsNullOrEmpty(newPassword) ||
                string.IsNullOrEmpty(confirm))
            {
                lblStatus.Text = "Please fill in username and all password fields.";
                return;
            }

            if (!string.Equals(newPassword, confirm))
            {
                lblStatus.Text = "New password and confirmation do not match.";
                return;
            }

            // check password strength with the same service as registration
            string strengthResult;
            try
            {
                using (var client = new PasswordStrengthServiceClient())
                {
                    strengthResult = client.EvaluatePassword(newPassword);
                }
            }
            catch (Exception)
            {
                lblStatus.Text = "Password strength service is not available right now.";
                return;
            }

            if (!string.IsNullOrEmpty(strengthResult) &&
                strengthResult.IndexOf("weak", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                lblStatus.Text = "New password is too weak. Please choose a stronger password.";
                return;
            }

            // choose XML file + element name based on role
            string xmlPath;
            string userElementName;

            if (role == "staff")
            {
                xmlPath = Server.MapPath("~/App_Data/Staff.xml");
                userElementName = "StaffUser";
            }
            else
            {
                xmlPath = Server.MapPath("~/App_Data/Member.xml");
                userElementName = "Member";
            }

            XDocument doc;
            try
            {
                doc = XDocument.Load(xmlPath);
            }
            catch (Exception)
            {
                lblStatus.Text = "Unable to load user data. Please contact the administrator.";
                return;
            }

            // locate user node
            var userElement =
                doc.Descendants(userElementName)
                   .FirstOrDefault(u => (string)u.Element("UserName") == userName);

            if (userElement == null)
            {
                lblStatus.Text = "No account was found for that username and role.";
                return;
            }

            string storedHash = (string)userElement.Element("PasswordHash");
            if (string.IsNullOrEmpty(storedHash))
            {
                lblStatus.Text = "This account has no stored password hash.";
                return;
            }

            // verify current password
            bool correctCurrent;
            try
            {
                correctCurrent = PasswordSecurity.VerifyPassword(currentPassword, storedHash);
            }
            catch (Exception)
            {
                lblStatus.Text = "Error verifying the current password. Please try again.";
                return;
            }

            if (!correctCurrent)
            {
                lblStatus.Text = "The current password is incorrect.";
                return;
            }

            // prevent re-using the same password
            if (PasswordSecurity.VerifyPassword(newPassword, storedHash))
            {
                lblStatus.Text = "New password must be different from the current password.";
                return;
            }

            // hash new password and save
            string newHash;
            try
            {
                newHash = PasswordSecurity.HashPassword(newPassword);
            }
            catch (Exception)
            {
                lblStatus.Text = "Error hashing the new password. Please try again.";
                return;
            }

            userElement.SetElementValue("PasswordHash", newHash);

            try
            {
                doc.Save(xmlPath);
            }
            catch (Exception)
            {
                lblStatus.Text = "Error saving the updated password. Please try again.";
                return;
            }

            // success
            lblStatus.ForeColor = System.Drawing.Color.LightGreen;
            lblStatus.Text = "Password updated successfully. You can now log in with your new password.";

            txtCurrentPassword.Text = string.Empty;
            txtNewPassword.Text = string.Empty;
            txtConfirmPassword.Text = string.Empty;
        }

        protected void btnBackToLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Login%20Page/Login.aspx");
        }
    }
}