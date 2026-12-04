<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Test.aspx.cs" Inherits="Crafting.Test" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Repeater ID="Repeater1" runat="server">

                    <ItemTemplate>

                        <asp:Literal ID="litFirstName" runat="server"></asp:Literal>

                        <br />
                    </ItemTemplate>
            </asp:Repeater>
        </div>
    </form>
</body>
</html>
