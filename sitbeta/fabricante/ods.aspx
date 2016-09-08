<%@ Page Title="Consulta ODS" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="ods.aspx.cs" Inherits="fabricante_ods" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<style type="text/css">
.grupos {
	color: #383888;
	font-weight: bold;
}
</style>
<script type="text/javascript">
    $(function () {
        $("#<%= TODS.ClientID %>").change(function () {
            $("#<%= Buscar.ClientID %>").click();
        });
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<table border="0">
  <tr>
    <td>
    <asp:Panel ID="P1" runat="server" DefaultButton="Buscar">
    <table width="100%" border="0">
      <tr>
        <td align="right"><asp:Label runat="server" ID="LO" style="padding: 8px 10px 1px; font-size: 14px;" Text="ODS" Font-Bold="true" AssociatedControlID="TODS"></asp:Label></td>
        <td align="left">
            <asp:TextBox ID="TODS" CssClass="entero form-control" runat="server"></asp:TextBox>
        </td>
        <td><asp:Button ID="Buscar" CssClass="btn btn-submit" runat="server" onclick="Buscar_Click" Text="Buscar" /></td>
        <td style="width: 100%">
            <asp:RequiredFieldValidator ID="R1" runat="server" 
                ErrorMessage="Por favor ingrese un número de ODS." ControlToValidate="TODS" 
                Display="Dynamic" SetFocusOnError="True"></asp:RequiredFieldValidator>
            <asp:RangeValidator ID="A1" runat="server" 
                ErrorMessage="Por favor ingrese un número entero." ControlToValidate="TODS" 
                Display="Dynamic" MaximumValue="120000000" MinimumValue="1" 
                SetFocusOnError="True" Type="Integer"></asp:RangeValidator>
          </td>
      </tr>
    </table>
    </asp:Panel>
    </td>
  </tr>
  <tr>
    <td>
        <asp:Panel ID="P2" runat="server">
        <br />
        <table cellspacing="0" class="tgrid">
            <tr>
                <td colspan="2" class="tdHeader" align="center"><div>Resumen</div></td>
                <td colspan="2" class="tdHeader" align="center"><div>Usuario</div></td>
            </tr>
            <tr>
                <td class="tdl" width="1">ODS</td>
                <td width="50%"><asp:Label runat="server" ID="LODS" Font-Bold="true"></asp:Label></td>
                <td class="tdl" width="1">Nombre</td>
                <td class="tdr" width="50%">
                    <asp:Label ID="LNombre" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl">Estado</td>
                <td nowrap="nowrap">
                    <asp:Label ID="LEstado" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">Dirección</td>
                <td class="tdr nowrap">
                    <asp:Label ID="LDireccion" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl">Fecha reparación</td>
                <td class="nowrap">
                    <asp:Label ID="LReparacion" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">MIN</td>
                <td class="tdr">
                    <asp:Label ID="LMIN" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl">Fecha revisión</td>
                <td>
                    <asp:Label ID="LRevision" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">Teléfono</td>
                <td class="tdr">
                    <asp:Label ID="LTelefono" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl" nowrap="nowrap">Fecha entrega</td>
                <td>
                    <asp:Label ID="LEntrega" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl" valign="top">Email</td>
                <td class="tdr" valign="top">
                    <asp:Label ID="LEMail" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2" class="tdHeader" width="50%" align="center"><div>Ingreso</div></td>
                <td colspan="2" class="tdHeader" width="50%" align="center"><div>Teléfono</div></td>
            </tr>
            <tr>
                <td class="tdl nowrap">Fecha ingreso</td>
                <td class="nowrap">
                    <asp:Label ID="LIngreso" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">Marca</td>
                <td class="tdr">
                    <asp:Label ID="LMarca" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl">CAC</td>
                <td>
                    <asp:Label ID="LCAC" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">Modelo</td>
                <td class="tdr">
                    <asp:Label ID="LModelo" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl">Ciudad</td>
                <td>
                    <asp:Label ID="LCiudad" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">IMEI</td>
                <td class="tdr">
                    <asp:Label ID="LIMEI" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl nowrap">Condición de ingreso</td>
                <td>
                    <asp:Label ID="LCondicionIngreso" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl nowrap">Fecha compra</td>
                <td class="tdr">
                    <asp:Label ID="LFCompra" runat="server" Text="" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <asp:PlaceHolder runat="server" ID="PDOA">
            <tr>
                <td class="nowrap tdl">Aplica DOA</td>
                <td><asp:Label runat="server" ID="LDOA" Font-Bold="true"></asp:Label></td>
                <td class="tdl"></td>
                <td class="tdr"></td>
            </tr>
            </asp:PlaceHolder>
            <tr>
                <td colspan="4" class="tdHeader" align="center"><div>Reparación</div></td>
            </tr>
            <tr>
                <td class="tdl nowrap">Falla usuario</td>
                <td class="tdr" colspan="3">
                    <asp:Label ID="LFallas" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl">Diagnostico técnico</td>
                <td class="tdr" colspan="3"><asp:Label ID="LSintomas" Font-Bold="true" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td class="tdl" nowrap="nowrap">Acción de reparación</td>
                <td class="tdr" colspan="3">
                    <asp:Label ID="LAccionReparacion" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <asp:PlaceHolder runat="server" ID="PFallaT">
            <tr>
                <td class="tdl nw">Falla técnica</td>
                <td class="tdr" colspan="3">
                    <asp:Label ID="LFallaT" runat="server" Font-Bold="true"></asp:Label>
                </td>
            </tr>
            </asp:PlaceHolder>
            <tr>
                <td class="tdl">Estado final</td>
                <td class="tdr" colspan="3"><asp:Label ID="LEstadoFinal" runat="server" Font-Bold="true"></asp:Label></td>
            </tr>
            <tr>
                <td class="tdl">Nuevo Modelo</td>
                <td>
                    <asp:Label ID="LNModelo" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td nowrap="nowrap">Nuevo IMEI</td>
                <td class="tdr">
                    <asp:Label ID="LNIMEI" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <asp:PlaceHolder runat="server" ID="PObservacionesUsuario">
            <tr>
                <td class="tdl">Observaciones</td>
                <td colspan="3" class="tdr"><asp:Label runat="server" ID="LObservacionesUsuario" Font-Bold="true"></asp:Label></td>
            </tr>
            <tr>
                <td class="tdl">Prestamo</td>
                <td><asp:Label runat="server" ID="LMotivoPrestamo" Font-Bold="true"></asp:Label>
                <asp:Label runat="server" ID="LModeloPretamo" Font-Bold="true"></asp:Label></td>
                <td colspan="2" class="tdr"><asp:Label runat="server" ID="LIMEIPrestamo" Font-Bold="true"></asp:Label></td>
            </tr>
            </asp:PlaceHolder>
            <asp:PlaceHolder ID="PEnvio" runat="server">
            <tr>
                <td colspan="2" class="tdHeader" align="center"><div>Envío</div></td>
                <td colspan="2" class="tdHeader" align="center"><div>Retorno</div></td>
            </tr>
            <tr>
                <td class="tdl">Fecha envío</td>
                <td>
                    <asp:Label ID="LEnvio" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl nowrap">Fecha devolución</td>
                <td class="tdr">
                    <asp:Label ID="LDevolucion" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl nowrap">Fecha llegada</td>
                <td>
                    <asp:Label ID="LLlegada" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">Fecha regreso</td>
                <td class="tdr">
                    <asp:Label ID="LRecepcion" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl">Guía envío</td>
                <td>
                    <asp:Label ID="LGuiaE" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">Guía devolución</td>
                <td class="tdr">
                    <asp:Label ID="LGuiaD" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl tdb">Destino</td>
                <td class="tdb">
                    <asp:Label ID="LDestino" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl tdb">Retorno</td>
                <td class="tdr tdb">
                    <asp:Label ID="LRetorno" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            </asp:PlaceHolder>
            <asp:PlaceHolder runat="server" ID="PD" Visible="false">
            <tr>
                <td colspan="4" class="tdHeader" align="center"><div>Digitalización</div></td>
            </tr>
            <tr>
                <td colspan="4" class="tda">
                    <asp:DataList runat="server" ID="DD" DataKeyField="Id" RepeatColumns="6" Width="100%">
                        <ItemTemplate>
                            <asp:HyperLink runat="server" ID="HF" Text='<%# Eval("Id") %>' NavigateUrl='<%# Eval("Nombre") %>'></asp:HyperLink>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:Label Visible='<%# DD.Items.Count==0 %>' runat="server" ID="L" Text="No se encontraron archivos"></asp:Label>
                        </FooterTemplate>
                    </asp:DataList>
                </td>
            </tr>
            </asp:PlaceHolder>
            <asp:PlaceHolder runat="server" ID="RF">
            <tr>
                <td colspan="4" class="tdHeader" align="center"><div>Registro Fotográfico (Ingreso)</div></td>
            </tr>
            <tr>
                <td colspan="4" class="tda">
                    <asp:DataList runat="server" ID="DFIngreso" DataKeyField="Id" RepeatColumns="6" Width="100%">
                        <ItemTemplate>
                            <asp:HyperLink runat="server" ID="HF" Text='<%# Eval("Id") %>' NavigateUrl='<%# Eval("Nombre") %>'></asp:HyperLink>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:Label Visible='<%# DFIngreso.Items.Count==0 %>' runat="server" ID="L" Text="No se encontraron archivos"></asp:Label>
                        </FooterTemplate>
                    </asp:DataList>
                </td>
            </tr>
            <tr>
                <td colspan="4" class="tdHeader" align="center"><div>Registro Fotográfico (Reparación)</div></td>
            </tr>
            <tr>
                <td colspan="4" class="tda">
                    <asp:DataList runat="server" ID="DFotos" DataKeyField="Id" RepeatColumns="6" Width="100%">
                        <ItemTemplate>
                            <asp:HyperLink runat="server" ID="HF" Text='<%# Eval("Id") %>' NavigateUrl='<%# Eval("Nombre") %>'></asp:HyperLink>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:Label Visible='<%# DFotos.Items.Count==0 %>' runat="server" ID="L" Text="No se encontraron archivos"></asp:Label>
                        </FooterTemplate>
                    </asp:DataList>
                </td>
            </tr>
            </asp:PlaceHolder>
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

