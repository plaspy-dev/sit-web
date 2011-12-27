<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CEditTime.ascx.cs" Inherits="CEditTime" %>
<asp:TextBox ID="TextBox1" runat="server" MaxLength="10" Width="70px"></asp:TextBox>&nbsp;<asp:Button
    ID="Button2" runat="server" CausesValidation="False" Text="..." UseSubmitBehavior="False" />
<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TextBox1"
    Display="Dynamic" Enabled="False" ErrorMessage="Por favor ingrese una fecha."
    SetFocusOnError="True">*</asp:RequiredFieldValidator>
<asp:CustomValidator ID="CustomValidator1" runat="server" ControlToValidate="TextBox1"
    Display="Dynamic" ErrorMessage="Por favor ingrese la fecha en formato AAAA-MM-DD"
    SetFocusOnError="True" ClientValidationFunction="OnDateValidate">*</asp:CustomValidator>
<asp:Literal ID="Literal1" runat="server"></asp:Literal>
