<%@ Control Language="C#" AutoEventWireup="true" CodeFile="nueva.ascx.cs" Inherits="sit_correccion_nueva" %>
<asp:UpdatePanel runat="server" ID="UP" style="display: inline;">
    <ContentTemplate>
        <asp:Button runat="server" ID="BCorreccion" Text="Solicitar Corrección" OnClick="BCorreccion_Click" CausesValidation="false" />
        <asp:Panel runat="server" ID="PNC" title="Nueva corrección" CssClass="hide" Visible="false">
        <table style="width: 100%">
            <tr>
                <td>Solicitud<asp:RequiredFieldValidator ControlToValidate="TMotivo" ErrorMessage="Por favor ingrese una solicitud." 
	                ID="RMotivo" ValidationGroup="nuevacorreccion" runat="server" Display="Dynamic" SetFocusOnError="true"></asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td><asp:TextBox runat="server" ID="TMotivo" Width="99%" Rows="4" TextMode="MultiLine"></asp:TextBox></td>
            </tr>
            <tr>
                <td align="right">
                    <asp:Button runat="server" ID="BAceptar" Text="Aceptar" ValidationGroup="nuevacorreccion" OnClick="BAceptar_Click"></asp:Button>
                    <asp:Button runat="server" ID="BCancelar" Text="Cancelar" CausesValidation="false" />
                </td>
            </tr>
        </table>
        </asp:Panel>
    </ContentTemplate>
</asp:UpdatePanel>