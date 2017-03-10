<%@ Page Title="Configuración" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="configuracionSIT.aspx.cs" Inherits="administrador_configuracionSIT" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<table>
    <tr>
        <td>Longitud número celular</td>
        <td><asp:TextBox runat="server" ID="TMin"></asp:TextBox></td>
        <td>Longitud documento de identidad</td>
        <td><asp:TextBox runat="server" ID="TDocumento"></asp:TextBox></td>
    </tr>
    <tr class="altrow">
        <td>Longitud serial batería</td>
        <td><asp:TextBox runat="server" ID="TBateria"></asp:TextBox></td>
        <td>Longitud número teléfonico del usuario</td>
        <td><asp:TextBox runat="server" ID="TTelefono"></asp:TextBox></td>
    </tr>
    <tr>
        <td>Longitud del número de guía</td>
        <td><asp:TextBox runat="server" ID="TGuia"></asp:TextBox></td>
        <td>Número de impresiones por usuario</td>
        <td><asp:TextBox runat="server" ID="TImpresiones" CssClass="entero"></asp:TextBox></td>
    </tr>
    <tr class="altrow">
        <td>Formato</td>
        <td><asp:TextBox runat="server" ID="TFactura" AutoPostBack="true" ontextchanged="TFactura_TextChanged"></asp:TextBox></td>
        <td>Probar</td>
        <td><asp:UpdatePanel runat="server" UpdateMode="Conditional">
            <ContentTemplate>
            <asp:TextBox runat="server" ID="TProbarFactura"></asp:TextBox>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="TFactura" />
            </Triggers>
            </asp:UpdatePanel>
        </td>
    </tr>
    <tr>
        <td colspan="4"><asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label><asp:ValidationSummary runat="server" /></td>
    </tr>
    <tr>
        <td colspan="4" align="right"><asp:Button runat="server" ID="BAceptar" Text="Aceptar" onclick="BAceptar_Click" />
        <asp:Button runat="server" ID="BCancelar" Text="Cancelar" CausesValidation="false" onclick="BCancelar_Click" /></td>
    </tr>
    <tr>
        <td>&nbsp;</td>
    </tr>
    <tr>
        <td class="tdHeader" colspan="4">Reiniciar</td>
    </tr>
    <tr>
        <td colspan="4" class="tda">
            <asp:Button runat="server" ID="BExtensionGarantia" Text="Reconstruir Garantías" 
                CausesValidation="false" onclick="BExtensionGarantia_Click" OnClientClick="return confirm('Esta operación puede tardar unos minutos.¿Esta seguro de reconstruir las tablas?');" />
            <asp:Button runat="server" ID="BDomicilios" Text="Reconstruir Domicilios" 
                CausesValidation="false" onclick="BDomicilios_Click" OnClientClick="return confirm('Esta operación puede tardar unos minutos.¿Esta seguro de reconstruir las tablas?');" />
            <asp:Button runat="server" ID="BCache" Text="Eliminar Cache" CausesValidation="false" OnClick="BCache_Click" />
        </td>
    </tr>
</table>
</asp:Content>

