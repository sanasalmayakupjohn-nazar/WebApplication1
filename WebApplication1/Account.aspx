<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master"
    AutoEventWireup="true"
    CodeBehind="Account.aspx.cs"
    Inherits="WebApplication1.WebForm5" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

<table class="w-100">

    <tr>
        <td class="auto-style1">
            <asp:Label ID="Label1" runat="server"
                Text="ACCOUNT NUMBER"></asp:Label>
        </td>
        <td>
            <asp:TextBox ID="TextBoxAc"
                runat="server"
                AutoPostBack="True"
                OnTextChanged="TextBoxAc_TextChanged">
            </asp:TextBox>
        </td>
    </tr>

    <tr>
        <td class="auto-style1">
            <asp:Button ID="Button2"
    runat="server"
    Text="PAY NOW"
    OnClick="Button2_Click"
    OnClientClick="if(document.getElementById('<%= TextBoxAc.ClientID %>').value==''){alert('Enter Account Number'); return false;}" />
        </td>
        <td></td>
    </tr>

    <!-- PANEL 1 -->
    <tr>
        <td colspan="2">
            <asp:Panel ID="Panel1" runat="server">

                <table class="w-100">
                    <tr>
                        <td class="auto-style3">ACCOUNT NAME</td>
                        <td>
                            <asp:TextBox ID="TBAcNam1"
                                runat="server"
                                ReadOnly="True"></asp:TextBox>
                        </td>
                    </tr>

                    <tr>
                        <td class="auto-style3">ACCOUNT BALANCE</td>
                        <td>
                            <asp:TextBox ID="TBBal1"
                                runat="server"
                                ReadOnly="True"></asp:TextBox>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <asp:Button ID="ButtonBalupdate"
                                runat="server"
                                Text="UPDATE BALANCE"
                                OnClick="ButtonBalupdate_Click" />
                        </td>
                        <td></td>
                    </tr>
                </table>

            </asp:Panel>
        </td>
    </tr>

    <!-- PANEL 2 -->
    <tr>
        <td colspan="2">
            <asp:Panel ID="Panel2" runat="server">

                ENTER ACCOUNT DETAILS

                <table class="w-100">
                    <tr>
                        <td>ACCOUNT NAME</td>
                        <td>
                            <asp:TextBox ID="TBAcNam2"
                                runat="server"></asp:TextBox>
                        </td>
                    </tr>

                    <tr>
                        <td>ACCOUNT BALANCE</td>
                        <td>
                            <asp:TextBox ID="TBBal2"
                                runat="server"></asp:TextBox>
                        </td>
                    </tr>
                </table>

                <asp:Button ID="Button1"
    runat="server"
    Text="ADD ACCOUNT"
    OnClick="Button1_Click"
    OnClientClick="if(document.getElementById('<%= TBAcNam2.ClientID %>').value=='' || document.getElementById('<%= TBBal2.ClientID %>').value==''){alert('Enter all fields'); return false;}" />
                <br />
                <asp:Label ID="Labelin"
                    runat="server"></asp:Label>

            </asp:Panel>
        </td>
    </tr>

    <!-- PANEL 3 -->
    <tr>
        <td colspan="2" align="center">
            <asp:Panel ID="Panel3"
                runat="server"
                Visible="false">

                <table>
                    <tr>
                        <td>CURRENT BALANCE</td>
                        <td>
                            <asp:TextBox ID="TBBalOld"
                                runat="server"
                                ReadOnly="true" />
                        </td>
                    </tr>

                    <tr>
                        <td>ADD AMOUNT</td>
                        <td>
                            <asp:TextBox ID="TBAddAmt"
                                runat="server" />
                        </td>
                    </tr>

                    <tr>
                        <td colspan="2" align="center">
                            <asp:Button ID="BtnSave"
    runat="server"
    Text="ADD TO ACCOUNT"
    OnClick="BtnSave_Click"
    OnClientClick="if(document.getElementById('<%= TBAddAmt.ClientID %>').value==''){alert('Enter amount'); return false;}" />
                        </td>
                    </tr>
                </table>

            </asp:Panel>
        </td>
    </tr>

</table>

</asp:Content>
