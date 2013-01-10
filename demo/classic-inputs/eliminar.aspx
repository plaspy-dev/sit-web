<%@ Page Title="Eliminar ODS" Language="C#" MasterPageFile="~/ingreso.master" AutoEventWireup="true" CodeFile="eliminar.aspx.cs" Inherits="eliminar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script type="text/javascript">
    $(function() {
        $("#<%= HNumero.ClientID %>").click(function() {

            external.getODS($(this).attr("href"));
            return false;
        });
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<table>
    <tr>
        <td>Orden de servicio</td>
        <td><asp:TextBox runat="server" ID="TODS"></asp:TextBox>
        <asp:RequiredFieldValidator ControlToValidate="TODS" ErrorMessage="Por favor ingrese una ODS." ID="RequiredFieldValidator4" runat="server" Display="Dynamic" SetFocusOnError="true"></asp:RequiredFieldValidator>
            <asp:RangeValidator ID="RangeValidator1" runat="server" 
                ErrorMessage="Por favor ingrese un numero." ControlToValidate="TODS" 
                Display="Dynamic" MaximumValue="999999999" MinimumValue="1" 
                SetFocusOnError="True" Type="Integer"></asp:RangeValidator>
        </td>
        <td><asp:Button runat="server" ID="BEliminar" Text="Buscar" 
                onclick="BEliminar_Click" /></td>
    </tr>
    <tr>
        <td colspan="3" class="tabs">
        </td>
    </tr>
    <tr>
        <td colspan="3">
            <asp:Panel runat="server" ID="PODS" Visible="false">
                <table style="border-collapse: collapse">
                    <tr class="GridRow">
                        <td>Número</td>
                        <td><asp:HyperLink runat="server" ID="HNumero"></asp:HyperLink></td>
                    </tr>
                    <tr class="GridAltRow">
                        <td>Usuario</td>
                        <td><asp:Label runat="server" ID="LUsuario"></asp:Label></td>
                    </tr>
                    <tr class="GridRow">
                        <td>CAC</td>
                        <td><asp:Label runat="server" ID="LCAC"></asp:Label></td>
                    </tr>
                    <tr class="GridAltRow">
                        <td>Modelo</td>
                        <td><asp:Label runat="server" ID="LModelo"></asp:Label></td>
                    </tr>
                    <tr class="GridRow">
                        <td>IMEI</td>
                        <td><asp:Label runat="server" ID="LIMEI"></asp:Label></td>
                    </tr>
                    <tr class="GridAltRow">
                        <td><asp:Button runat="server" ID="BConfirmar" Text="Eliminar" 
                                OnClientClick="return confirm('¿Esta seguro de eliminar esta orden de servicio?')" 
                                onclick="BConfirmar_Click" /></td>
                        <td><asp:Button runat="server" ID="BCancelar" Text="Cancelar" 
                                onclick="BCancelar_Click" /></td>
                    </tr>
                </table>
            </asp:Panel>
        </td>
    </tr>
    <tr>
        <td colspan="3">
            <asp:Label runat="server" ID="LMensaje"></asp:Label>
        </td>
    </tr>
</table>
</asp:Content>

