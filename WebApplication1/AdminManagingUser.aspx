<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminManagingUser.aspx.cs" Inherits="WebApplication1.AdminManagingUser" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    </head>
<body style="
    min-height:100vh;
    margin:0;
    background: linear-gradient(225deg, white 50%,  tan 50%);
">
    <form id="form1" runat="server">
        <div>
            USER LIST:<br />
            <br />
            <asp:DropDownList ID="DropDownUsers" runat="server"></asp:DropDownList>
            <br />
            <br />
            <br />
            <br />
<asp:RadioButtonList ID="RadioStatus" runat="server">
    <asp:ListItem Text="ACTIVE" Value="ACTIVE"></asp:ListItem>
    <asp:ListItem Text="BLOCKED" Value="BLOCKED"></asp:ListItem>
</asp:RadioButtonList>
            <br />
<asp:Button ID="BtnUpdateStatus" runat="server" Text="Update Status" OnClick="BtnUpdateStatus_Click" />
<br /><br />
<asp:Label ID="LabelMessage" runat="server" ForeColor="Red"></asp:Label>

        </div>
    </form>
</body>
</html>
