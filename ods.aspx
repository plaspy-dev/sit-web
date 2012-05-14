<%@ Page Title="Consulta por ODS" Language="C#" MasterPageFile="~/ingreso.master" AutoEventWireup="true" CodeFile="ods.aspx.cs" Inherits="ods" %>    
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<style type="text/css">
<!--
.grupos {
	color: #383888;
	font-weight: bold;
}
.arriba {
	background-color: #F7F6F3;
}
.centro {
	color: #284775;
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
        <fieldset>
            <legend class="grupos"><asp:Label ID="LODS" runat="server" Font-Bold="True"></asp:Label></legend>
        <table width="100%" border="0">
  <tr>
    <td>
           	<fieldset>
           	  <legend class="grupos">Ingreso</legend>
                <table border="1">
                <tr class="arriba">
                  <td width="150"> Fecha de ingreso</td>
                  <td width="300"><asp:Label ID="LIngreso" runat="server" Font-Bold="True"></asp:Label></td>
                </tr>
                <tr class="centro">
                  <td width="150"> CAC</td>
                  <td width="300"><asp:Label ID="LCAC" runat="server" Font-Bold="True"></asp:Label></td>
                </tr>
                <tr class="arriba">
                  <td width="150"> Ciudad</td>
                  <td width="300"><asp:Label ID="LCiudad" runat="server" Font-Bold="True"></asp:Label></td>
                </tr>
                </table>
            </fieldset></td>
    <td><fieldset>
            	<legend class="grupos">Teléfono</legend>
          <table border="1">
            <tr class="arriba">
              <td width="150"> Marca</td>
              <td width="300"><asp:Label ID="LMarca" runat="server" Font-Bold="True"></asp:Label></td>
            </tr>
            <tr class="centro">
              <td width="150"> Modelo</td>
              <td><asp:Label ID="LModelo" runat="server" Font-Bold="True"></asp:Label></td>
            </tr>
            <tr class="arriba">
              <td width="150"> IMEI</td>
              <td><asp:Label ID="LIMEI" runat="server" Font-Bold="True"></asp:Label></td>
            </tr>
            </table>
             </fieldset></td>
  </tr>
  <tr>
    <td><fieldset>
            	<legend class="grupos">Reparación</legend>
                <table border="1">
                <tr class="arriba">
                  <td width="150"> Fallas presentadas</td>
                  <td width="300"><asp:Label ID="LFallas" runat="server" Font-Bold="True"></asp:Label></td>
                </tr>
                <tr class="centro">
                  <td width="150"> Sintomas</td>
                  <td><b>
                      <asp:Literal ID="LSintomas" runat="server"></asp:Literal></b></td>
                </tr>
                <tr class="arriba">
                  <td width="150">
                      Estado final</td>
                  <td>
                      <b><asp:Literal ID="LEstadoFinal" runat="server"></asp:Literal></b>
                  </td>
              </tr>
                </table>
             </fieldset></td>
    <td valign="top">
	    <fieldset>
            	<legend class="grupos">Estado</legend>
                <table border="1">
                	<tr class="arriba">
                  <td width="150"> Estado</td>
                  <td width="300"><asp:Label ID="LEstado" runat="server" Font-Bold="True"></asp:Label></td>
                </tr>
                <tr class="centro">
              		<td width="150"> Fecha reparación</td>
              		<td><asp:Label ID="LReparacion" runat="server" Font-Bold="True"></asp:Label></td>
            	</tr>
                <tr class="arriba">
                  <td width="150"> Fecha de entrega</td>
                  <td><asp:Label ID="LEntrega" runat="server" Font-Bold="True"></asp:Label></td>
                </tr>
        		</table>
        </fieldset>
    </td>
  </tr>
  <tr>
  	<td>
	    <fieldset>
            	<legend class="grupos">Envío</legend>
                <table border="1">
                	<tr class="arriba">
                      <td width="150"> Fecha de envio</td>
                      <td width="300"><asp:Label ID="LEnvio" runat="server" Font-Bold="True"></asp:Label></td>
                    </tr>
                    <tr class="centro">
                      <td width="150"> Fecha de llegada</td>
                      <td><asp:Label ID="LLlegada" runat="server" Font-Bold="True"></asp:Label></td>
                    </tr>
                    <tr class="arriba">
                      <td width="150"> Guía envio</td>
                      <td><asp:Label ID="LGuiaE" runat="server" Font-Bold="True"></asp:Label></td>
                    </tr>
        		</table>
        </fieldset>
    </td>
    <td>
    	<fieldset>
            	<legend class="grupos">Retorno</legend>
                <table border="1">
                <tr class="arriba">
              <td width="150"> Fecha de devolución</td>
              <td width="300"><asp:Label ID="LDevolucion" runat="server" Font-Bold="True"></asp:Label></td>
            </tr>
            <tr class="centro">
              <td width="150"> Fecha de regreso</td>
              <td><asp:Label ID="LRecepcion" runat="server" Font-Bold="True"></asp:Label></td>
            </tr>
            <tr class="arriba">
              <td width="150"> Guía devolución</td>
              <td><asp:Label ID="LGuiaD" runat="server" Font-Bold="True"></asp:Label></td>
            </tr>
        		</table>
        </fieldset>
    </td>
  </tr>
</table>
          </fieldset>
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

