<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="captcha.aspx.cs" Inherits="WebApplicationForCaptcha._Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>CAPTCHA Verification</title>
    <style>
        body {
            font-family: Arial;
            margin: 40px;
        }
        .container {
            border: 1px solid #ccc;
            padding: 20px;
            width: 400px;
        }
        .result {
            font-weight: bold;
            margin-top: 10px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>CAPTCHA Validator</h2>

            <asp:Button ID="btnGenerateCaptcha" runat="server" Text="Generate CAPTCHA" OnClick="btnGenerateCaptcha_Click" /><br /><br />

            <asp:Image ID="imgCaptcha" src="https://venus.sod.asu.edu/WSRepository/Services/ImageVerifier/Service.svc/GetImage/65hf" runat="server" /><br /><br />

            <asp:Label ID="lblPrompt" runat="server" Text="Enter the CAPTCHA:" /><br />
            <asp:TextBox ID="txtCaptchaInput" runat="server" Width="200px" /><br /><br />

            <asp:Button ID="btnVerify" runat="server" Text="Verify CAPTCHA" OnClick="btnVerify_Click" /><br /><br />

            <asp:Label ID="lblCaptchaResult" runat="server" CssClass="result" />
        </div>
    </form>
</body>
</html>

