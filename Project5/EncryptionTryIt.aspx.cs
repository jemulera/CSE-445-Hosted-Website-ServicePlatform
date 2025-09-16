using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EncryptionDLL;

namespace Project5
{
	public partial class EncryptionTryIt : System.Web.UI.Page
	{

		protected void Page_Load(object sender, EventArgs e)
		{

		}

        protected void Button1_Click(object sender, EventArgs e)
        {
            string plainText = Text1.Text.Trim();


            var enc = new Encryption();
            byte[] salt = enc.GenerateSalt();
            byte[] key = enc.DeriveKey(plainText, salt);
            string encryptedText = enc.EncryptString(plainText, key);

            Label1.Text = "Generated Salt: " + enc.ExportByteArray(salt);
            Label2.Text = "Encrypted Text: " + encryptedText;

        }

        protected void Button2_Click(object sender, EventArgs e)
        {

            string encryptedText = Text2.Text.Trim();
            string originalText = Text4.Text.Trim();
            string salt = Text3.Text.Trim();

            var enc = new Encryption();
            byte[] key = enc.DeriveKey(originalText, enc.ImportByteArray(salt));
            string decryptedString = enc.DecryptString(encryptedText, key);

            Label5.Text = "Decrypted Text: " + decryptedString;

        }
    }
}