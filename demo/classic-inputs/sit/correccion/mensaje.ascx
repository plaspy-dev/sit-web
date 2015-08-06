<%@ Control Language="C#" AutoEventWireup="true" CodeFile="mensaje.ascx.cs" Inherits="sit_correcciones_mensaje" %>
<asp:Panel runat="server" ID="PAlerta" CssClass="ui-widget" Visible="true">
    <asp:Panel CssClass="ui-state-highlight ui-corner-all" runat="server" ID="PAlertaInside" style="padding: 0px 0.7em; margin-top: 20px;">
        <p><span class="ui-icon ui-icon-info" style="margin-right: 0.3em; float: left;"></span>
            <asp:Label runat="server" ID="LAlerta"></asp:Label>. <asp:Button runat="server" ID="BRechazar" Text="Rechazar" OnClientClick="addDialog('#dPCorreccion', '#dCorreccion', true); return false;" /></p>
    </asp:Panel>
</asp:Panel>
<div id="dPCorreccion">
<div id="dCorreccion" title="Rechazar corrección" class="hide">
<table style="width: 100%">
    <tr>
        <td>Motivo<asp:RequiredFieldValidator ControlToValidate="TMotivo" ErrorMessage="Por favor ingrese un motivo." 
	        ID="RMotivo" ValidationGroup="rechazar" runat="server" Display="Dynamic" SetFocusOnError="true"></asp:RequiredFieldValidator></td>
    </tr>
    <tr>
        <td><asp:TextBox runat="server" ID="TMotivo" Rows="4" Width="99%" TextMode="MultiLine"></asp:TextBox></td>
    </tr>
    <tr>
        <td align="right">
            <asp:Button runat="server" ID="BAceptar" Text="Aceptar" ValidationGroup="rechazar" OnClick="BAceptar_Click"></asp:Button>
            <asp:Button runat="server" ID="BCancelar" Text="Cancelar" CausesValidation="false" OnClientClick="$('#dCorreccion').dialog('close'); return false;" />
        </td>
    </tr>
</table>
</div>
</div>