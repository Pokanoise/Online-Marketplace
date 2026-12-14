using System;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace Assignment05
{
    public partial class Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //Count Member Profiles
                try
                {
                    string path = Server.MapPath("~/App_Data/Member.xml");

                    if (System.IO.File.Exists(path))
                    {
                        // Load the XML document
                        System.Xml.Linq.XDocument doc = System.Xml.Linq.XDocument.Load(path);

                        // Count <Member> elements under the root
                        int memberCount = doc.Root.Elements("Member").Count();

                        lblTotalMemberProfiles.Text = memberCount.ToString();
                    }
                    else
                    {
                        lblTotalMemberProfiles.Text = "0";
                    }
                }
                catch
                {
                    lblTotalMemberProfiles.Text = "Error";
                }
            }

            // These update on every request
            total_sessionsactive.Text = Convert.ToString(Application["TotalSessions"] ?? "0");
            total_number_of_requests.Text = Convert.ToString(Application["TotalNumberOfRequests"] ?? "0");
            Calls_for_WordCount.Text = Convert.ToString(Application["TotalWordCountCalls"] ?? "0");
            Time_of_startup.Text = Convert.ToString(Application["BootupTime"] ?? "Not set");
        }


        // Navigate to Member Page
        protected void btnMemberPage_Click(object sender, EventArgs e)
        {
            // check authentication cookie: if already logged in as Member, skip login
            HttpCookie auth = Request.Cookies["OnlineStoreAuth"];

            if (auth != null && string.Equals(auth["Role"], "Member", StringComparison.OrdinalIgnoreCase))
            {
                // already authenticated as Member -> go straight to Member page
                Response.Redirect("~/Pages/Member%20Page/Member.aspx");
            }
            else
            {
                // not logged in or wrong role -> go to login with Member pre-selected
                Response.Redirect("~/Pages/Login%20Page/Login.aspx?role=Member");
            }
        }

        // Navigate to Staff Page
        protected void btnStaffPage_Click(object sender, EventArgs e)
        {
            // check authentication cookie: if already logged in as Staff, skip login
            HttpCookie auth = Request.Cookies["OnlineStoreAuth"];

            if (auth != null &&
                string.Equals(auth["Role"], "Staff", StringComparison.OrdinalIgnoreCase))
            {
                // already authenticated as Staff -> go straight to Staff page
                Response.Redirect("~/Pages/Staff%20Page/Staff.aspx");
            }
            else
            {
                // not logged in or wrong role -> go to login with Staff pre-selected
                Response.Redirect("~/Pages/Login%20Page/Login.aspx?role=Staff");
            }
        }

        // TryIt button for Captcha
        protected void btnTryCaptcha_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/TryIt%20Pages/Image%20Captcha/TryCaptcha.aspx");
        }

        // TryIt button for PasswordStrength service
        protected void btnTryPasswordStrength_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/TryIt%20Pages/PasswordStrength/TryItPasswordStrength.aspx");
        }

        // TryIt button for Password Hashing DLL
        protected void btnTryPasswordDll_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/TryIt%20Pages/PasswordStrength/TryItPasswordDll.aspx");
        }

        // TryIt button for Shopping Services
        protected void btnTryService1_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/TryIt%20Pages/Shopping%20Service/TryItService.aspx");
        }

        // TryIt button for Word Count Service
        protected void btnWordCountService_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/TryIt%20Pages/WordCountService/TryItCountService.aspx");

        }

    }
}