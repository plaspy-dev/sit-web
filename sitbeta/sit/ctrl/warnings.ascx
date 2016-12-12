<%@ Control Language="C#" AutoEventWireup="true" CodeFile="warnings.ascx.cs" Inherits="sit_ctrl_warnings" %>
<asp:Repeater runat="server" ID="R">
    <ItemTemplate>
        <div class="alert alert-warning"><%# Eval("Nombre") %></div>
    </ItemTemplate>
</asp:Repeater>