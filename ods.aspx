<%@ Page Title="Consulta por ODS" Language="C#" MasterPageFile="~/ingreso.master" AutoEventWireup="true" CodeFile="ods.aspx.cs" Inherits="ods" %>    
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<style type="text/css">
<!--
.grupos {
	color: #383888;
	font-weight: bold;
}
.arriba,.a {
	background-color: #EDF7FE;
	color: #333333;
	vertical-align: top;
}
.centro,.c {
	color: #284775;
	background-color: White;
	vertical-align: top;
}
-->
</style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table border="0">
  <tr>
    <td>
    <asp:Panel ID="Panel1" runat="server" DefaultButton="Buscar">
    <table width="100%" border="0">
      <tr>
        <td align="right">ODS</td>
        <td align="left">
            <asp:TextBox ID="TODS" runat="server"></asp:TextBox>
            <asp:Button ID="Buscar" runat="server" onclick="Buscar_Click" Text="Buscar" />
          </td>
      </tr>
    </table>
    </asp:Panel>
    </td>
  </tr>
  <tr>
    <td>
        <asp:Panel ID="Panel2" runat="server">
        <br />
        <table cellspacing="0">
            <tr>
                <td colspan="4" class="ui-widget-header" align="center"><asp:Label runat="server" ID="LODS"></asp:Label></td>
            </tr>
            <tr class="a">
                <td>Estado</td>
                <td>
                    <asp:Label ID="LEstado" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td>Fecha reparación</td>
                <td>
                    <asp:Label ID="LReparacion" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="c">
                <td>Fecha revisión</td>
                <td>
                    <asp:Label ID="LRevision" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td>Fecha de entrega</td>
                <td>
                    <asp:Label ID="LEntrega" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2" class="ui-widget-header" width="50%" align="center">Ingreso</td>
                <td colspan="2" class="ui-widget-header" width="50%" align="center">Teléfono</td>
            </tr>
            <tr class="a">
                <td nowrap=nowrap>Fecha de ingreso</td>
                <td>
                    <asp:Label ID="LIngreso" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td>Marca</td>
                <td>
                    <asp:Label ID="LMarca" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="c">
                <td>CAC</td>
                <td>
                    <asp:Label ID="LCAC" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td>Modelo</td>
                <td>
                    <asp:Label ID="LModelo" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="a">
                <td>Ciudad</td>
                <td>
                    <asp:Label ID="LCiudad" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td>IMEI</td>
                <td>
                    <asp:Label ID="LIMEI" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="c">
                <td nowrap="nowrap">Condición de ingreso</td>
                <td>
                    <asp:Label ID="LCondicionIngreso" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td>Fecha de compra</td>
                <td>
                    <asp:Label ID="LFCompra" runat="server" Text="" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2" class="ui-widget-header" align="center">Usuario</td>
                <td colspan="2" class="ui-widget-header" align="center">Reparación</td>
            </tr>
            <tr class="a">
                <td>Nombre</td>
                <td>
                    <asp:Label ID="LNombre" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td nowrap=nowrap>Falla usuario</td>
                <td>
                    <asp:Label ID="LFallas" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="c">
                <td>Dirección</td>
                <td>
                    <asp:Label ID="LDireccion" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td>Diagnostico técnico</td>
                <td><b>
                    <asp:Literal ID="LSintomas" runat="server"></asp:Literal>
                    </b></td>
            </tr>
            <tr class="a">
                <td>MIN</td>
                <td>
                    <asp:Label ID="LMIN" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td>Estado final</td>
                <td><b>
                    <asp:Literal ID="LEstadoFinal" runat="server"></asp:Literal>
                    </b></td>
            </tr>
            <tr class="c">
                <td>Teléfono</td>
                <td>
                    <asp:Label ID="LTelefono" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td>Nuevo IMEI</td>
                <td>
                    <asp:Label ID="LNIMEI" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="a">
                <td>EMail</td>
                <td>
                    <asp:Label ID="LEMail" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td>Nuevo Modelo</td>
                <td>
                    <asp:Label ID="LNModelo" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <asp:Panel ID="PEnvio" runat="server">
            <tr>
                <td colspan="2" class="ui-widget-header" align="center">Envío</td>
                <td colspan="2" class="ui-widget-header" align="center">Retorno</td>
            </tr>
            <tr class="a">
                <td>Fecha de envío</td>
                <td>
                    <asp:Label ID="LEnvio" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td nowrap=nowrap>Fecha de devolución</td>
                <td>
                    <asp:Label ID="LDevolucion" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="c">
                <td nowrap=nowrap>Fecha de llegada</td>
                <td>
                    <asp:Label ID="LLlegada" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td>Fecha de regreso</td>
                <td>
                    <asp:Label ID="LRecepcion" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="a">
                <td>Guía envío</td>
                <td>
                    <asp:Label ID="LGuiaE" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td>Guía devolución</td>
                <td>
                    <asp:Label ID="LGuiaD" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="c">
                <td>Destino</td>
                <td>
                    <asp:Label ID="LDestino" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td>Retorno</td>
                <td>
                    <asp:Label ID="LRetorno" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            </asp:Panel>
        </table>
</asp:Panel>
      </td>
  </tr>
  <tr>
    <td align="center">
    	<asp:Label ID="LMensaje" runat="server" ForeColor="Red"></asp:Label>
    </td>
  </tr>
</table>
</asp:Content>

