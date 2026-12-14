using CSE445_Group_Project_Fall_2025.WordCountService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CSE445_Group_Project_Fall_2025.Pages.TryIt_Pages.WordCountService
{
    public partial class TryItCountService : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void WordCount(object sender, EventArgs e)
        {
            string word_input = Input_for_WordCount.Text;
            string result;

            // Call the WCF service
            using (Service1Client client = new Service1Client()) // Builds a WCF client proxy that talks to the host
            {
                result = client.WordCount(word_input); // Calls the WordCount method on the WCF service.
                                                       // The service processes the text, counts words,
                                                       // and returns the formatted result.
            }

            // Show result on this Try-It page
            Results_for_Word_Count.Text = result;

            // Update global counter (Application-level)
            Application.Lock(); // Locks so only one request updates at a time

            int current_countcalls = 0;  // Used to count the total number of WordCount service calls

            if (Application["TotalWordCountCalls"] != null) // If the global variable already exists
            {
                current_countcalls = (int)Application["TotalWordCountCalls"];
            }

            current_countcalls++; // Increment by one for this call
            Application["TotalWordCountCalls"] = current_countcalls; // Save back to application state

            Application.UnLock(); // Unlocks the application
        }




        // Go back to the main Default.aspx summary page
        protected void btnHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Default Page/Default.aspx");
        }
    }
}