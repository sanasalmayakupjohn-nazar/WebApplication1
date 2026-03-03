<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AdminHome.aspx.cs" Inherits="WebApplication1.WebForm2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style4 {
            width: 305px;
        }
        .auto-style6 {
            width: 475px;
        }
        .auto-style8 {
            left: 0px;
            top: 0px;
        }
        .auto-style9 {
            width: 322px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="w-100">
        <tr>
            <td class="auto-style4">&nbsp;</td>
            <td class="auto-style9">&nbsp;</td>
            <td class="auto-style6">&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="auto-style4">&nbsp;</td>
            <td class="auto-style9">&nbsp;</td>
            <td class="auto-style6">&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
       <tr>
    <td colspan="4" style="text-align:center;">
        <asp:LinkButton ID="LinkButton1" runat="server" PostBackUrl="~/Cartadd.aspx" ForeColor="#663300">
            ADD CATEGORY
        </asp:LinkButton>
        &nbsp;&nbsp; <!-- optional spacing between buttons -->
        <asp:LinkButton ID="LinkButton2" runat="server" PostBackUrl="~/Catedit.aspx" ForeColor="#663300">
            EDIT CATEGORY
        </asp:LinkButton>
    </td>
</tr>
        <tr>
            <td class="auto-style4">&nbsp;</td>
            <td class="auto-style9">&nbsp;</td>
            <td class="auto-style6">&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
       <tr>
    <td colspan="4" style="text-align:center;">
        <asp:LinkButton ID="LinkButton6" runat="server" ForeColor="#663300" PostBackUrl="~/AdminManagingUser.aspx">
            MANAGING USER ACTIVITIES
        </asp:LinkButton>
    </td>
</tr>
<tr>
    <td colspan="4" style="text-align:center;">
        <asp:Button ID="ButtonFB" runat="server" CssClass="auto-style8" OnClick="ButtonFB_Click" 
                    Text="VIEW USER FEEDBACK" PostBackUrl="~/AdminFB.aspx" />
    </td>
</tr>
    </table>
</asp:Content>
