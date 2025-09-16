<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Admin.aspx.cs" Inherits="Project5.Admin" %>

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
            <br />
            <asp:Label ID="Label4" runat="server" Text="Add Staff Members below"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox><asp:TextBox ID="TextBox2" runat="server"></asp:TextBox><asp:Button ID="Button3" runat="server" Text="Create Staff" OnClick="Button3_Click" />
            &nbsp;<asp:Label ID="LabelError" runat="server" Text=" "></asp:Label>
            <br />
            <asp:Label ID="Label5" runat="server" Text="Username"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:Label ID="Label6" runat="server" Text="Password"></asp:Label>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Button ID="ButtonDelete" runat="server" Text="Delete Staff User" OnClick="ButtonDelete_Click" />
            <br />
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="true"></asp:GridView>
        </div>
    </form>
</body>
</html>

