using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
/*
 * This file will control the application wide events. Some of those things are: 
 * 1) When each requests happen 
 * 2) When the user starts the session
 * 3) When the applicarion first opens
 */

namespace CSE445_Group_Project_Fall_2025
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
            Application["BootupTime"] = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.Now, "US Mountain Standard Time");// Store application boot time in Mountain Standard Time
            // These will be the global counters
            Application["TotalSessions"] = 0; //Total sessions that are started/open
            Application["TotalNumberOfRequests"] = 0; //allows for the requests to be updated as they happen. HTTP requests
            Application["TotalWordCountCalls"] = 0; //counts the number times the word is used in WCF service is used
   
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            Application.Lock();//Locks the program so that one user can make changes and more than one user can't update it

            int totalSessions = 0;
            if (Application["TotalSessions"] != null) //Had ti implment this because it the number of sessions would not reset after closing applcatrion
                                                      //Only used as a safety percaustion to  Avoid a crash.
            {
                totalSessions = (int)Application["TotalSessions"];
            }

            totalSessions++; //Increases the session total by one
            Application["TotalSessions"] = totalSessions; //Default.asp knows the value that it is supposed to display

            Application.UnLock();//Unlocks the program
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            string request_path = Request.Path.ToLower();//Get the current request path in lower case

            string file_extension = VirtualPathUtility.GetExtension(request_path);//This make sure that it will only count
                                                                                  //the requests for .aspx pages or .svc servics are not anything else

            if (file_extension != ".aspx" && file_extension != ".svc") //This will prevent the TotalNumberOfRequests being incremnted by two whwn it should be one
            {
                return; //Since we don't care about these pages, we are going to ignore these
            }

            Application.Lock();  //Locks the program so that one user can make changes
                                 //and more than one user can't update it

            int requests_total = 0; //Starts the requests total at 0 since a request has not been given yet

            if (Application["TotalNumberOfRequests"] != null)  //This is prenent the value from not being null and is
                                                               //used to avoid a crash
            {
                requests_total = (int)Application["TotalNumberOfRequests"];
            }

            requests_total++;  //Will increase the total request count by one when called
            Application["TotalNumberOfRequests"] = requests_total;

            Application.UnLock(); //Unlocks the program
        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {

        }

        protected void Session_End(object sender, EventArgs e)
        {

        }

        protected void Application_End(object sender, EventArgs e)
        {

        }
    }
}