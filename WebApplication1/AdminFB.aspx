<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminFB.aspx.cs" Inherits="WebApplication1.AdminFB" %>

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
        <div style="text-align:center; padding:20px;">
         <h2 style="color:#663300; font-family:Arial, sans-serif; margin-bottom:20px;">
                Feedback Details
            </h2>

        <div>
            <asp:GridView ID="GridViewFb" runat="server" AutoGenerateColumns="False" OnRowCommand="GridViewFb_RowCommand" DataKeyNames="Fb_Id,User_Email,User_Name" Height="627px" Width="1372px">
    <Columns>
        <asp:BoundField DataField="Fb_Id" HeaderText="ID" ReadOnly="true" />
        <asp:BoundField DataField="User_Name" HeaderText="User" ReadOnly="true" />
        <asp:BoundField DataField="Fb_Msg" HeaderText="Feedback" ReadOnly="true" />

        <asp:TemplateField HeaderText="Reply">
            <ItemTemplate>
                <asp:TextBox ID="TextFbReply" runat="server" Text='<%# Bind("Fb_RpMsg") %>'></asp:TextBox>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Status">
            <ItemTemplate>
                <asp:DropDownList ID="DropFbStatus" runat="server">
                    <asp:ListItem Text="ACTIVE" Value="ACTIVE"></asp:ListItem>
                    <asp:ListItem Text="CLOSED" Value="CLOSED"></asp:ListItem>
                    <asp:ListItem Text="RESPONDED" Value="RESPONDED"></asp:ListItem>
                </asp:DropDownList>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Update">
            <ItemTemplate>
                <asp:Button ID="BtnUpdateFb" runat="server" Text="Update" 
                    CommandName="UpdateFb" CommandArgument='<%# Eval("Fb_Id") %>' />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>

<br />
<asp:Label ID="LabelMsg" runat="server" ForeColor="Green"></asp:Label>
 </div>
        </div>
    </form>
</body>
</html>
