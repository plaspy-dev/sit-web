<%@ Page Title="Resultado WebService" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="resultado.aspx.cs" Inherits="webservices_resultado" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .wbreak {
            width: 600px;
            word-wrap: break-word;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <table style="border-collapse: collapse;" border="1">
        <tr>
            <td style="width: 1px">ODS</td>
            <td style="width: 1px"><asp:Label Font-Bold="true" runat="server" ID="LODS"></asp:Label></td>
            <td style="width: 1px">Creación</td>
            <td style="width: 1px"><asp:Label Font-Bold="true" runat="server" ID="LCreacion"></asp:Label></td>
        </tr>
        <tr>
            <td>Transmisión</td>
            <td class="nowrap"><asp:Label Font-Bold="true" runat="server" ID="LTransmision"></asp:Label></td>
            <td>Recepción</td>
            <td class="nowrap"><asp:Label Font-Bold="true" runat="server" ID="LRecepcion"></asp:Label></td>
        </tr>
        <tr>
            <td>Intentos</td>
            <td><asp:Label Font-Bold="true" runat="server" ID="LIntentos"></asp:Label></td>
            <td>Próximo intento</td>
            <td><asp:Label Font-Bold="true" runat="server" ID="LProximo"></asp:Label></td>
        </tr>
        <tr>
            <td>Tipo</td>
            <td><asp:Label Font-Bold="true" runat="server" ID="LTipo"></asp:Label></td>
            <td class="nowrap">Resultado Numerico</td>
            <td><asp:Label Font-Bold="true" runat="server" ID="LResultadoN"></asp:Label></td>
        </tr>
        <tr>
            <td>Solicitud</td>
            <td colspan="3"><div class="wbreak"><asp:Label Font-Bold="true" runat="server" ID="LContenido"></asp:Label></div></td>
        </tr>
        <tr>
            <td>Respuesta</td>
            <td colspan="3"><div class="wbreak"><asp:Label Font-Bold="true" runat="server" ID="LResultado"></asp:Label> <asp:HyperLink runat="server" ID="HVer" Target="_blank" Text="Ver" Visible="false"></asp:HyperLink></div></td>
        </tr>
        <tr>
            <td>Error</td>
            <td colspan="3"><div class="wbreak"><asp:Label Font-Bold="true" runat="server" ID="LError"></asp:Label></div></td>
        </tr>
        <asp:PlaceHolder runat="server" ID="PReenviar" Visible="false">
        <tr>
            <td colspan="4" class="r">
                <asp:Label runat="server" ID="LMessage" ForeColor="Red" CssClass="pull-left"></asp:Label>
                <asp:CheckBox runat="server" ID="CBorrar" Text="Borrar contenido" />
                <asp:Button runat="server" ID="BReenviar" Text="Reenviar" OnClick="BReenviar_Click" />
            </td>
        </tr>
        </asp:PlaceHolder>
    </table>
    <asp:PlaceHolder runat="server" ID="PMotorolaUpdate" Visible="false">
        <script type="text/javascript">
            $(function () {
                $("#<%= BReintentar.ClientID %>").click(function () {
                    $('<form>', {
                        "html": $("#<%= RepairData.ClientID %>").attr("name", "RepairData")[0].outerHTML,
                        "method": "post",
                        "target": "_blank",
                        "action": "<%= SDG.EBUS.Motorola.MotorolaUtil.MotorolaRepairURL %>"
                    }).appendTo(document.body).submit();
                    return false;
                });
            });
        </script>
        <asp:HiddenField runat="server" ID="RepairData" />
        <br />
        <asp:Button runat="server" ID="BReintentar" Text="Reintentar" />
    </asp:PlaceHolder>
</asp:Content>

