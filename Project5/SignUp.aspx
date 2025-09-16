<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SignUp.aspx.cs" Inherits="Project5.SignUp"%>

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
            <asp:TextBox ID="TextBoxPassword"  runat="server"></asp:TextBox>
            <asp:Button ID="ButtonLogin" runat="server" Text="Sign Up!" OnClick="ButtonSignUp_Click" />
            <asp:Label ID="LabelError" runat="server" Text=""></asp:Label>
            &nbsp;&nbsp;&nbsp;&nbsp;
            <br />
            <asp:Button ID="ButtonBack" runat="server" Text="Back to default page" OnClick="ButtonBack_Click" />
        </div>
    </form>
</body>
</html>

