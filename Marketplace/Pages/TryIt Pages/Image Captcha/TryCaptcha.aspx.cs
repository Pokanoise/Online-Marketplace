using System;
using System.Web.UI;

namespace Assignment05
{
    public partial class TryCaptcha : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnBackToHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Default%20Page/Default.aspx");
        }
    }
}