using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using EncryptionDLL;

namespace WebApplicationStopWords
{
    public partial class Login : System.Web.UI.Page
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
                else if (role == "admin")//if admin cookie
                {
                    Response.Redirect("Admin.aspx");
                }
                else if (role == "staff")
                {
                    Response.Redirect("Staff.aspx");
                }
            }
        }

        protected void ButtonBack_Click(object sender, EventArgs e)
        {
            //redirect page
            Response.Redirect("Default.aspx");
        }

        protected void ButtonLogin_Click(object sender, EventArgs e)
        {
            //need to add an if checker for login status on xml page
            //if login exists, take to which ever role page
            //if admin
            //if member

            string username = TextBoxUsername.Text.Trim(); //get inputs
            string password = TextBoxPassword.Text.Trim();
            string role = string.Empty;

            string xmlPath = Server.MapPath("~/App_Data/Users.xml");//get xml file path
            XmlDocument doc = new XmlDocument();
            doc.Load(xmlPath);
            XmlNode userNode = doc.SelectSingleNode($"/Users/User[Username='{username}']"); //select if exist

            if (userNode != null)
            {
                //Get user salt
                string salt = userNode["Salt"].InnerText;

                var enc = new Encryption();
                byte[] key = enc.DeriveKey(password, enc.ImportByteArray(salt));
                string decryptedPass = enc.DecryptString(userNode["Password"].InnerText, key);


                if (decryptedPass == password)
                {
                    //get the 
                    role = userNode["Role"].InnerText;

                    // set the cookie

                    HttpCookie userCookie = new HttpCookie("UserInfo");
                    userCookie["Username"] = username;
                    userCookie["Role"] = role;
                    userCookie.Expires = DateTime.Now.AddMinutes(2);
                    Response.Cookies.Add(userCookie);

                    //redirection based on role
                    if (role == "admin")
                    {
                        Response.Redirect("Admin.aspx");
                    }
                    else if (role == "member")
                    {
                        Response.Redirect("Member.aspx");
                    }
                } else
                {
                    LabelError.Text = "Invalid credentials";
                }

            }
            else
            {
                //credentials do not match the xml file
                LabelError.Text = "Invalid credentials";
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("SignUp.aspx");
        }
    }
}