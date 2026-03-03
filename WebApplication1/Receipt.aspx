<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Receipt.aspx.cs" Inherits="WebApplication1.Payment" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style2 {
            width: 679px;
        }
        .auto-style3 {
            width: 679px;
            height: 57px;
        }
        .auto-style4 {
            height: 57px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="w-100">
        <tr>
            <td class="auto-style2">
                <asp:Label ID="Label1" runat="server" Text="PAYMENT CONFIRMATION"></asp:Label>
            </td>
            <td>
                <asp:Label ID="Label3" runat="server" Text="PAYMENT SUCCESS!"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="auto-style3">Bill Number:</td>
            <td class="auto-style4">
                <asp:Label ID="LabelBillId" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="auto-style3">Name:</td>
            <td class="auto-style4">
                <asp:Label ID="LabelName" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="auto-style2">
                Address:</td>
            <td>
                <asp:Label ID="LabelAddress" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="auto-style2">
                Purchase Date:</td>
            <td>
                <asp:Label ID="LabelDate" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="auto-style2">
                Product List:</td>
            <td>
                <asp:Label ID="LabelProducts" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="auto-style2">
                Total:</td>
            <td>
                <asp:Label ID="LabelTotal" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="auto-style3">
                &nbsp;</td>
            <td class="auto-style4">
            </td>
        </tr>
        <tr>
            <td class="auto-style2">
                &nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="auto-style2">
               <asp:Panel ID="PanelFeedback" runat="server" Width="800px" 
    BackColor="#f5f5f5" Padding="20px" BorderStyle="Solid" BorderWidth="1">

    <asp:Label ID="Label2" runat="server" 
        Text="Enter your feedback:">
    </asp:Label>

    <br /><br />

    <asp:TextBox ID="TextFB" runat="server" 
        TextMode="MultiLine" 
        Rows="5" 
        Width="600px">
    </asp:TextBox>

    <br /><br />

    <asp:Button ID="ButtonSBMT" runat="server" 
        Text="SUBMIT" 
        OnClick="ButtonSBMT_Click" />

    <br /><br />

    <asp:Label ID="LabelSUCS" runat="server" 
        ForeColor="Green">
    </asp:Label>

</asp:Panel>
            </td>
        </tr>
    </table>
</asp:Content>
