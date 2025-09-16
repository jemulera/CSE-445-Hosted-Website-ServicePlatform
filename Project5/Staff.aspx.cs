using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace WebApplicationStopWords
{
    public partial class Staff : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //cookie checker for member
            if (Request.Cookies["UserInfo"] != null) //find if cookie
            {
                string role = Request.Cookies["UserInfo"]["Role"];

                if (role == "member") //if member cookie
                {
                    Response.Redirect("Member.aspx");
                }

                else if (role == "admin")//if logged in as staff
                {
                    Response.Redirect("Admin.aspx");
                }
            }
            else
            {
                Response.Redirect("Login.aspx");
            }

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            //this button redirects to default AND gets rid of cookies

            HttpCookie userCookie = HttpContext.Current.Request.Cookies["UserInfo"];
            if (userCookie != null)
            {
                userCookie.Expires = DateTime.Now.AddMinutes(-1); // Expire the cookie immediately
                HttpContext.Current.Response.Cookies.Add(userCookie); // Or use Delete() if available
            }

            Response.Redirect("Default.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            //this button redirects to default
            Response.Redirect("Default.aspx");
        }
    }
}