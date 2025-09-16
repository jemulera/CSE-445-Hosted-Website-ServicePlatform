using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Data;

namespace Project5
{
    public partial class Admin : System.Web.UI.Page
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

                else if (role == "staff")//if logged in as staff
                {
                    Response.Redirect("Staff.aspx");
                }
            }
            else
            {
                Response.Redirect("Login.aspx");
            }

            //load table of staff
            if (!IsPostBack)
            {
                LoadXmlToGrid();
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

            Response.Redirect("default.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            //this button redirects to default
            Response.Redirect("default.aspx");
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            //this button creates a staff entry and adds it to Staff.Xml
            string newUsername = TextBox1.Text.Trim();//get from input username
            string newPassword = TextBox2.Text.Trim();//password

            string xmlPath = Server.MapPath("~/App_Data/Staff.xml");//find path to file
            XmlDocument document = new XmlDocument();
            document.Load(xmlPath);

            XmlNode existingUser = document.SelectSingleNode($"/Users/User[Username='{newUsername}']");//check exists
            if (existingUser != null)//if exists then say it exists
            {
                LabelError.Text = "Staff Username exists!";
                return;
            }

            XmlNode root = document.DocumentElement;
            //create user part
            XmlElement newUser = document.CreateElement("User");
            //create username part
            XmlElement usernameNode = document.CreateElement("Username");
            usernameNode.InnerText = newUsername;
            newUser.AppendChild(usernameNode);
            //create pass part
            XmlElement passwordNode = document.CreateElement("Password");
            passwordNode.InnerText = newPassword;
            newUser.AppendChild(passwordNode);
            //create role part
            XmlElement roleNode = document.CreateElement("Role");
            roleNode.InnerText = "staff";
            newUser.AppendChild(roleNode);

            //append to file
            root.AppendChild(newUser);
            document.Save(xmlPath);

            LoadXmlToGrid();
            LabelError.Text = "STAFF account created successfully!";
        }

        private void LoadXmlToGrid()
        {
            DataSet set = new DataSet();
            string xmlPath = Server.MapPath("~/App_Data/Staff.xml");
            set.ReadXml(xmlPath);

            GridView1.DataSource = set.Tables[0];
            GridView1.DataBind();
        }

        protected void ButtonDelete_Click(object sender, EventArgs e)
        {
            string userdelete = TextBox1.Text.Trim();//get user
            string xmlPath = Server.MapPath("~/App_Data/Staff.xml");//find path to file
            XmlDocument document = new XmlDocument();
            document.Load(xmlPath);

            XmlNode userNode = document.SelectSingleNode($"/Users/User[Username='{userdelete}']");
            if (userNode != null)
            {
                XmlNode root = document.DocumentElement;
                root.RemoveChild(userNode);
                document.Save(xmlPath);

                LoadXmlToGrid();
                LabelError.Text = "STAFF account deleted successfully!";
            }
            else
            {
                LabelError.Text = "STAFF username not found!";
            }
        }
    }
}
