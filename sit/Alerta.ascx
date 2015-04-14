<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Alerta.ascx.cs" Inherits="sit_Alerta" %>
<asp:Panel runat="server" ID="PAlerta" CssClass="ui-widget">
    <asp:Panel CssClass="ui-state-highlight ui-corner-all" runat="server" ID="PAlertaInside" style="padding: 0px 0.7em; margin-bottom: 10px;">
        <p><span class="ui-icon ui-icon-info" style="margin-right: 0.3em; float: left;margin-top:7px;"></span>
            <asp:HyperLink runat="server" ID="H" Text="Ver actual" style="float:right"></asp:HyperLink>
            <asp:Label runat="server" ID="LA"></asp:Label><br /></p>
    </asp:Panel>
</asp:Panel>