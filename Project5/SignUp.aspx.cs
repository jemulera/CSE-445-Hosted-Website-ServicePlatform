using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using EncryptionDLL;

namespace Project5
{
	public partial class SignUp : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{

		}

        protected void ButtonSignUp_Click(object sender, EventArgs e)
        {
            string newUsername = TextBoxUsername.Text.Trim();//get from input
            string newPassword = TextBoxPassword.Text.Trim();

            string xmlPath = Server.MapPath("~/App_Data/Users.xml");//find path to file
            XmlDocument document = new XmlDocument();
            document.Load(xmlPath);

            XmlNode existingUser = document.SelectSingleNode($"/Users/User[Username='{newUsername}']");//check exists
            if (existingUser != null)//if exists then say it exists
            {
                LabelError.Text = "Username exists!";
                return;
            }

            //Generate Salt & Encrypted Password
            var enc = new Encryption();
            byte[] salt = enc.GenerateSalt();
            byte[] key = enc.DeriveKey(newPassword, salt);
            string encryptedPassword = enc.EncryptString(newPassword, key);

            XmlNode root = document.DocumentElement;
            //create user part
            XmlElement newUser = document.CreateElement("User");
            //create username part
            XmlElement usernameNode = document.CreateElement("Username");
            usernameNode.InnerText = newUsername;
            newUser.AppendChild(usernameNode);
            //create pass part
            XmlElement passwordNode = document.CreateElement("Password");
            passwordNode.InnerText = encryptedPassword;
            newUser.AppendChild(passwordNode);
            //create role part
            XmlElement roleNode = document.CreateElement("Role");
            roleNode.InnerText = "member";
            newUser.AppendChild(roleNode);
            //create salt part
            XmlElement saltNode = document.CreateElement("Salt");
            saltNode.InnerText = enc.ExportByteArray(salt);
            newUser.AppendChild(saltNode);

            //append to file
            root.AppendChild(newUser);
            document.Save(xmlPath);

            Response.Redirect("Login.aspx");
        }

        protected void ButtonBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("Default.aspx");
        }
    }
}