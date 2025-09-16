<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EncryptionTryIt.aspx.cs" Inherits="Project5.EncryptionTryIt" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:TextBox runat="server" id="Text1" type="text" />
            <asp:Button ID="Button1" runat="server" Text="Encrypt" OnClick="Button1_Click" />
        </div>
        <div>
        <asp:Label ID="Label1" runat="server" Text="Generated Salt Will Appear Here"></asp:Label>
        </div>
        <div>
        <asp:Label ID="Label2" runat="server" Text="Encrypted Text Will Appear Here"></asp:Label>
        </div>
        <br />
        <div>
            <asp:Label ID="Label3" runat="server" Text="Enter Encrypted Text Here"></asp:Label>
            <asp:TextBox runat="server" id="Text2" type="text" />
        </div>
        <div>
            <asp:Label ID="Label6" runat="server" Text="Enter Original Text Here"></asp:Label>
            <asp:TextBox runat="server" id="Text4" type="text" />
        </div>
        <div>
            <asp:Label ID="Label4" runat="server" Text="Enter Salt Here"></asp:Label>
            <asp:TextBox runat="server" id="Text3" type="text" />
            <asp:Button ID="Button2" runat="server" Text="Decrypt" OnClick="Button2_Click" />
        </div>
        <div>
            <asp:Label ID="Label5" runat="server" Text="Decrypted Text Will appear Here"></asp:Label>
        </div>

    </form>
</body>
</html>
