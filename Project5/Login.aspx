<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="WebApplicationStopWords.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="Enter Username and then Password"></asp:Label>
            <br />
            <asp:TextBox ID="TextBoxUsername"  runat="server"></asp:TextBox>
            &nbsp;&nbsp;
            <asp:TextBox ID="TextBoxPassword"  runat="server"></asp:TextBox>
            &nbsp;&nbsp;&nbsp;
            <asp:Button ID="ButtonLogin" runat="server" Text="Try login!" OnClick="ButtonLogin_Click" />
            &nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="LabelError" runat="server" Text="filler"></asp:Label>
            <br />
            <br />
            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Sign Up" />
            <br />
            <br />
            <asp:Button ID="ButtonBack" runat="server" Text="Back to default page" OnClick="ButtonBack_Click" />
        </div>
    </form>
</body>
</html>
