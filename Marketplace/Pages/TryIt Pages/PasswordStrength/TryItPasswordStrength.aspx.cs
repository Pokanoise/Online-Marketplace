using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CSE445_Group_Project_Fall_2025.PasswordStrengthProxy;

namespace CSE445_Group_Project_Fall_2025.Pages.TryIt_Pages.PasswordStrength
{
    public partial class TryItPasswordStrength : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                // keep the password text after clicking the button
                txtPassword.Attributes["value"] = txtPassword.Text;
            }
        }

        // Button click: call the remote password strength service
        protected void btnCheckStrength_Click(object sender, EventArgs e)
        {
            string password = txtPassword.Text.Trim();

            // catch empty input
            if (string.IsNullOrEmpty(password))
            {
                lblResult.Text = "Please enter a password.";
                return;
            }

            try
            {
                using (var client = new PasswordStrengthServiceClient())
                {
                    string result = client.EvaluatePassword(password);
                    lblResult.Text = "Password strength: " + result;
                }
            }
            catch (Exception ex)
            {
                lblResult.Text = "Error calling service. Please try again later.";
            }
        }

        // Button click: go back to the main Default.aspx page
        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Default Page/Default.aspx");
        }
    }
}