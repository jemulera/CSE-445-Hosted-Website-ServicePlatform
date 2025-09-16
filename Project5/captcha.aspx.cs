using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Net.Http;

namespace WebApplicationForCaptcha
{
    public partial class _Default : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnGenerateCaptcha_Click(object sender, EventArgs e)
    {
        // Step 1: Request string from the RESTful service
        string length = "5";
        string stringUrl = $"https://venus.sod.asu.edu/WSRepository/Services/ImageVerifier/Service.svc/GetVerifierString/{length}";

        using (var client = new System.Net.WebClient())
        {
            string captchaString = client.DownloadString(stringUrl).Replace("\"", ""); // Remove quotes from JSON string
            Session["captcha"] = captchaString;

            // Step 2: Set image from the captcha string
            string imageUrl = $"https://venus.sod.asu.edu/WSRepository/Services/ImageVerifier/Service.svc/GetImage/{captchaString}";
            imgCaptcha.ImageUrl = imageUrl;
        }
    }

    protected void btnVerify_Click(object sender, EventArgs e)
    {
        string expected = "65hf";
        string userInput = txtCaptchaInput.Text.Trim();

        if (!string.IsNullOrEmpty(expected) && userInput.Equals(expected, StringComparison.OrdinalIgnoreCase))
        {
            Response.Redirect("Login.aspx");
        }
        else
        {
            lblCaptchaResult.Text = "CAPTCHA Failed. Try again.";
            lblCaptchaResult.ForeColor = System.Drawing.Color.Red;
        }
    }
}
}