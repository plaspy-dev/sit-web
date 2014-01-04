<%@ Control Language="C#" AutoEventWireup="true" CodeFile="pqr.ascx.cs" Inherits="callcenter_pqr" %>
<asp:Panel runat="server" ID="PPQR" Visible="false">
    <div id="dPQR" class="hide" title="ODS <%= ViewState["ods"].ToString() %> - Escalamiento">
        <table>
            <tr>
                <td>Nombre titular<asp:RequiredFieldValidator ControlToValidate="TTitular" ErrorMessage="Por favor ingrese un titular." ValidationGroup="pqr" ID="RequiredFieldValidator9" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                <td colspan="3"><asp:TextBox CssClass="mayus" runat="server" ID="TTitular" Width="100%"></asp:TextBox></td>
            </tr>
            <tr>
                <td>Teléfono contacto<asp:RequiredFieldValidator ControlToValidate="TTelefonoPQR" ErrorMessage="Por favor ingrese un teléfono." ValidationGroup="pqr" ID="RequiredFieldValidator10" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                <td><asp:TextBox CssClass="mayus" runat="server" ID="TTelefonoPQR"></asp:TextBox></td>
                <td>E-Mail<asp:RequiredFieldValidator ControlToValidate="TEmail" ErrorMessage="Por favor ingrese una dirección de correo." ValidationGroup="pqr" ID="RequiredFieldValidator11" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ValidationGroup="pqr" 
                        ID="RegularExpressionValidator2" ControlToValidate="TEmail" 
                        ErrorMessage="Por favor ingrese una direción de correo valida." 
                        Display="Dynamic" SetFocusOnError="true" runat="server" 
                        ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" >*</asp:RegularExpressionValidator></td>
                <td><asp:TextBox CssClass="minus" runat="server" ID="TEmail"></asp:TextBox></td>                        
            </tr>
            <tr>
                <td>Motivo<asp:RequiredFieldValidator ControlToValidate="TMotivo" ErrorMessage="Por favor ingrese un motivo." ValidationGroup="pqr" ID="RequiredFieldValidator12" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                <td colspan="3"><asp:TextBox CssClass="mayus" runat="server" ID="TMotivo" TextMode="MultiLine" Width="100%"></asp:TextBox></td>
            </tr>
            <tr>
                <td colspan="4"><asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="pqr" /></td>
            </tr>
            <tr>
                <td colspan="4" align="right"><asp:Button runat="server" ID="BAceptarPQR" Text="Aceptar" ValidationGroup="pqr" OnClick="BAceptarPQR_Click" />
                <asp:Button runat="server" ID="BCancelarPQR" Text="Cancelar" CausesValidation="false" onclick="BCancelarPQR_Click" />
                </td>
            </tr>
        </table>
    </div>
</asp:Panel>