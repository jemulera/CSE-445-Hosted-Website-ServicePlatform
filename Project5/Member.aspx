<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Member.aspx.cs" Inherits="WebApplicationStopWords.Member" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Member Page - Stock Tracker</title>
    <style>
        body {
            font-family: Arial;
            margin: 40px;
        }
        .container {
            border: 1px solid #ccc;
            padding: 20px;
            width: 800px;
        }
        .stock-table {
            border-collapse: collapse;
            width: 100%;
            margin-top: 20px;
        }
        .stock-table th, .stock-table td {
            border: 1px solid #ddd;
            padding: 8px;
        }
        .stock-table th {
            background-color: #f2f2f2;
        }
        .actions {
            margin-top: 30px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <div class="container">

            <!-- Member Page Title -->
            <h2><asp:Label ID="Label1" runat="server" Text="Member Page - Stock Tracker"></asp:Label></h2>

            <!-- Owned Stocks Section -->
            <asp:GridView ID="gvOwnedStocks" runat="server" AutoGenerateColumns="False" CssClass="stock-table">
            <Columns>
                <asp:BoundField DataField="Ticker" HeaderText="Ticker" />
                <asp:BoundField DataField="BuyPrice" HeaderText="Price Bought" />
                <asp:BoundField DataField="CurrentPrice" HeaderText="Current Price" />
                <asp:BoundField DataField="AnalystConsensus" HeaderText="Analyst Consensus" />
            </Columns>
            </asp:GridView>


            <!-- Add Stock Section -->
            <div class="actions">
                <h4>Add Stock</h4>
                Ticker:
                <asp:TextBox ID="txtAddTicker" runat="server" Width="120px" />
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                Buy Price (optional):
                <asp:TextBox ID="txtAddPrice" runat="server" Width="120px" />
                &nbsp;&nbsp;&nbsp;
                <asp:Button ID="btnAddStock" runat="server" Text="Add Stock" OnClick="btnAddStock_Click" />
            </div>

            <!-- Remove Stock Section -->
            <div class="actions">
                <h4>Remove Stock</h4>
                Ticker to Remove:
                <asp:TextBox ID="txtRemoveTicker" runat="server" Width="120px" />
                &nbsp;&nbsp;&nbsp;
                <asp:Button ID="btnRemoveStock" runat="server" Text="Remove Stock" OnClick="btnRemoveStock_Click" />
            </div>

            <!-- Currency Selection Section -->
            <div class="actions">
                <h4>Select Display Currency</h4>
                <asp:DropDownList ID="ddlCurrency" runat="server">
                    <asp:ListItem Text="USD" Value="USD" />
                    <asp:ListItem Text="EUR" Value="EUR" />
                    <asp:ListItem Text="GBP" Value="GBP" />
                </asp:DropDownList>
                &nbsp;&nbsp;&nbsp;
                <asp:Button ID="btnSetCurrency" runat="server" Text="Set Currency" OnClick="btnSetCurrency_Click" />
            </div>

            <asp:Label ID="lblStatus" runat="server" ForeColor="Green" />

            <!-- Logout and Default Navigation -->
            <p><asp:Label ID="Label2" runat="server" Text="Click first button to log out and reset cookies"></asp:Label></p>
            <asp:Button ID="Button1" runat="server" Text="Log out" OnClick="Button1_Click" />

            <p><asp:Label ID="Label3" runat="server" Text="Click second button to go back to Default page"></asp:Label></p>
            <asp:Button ID="Button2" runat="server" Text="To Default Page" OnClick="Button2_Click" />

            <hr />

        </div>

    </form>
</body>
</html>

