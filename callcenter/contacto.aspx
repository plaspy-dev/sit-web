<%@ Page Title="Contacto usuarios" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="contacto.aspx.cs" Inherits="callcenter_contacto" %>
<%@ Register src="domicilio.ascx" tagname="domicilio" tagprefix="uc1" %>
<%@ Register src="pqr.ascx" tagname="pqr" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<link rel="Stylesheet" type="text/css" href="<%=SITVersion.JSPath("fullcalendar/fullcalendar.css")%>" />
<link rel="Stylesheet" type="text/css" href="<%=SITVersion.JSPath("fullcalendar/fullcalendar.print.css")%>" media="print" />
<script type="text/javascript" src="<%=SITVersion.JSPath("fullcalendar/fullcalendar.min.js")%>"></script>
<style type="text/css">
.grupos {
	color: #383888;
	font-weight: bold;
}
.repuesto tr:hover
{
    border: 1px solid #78AEE5; 
    background: #D1E2F2;
}
</style>
<script type="text/javascript">
    addFunctionToStart(function() {
        $("#<%= DEstado.ClientID %>").change(function() {
            try { ValidatorEnable($("#<%= RContactada.ClientID %>")[0], (parseInt($(this).val().split(";")[1]) & 64) == 64); } catch (e) { }
        }).change();
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
<ContentTemplate>
<table border="0">
  <tr>
    <td>
    <asp:Panel ID="Panel1" runat="server" DefaultButton="Buscar">
    <table width="100%" border="0">
      <tr>
        <td align="right">ODS</td>
        <td align="left">
            <asp:TextBox ID="TODS" runat="server" AutoPostBack="true" OnTextChanged="Buscar_Click"></asp:TextBox>
            <asp:RequiredFieldValidator ValidationGroup="ods" ControlToValidate="TODS" ErrorMessage="Por favor ingrese una ods." ID="RequiredFieldValidator1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
            <asp:RangeValidator ID="RangeValidator1" Type="Integer" ControlToValidate="TODS" MinimumValue="0" MaximumValue="999999999" ErrorMessage="Por favor ingrese un número entero." Display="Dynamic" SetFocusOnError="true" runat="server" ValidationGroup="ods">*</asp:RangeValidator>
            <asp:Button ID="Buscar" runat="server" onclick="Buscar_Click" Text="Buscar" ValidationGroup="ods" />
          </td>
      </tr>
    </table>
    </asp:Panel>
    </td>
  </tr>
  <tr>
    <td>
        <asp:Panel ID="Panel2" runat="server">
        <asp:Panel runat="server" ID="PAlerta" CssClass="ui-widget" Visible="false">
            <asp:Panel CssClass="ui-state-error ui-corner-all" runat="server" ID="PAlertaInside" style="padding: 0px 0.7em; margin-top: 20px;">
                <p><span class="ui-icon ui-icon-info" style="margin-right: 0.3em; float: left;"></span>
                    <asp:Label runat="server" ID="LAlerta"></asp:Label></p>
            </asp:Panel>
        </asp:Panel>
        <br />
        <table cellspacing="0">
            <tr>
                <td colspan="4" align="right">
                    <asp:HyperLink runat="server" ID="HI" NavigateUrl="~/sit/ingreso.aspx" Target="_blank" Text="Ingreso"></asp:HyperLink>
                    <asp:HyperLink runat="server" ID="HR" NavigateUrl="~/sit/reparacion.aspx" Target="_blank" Text="Reparación"></asp:HyperLink>
                    <asp:HyperLink runat="server" ID="HE" NavigateUrl="~/sit/envio.aspx" Target="_blank" Text="Envío"></asp:HyperLink>
                </td>
            </tr>
            <tr>
                <td colspan="4" class="tdHeader" align="center"><div>Usuario</div></td>
            </tr>
            <tr class="altrow">
                <td class="tdl" width="1">Nombre</td>
                <td width="50%">
                    <asp:Label ID="LNombre" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td width="1" class="tdl">MIN</td>
                <td class="tdr" width="50%">
                    <asp:Label ID="LMIN" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="row">
                <td class="tdl">Dirección</td>
                <td>
                    <asp:Label ID="LDireccion" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">Teléfono</td>
                <td class="tdr">
                    <asp:Label ID="LTelefono" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="altrow">
                <td class="tdl">Ciudad</td>
                <td>
                    <asp:Label ID="LCiudad" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">Email</td>
                <td class="tdr">
                    <asp:Label ID="LEMail" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2" class="tdHeader" width="50%" align="center"><div>Ingreso</div></td>
                <td colspan="2" class="tdHeader" width="50%" align="center"><div>Teléfono</div></td>
            </tr>
            <tr class="row">
                <td class="tdl nowrap">Fecha de ingreso</td>
                <td>
                    <asp:Label ID="LIngreso" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">Marca</td>
                <td class="tdr">
                    <asp:Label ID="LMarca" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="altrow">
                <td class="tdl">CAC</td>
                <td>
                    <asp:Label ID="LCAC" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">Modelo</td>
                <td class="tdr">
                    <asp:Label ID="LModelo" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="row">
                <td class="tdl">CAC Actual</td>
                <td><asp:Label runat="server" ID="LCACActual" Font-Bold="true"></asp:Label></td>
                <td class="tdl">IMEI</td>
                <td class="tdr">
                    <asp:Label ID="LIMEI" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="altrow">
                <td nowrap="nowrap" class="tdl">Condición de ingreso</td>
                <td>
                    <asp:Label ID="LCondicionIngreso" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">Fecha de compra</td>
                <td class="tdr">
                    <asp:Label ID="LFCompra" runat="server" Text="" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="4" class="tdHeader" align="center"><div>Reparación</div></td>
            </tr>
            <tr class="row">
                <td class="tdl nowrap">Falla usuario</td>
                <td class="tdr" colspan="3">
                    <asp:Label ID="LFallas" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="altrow">
                <td class="tdl">Comentarios adicionales</td>
                <td class="tdr" colspan="3">
                    <asp:Label ID="LComentariosUsuario" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="row">
                <td class="tdl">Diagnostico técnico</td>
                <td class="tdr" colspan="3"><b>
                    <asp:Literal ID="LSintomas" runat="server"></asp:Literal>
                    </b></td>
            </tr>
            <tr class="altrow">
                <td class="tdl" nowrap="nowrap">Descripción de la reparación</td>
                <td class="tdr" colspan="3"><b>
                    <asp:Literal ID="LReparacion" runat="server"></asp:Literal>
                    </b></td>
            </tr>
            <tr class="row">
                <td class="tdl">Repuestos</td>
                <td colspan="3" class="tdr">
                    <asp:Repeater ID="RRepuestos" runat="server">
                        <HeaderTemplate><table class="repuesto" width="100%" cellpadding=0 cellspacing=0></HeaderTemplate>
                        <ItemTemplate>
                            <tr class="a">
                                <td nowrap="nowrap"><%# Eval("Nombre") %></td>
                                <td width="1" align="right" nowrap="nowrap"><%# Eval("Precio", "{0:C0}") %></td>
                            </tr>
                        </ItemTemplate>
                        <AlternatingItemTemplate>
                            <tr class="c">
                                <td nowrap="nowrap"><%# Eval("Nombre") %></td>
                                <td width="1" align="right" nowrap="nowrap"><%# Eval("Precio", "{0:C0}") %></td>
                            </tr>
                        </AlternatingItemTemplate>
                        <FooterTemplate></table></FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr class="altrow">
                <td class="tdl">Observaciones</td>
                <td class="tdr" colspan="3"><b>
                    <asp:Literal ID="LObservacionesReparacion" runat="server"></asp:Literal>
                    </b></td>
            </tr>
            <tr class="row">
                <td class="tdl">Estado final</td>
                <td><b>
                    <asp:Literal ID="LEstadoFinal" runat="server"></asp:Literal>
                    </b></td>
                <td>Valor reparación</td>
                <td class="tdr" align="right"><asp:Label runat="server" id="LTotal" Font-Bold="true"></asp:Label></td>
            </tr>
            <tr class="altrow">
                <td class="tdl tdb">Nuevo Modelo</td>
                <td class="tdb">
                    <asp:Label ID="LNModelo" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdb">Nuevo IMEI</td>
                <td class="tdr tdb">
                    <asp:Label ID="LNIMEI" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="4" class="tdHeader"><div>Seguimiento teléfonico</div></td>
            </tr>
            <tr>
                <td colspan="4" class="tdr tdl">
                    <asp:GridView ID="GSeguimiento" runat="server" AutoGenerateColumns="False" 
                        DataSourceID="SSeguimiento" EmptyDataText="No se encontró seguimiento" 
                        Width="100%" DataKeyNames="id,respuestaId" 
                        onselectedindexchanged="GSeguimiento_SelectedIndexChanged" >
                        <RowStyle CssClass="GridRow"></RowStyle>
                        <FooterStyle CssClass="GridFooter"></FooterStyle>
                        <PagerStyle CssClass="GridPager"></PagerStyle>
                        <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                        <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                        <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                        <Columns>
		                    <asp:CommandField ButtonType="Image" ShowSelectButton="True" SelectImageUrl="~/img/edit.gif" />
                            <asp:CommandField ButtonType="Image" DeleteImageUrl="~/img/eliminar.gif" ShowDeleteButton="True" />
                            <asp:BoundField HeaderText="Fecha" DataField="fecha" ItemStyle-Wrap="false" />
                            <asp:BoundField HeaderText="Persona contactada" DataField="contactado" ItemStyle-Wrap="false" />
                            <asp:BoundField HeaderText="Respuesta" DataField="respuesta" ItemStyle-Wrap="false" />
                            <asp:BoundField HeaderText="Observaciones" DataField="observaciones" ItemStyle-Width="100%" />
                            <asp:BoundField HeaderText="Usuario" DataField="nombre" ItemStyle-Wrap="false" />
                        </Columns>
                    </asp:GridView>
                        <asp:SqlDataSource ID="SSeguimiento" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                            DeleteCommand="UPDATE seguimiento_telefonico SET ultimo=NULL WHERE ods=@ods AND id!=@id ORDER BY id DESC LIMIT 1; DELETE FROM seguimiento_telefonico WHERE id=@id;"
                            SelectCommand="SELECT seguimiento_telefonico.id,seguimiento_telefonico.fecha
                                ,usuarios.nombre,seguimiento_telefonico.contactado,seguimiento_telefonico.observaciones
                                ,respuesta.nombre AS respuesta
                                ,respuesta.id AS respuestaId
                                FROM seguimiento_telefonico
                                LEFT JOIN usuarios ON (usuarios.id=seguimiento_telefonico.contactadopor)
                                LEFT JOIN shared AS respuesta ON (respuesta.id=seguimiento_telefonico.estado)
                                WHERE seguimiento_telefonico.ods=@ods
                                ORDER BY seguimiento_telefonico.fecha DESC" 
                        ondeleting="SSeguimiento_Deleting">
                              <SelectParameters>
                                <asp:Parameter Name="ods" DefaultValue="0" />
                              </SelectParameters>
                              <DeleteParameters>
                                <asp:Parameter Name="ods" DefaultValue="0" />
                              </DeleteParameters>
                        </asp:SqlDataSource>
                </td>
            </tr>
            <tr>
                <td class="tdl">Resultado<asp:RequiredFieldValidator ControlToValidate="DEstado" ErrorMessage="Por favor seleccione un estado." ID="RequiredFieldValidator4" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                <td>
                   <asp:DropDownList ID="DEstado" runat="server" DataSourceID="SEstado"
                        DataTextField="nombre" DataValueField="id">
                        <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SEstado" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        SelectCommand="(SELECT '' AS id,'(Ninguno)' AS nombre) UNION (SELECT CAST(CONCAT(id,';',parametro1) AS CHAR) AS id, nombre FROM shared WHERE nReservado=10001 AND szReservado IS NULL 
                                        AND (extra IS NULL OR extra=@estado) 
                                        AND (@domicilio=1 OR (parametro1&128)!=128)
                                        AND (@requiere_status=0 OR (parametro1&256)=256)
                                        ) ORDER BY nombre">
                                        <SelectParameters>
                                            <asp:Parameter Name="estado" DefaultValue="0" />
                                            <asp:Parameter Name="domicilio" DefaultValue="0" />
                                            <asp:Parameter Name="requiere_status" DefaultValue="0" />
                                        </SelectParameters>
                    </asp:SqlDataSource>
                </td>
                <td class="nowrap">Persona contactada<asp:RequiredFieldValidator ControlToValidate="TContactada" ErrorMessage="Por favor ingrese una persona contactada." ID="RContactada" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                <td class="tdr"><asp:TextBox CssClass="mayus" runat="server" ID="TContactada"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="tdl">Observaciones</td>
                <td  colspan="3" class="tdr"><asp:TextBox CssClass="mayus" runat="server" ID="TObservaciones" Width="99%"></asp:TextBox></td>
            </tr>
            <tr>
                <td colspan="4" class="tdl tdr">
                    <asp:ValidationSummary runat="server" />
                </td>
            </tr>
            <tr>
                <td class="tdl tdb"></td>
                <td class="tdb"></td>
                <td class="tdr tdb" colspan="2" align="right">
                    <asp:Button runat="server" ID="BVer" Visible="false" Text="Ver" OnClick="BAgregar_Click" />
                    <asp:Button runat="server" ID="BAgregar" Text="Agregar" onclick="BAgregar_Click" />
                    <asp:Button runat="server" ID="BCancelar" Text="Cancelar" CausesValidation="false" onclick="BCancelar_Click" />
                </td>
            </tr>
        </table>
        <uc1:domicilio ID="UCDomicilio" runat="server" />
        <uc1:pqr ID="UCPQR" runat="server" />
</asp:Panel>
      </td>
  </tr>
  <tr>
    <td align="center">
    	<asp:Label ID="LMensaje" runat="server" ForeColor="Red"></asp:Label>
    </td>
  </tr>
</table>
</ContentTemplate>
</asp:UpdatePanel>
</asp:Content>

