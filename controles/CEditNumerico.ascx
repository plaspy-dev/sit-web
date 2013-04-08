<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CEditNumerico.ascx.cs" Inherits="controles_CEditNumerico" %>
<asp:TextBox ID="TextBox1" runat="server" Width="80px"></asp:TextBox>
<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TextBox1"
    Display="Dynamic" Enabled="False" ErrorMessage="Por favor ingrese un número."
    SetFocusOnError="True"></asp:RequiredFieldValidator>
<asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="TextBox1"
    Display="Dynamic" ErrorMessage="Por favor ingrese un número." MaximumValue="999999999"
    MinimumValue="0" SetFocusOnError="True" Type="Integer"></asp:RangeValidator>
<asp:Literal ID="Literal1" runat="server"></asp:Literal>
