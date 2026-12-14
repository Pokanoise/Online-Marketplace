using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PasswordStrengthLibrary;

namespace CSE445_Group_Project_Fall_2025.Pages.TryIt_Pages.PasswordStrength
{
    public partial class TryItPasswordDll : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        // Hash the password using the local DLL
        protected void btnHashWithDll_Click(object sender, EventArgs e)
        {
            string password = txtDllPassword.Text;

            if (string.IsNullOrWhiteSpace(password))
            {
                lblDllHashResult.ForeColor = System.Drawing.Color.Red;
                lblDllHashResult.Text = "Please enter a password to hash.";
                return;
            }

            string hash = PasswordSecurity.HashPassword(password);

            lblDllHashResult.ForeColor = System.Drawing.Color.Blue;
            lblDllHashResult.Text = $"SHA-256 hash: {hash}";
        }

        // Go back to the main Default.aspx summary page
        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Default Page/Default.aspx");
        }
    }
}