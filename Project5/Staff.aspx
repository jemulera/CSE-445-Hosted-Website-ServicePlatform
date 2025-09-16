<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Staff.aspx.cs" Inherits="WebApplicationStopWords.Staff" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="Admin Page"></asp:Label>
            <br />
            <asp:Label ID="Label2" runat="server" Text="click first button to log out and reset cookies"></asp:Label>
            <asp:Button ID="Button1" runat="server" Text="Log out" OnClick="Button1_Click" />
            <br />
            <asp:Label ID="Label3" runat="server" Text="click second button to go back to default page"></asp:Label>
            <asp:Button ID="Button2" runat="server" Text="To default page" OnClick="Button2_Click" />
        </div>
    </form>
</body>
</html>
