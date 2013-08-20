<%@ Page Title="Contacto usuarios" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="contacto.aspx.cs" Inherits="callcenter_contacto" %>
<%@ Register src="domicilio.ascx" tagname="domicilio" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<link href='../js/fullcalendar/fullcalendar.css' rel='stylesheet' />
<link href='../js/fullcalendar/fullcalendar.print.css' rel='stylesheet' media='print' />
<script type="text/javascript" src='../js/fullcalendar/fullcalendar.min.js'></script>
<style type="text/css">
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
</style>
<script type="text/javascript">
    addFunctionToStart(function() {
        addDialog("#<%= PPQR.ClientID %>", "#dPQR");
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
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
            <asp:Button ID="Buscar" runat="server" onclick="Buscar_Click" Text="Buscar" CausesValidation="false" />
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
                <td colspan="4" class="ui-widget-header" align="center">Usuario</td>
            </tr>
            <tr class="a">
                <td class="tdl">Nombre</td>
                <td>
                    <asp:Label ID="LNombre" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td>MIN</td>
                <td class="tdr">
                    <asp:Label ID="LMIN" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="c">
                <td class="tdl">Dirección</td>
                <td>
                    <asp:Label ID="LDireccion" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td>Teléfono</td>
                <td class="tdr">
                    <asp:Label ID="LTelefono" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="a">
                <td class="tdl">Ciudad</td>
                <td>
                    <asp:Label ID="LCiudad" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td>EMail</td>
                <td class="tdr">
                    <asp:Label ID="LEMail" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2" class="ui-widget-header" width="50%" align="center">Ingreso</td>
                <td colspan="2" class="ui-widget-header" width="50%" align="center">Teléfono</td>
            </tr>
            <tr class="a">
                <td nowrap=nowrap class="tdl">Fecha de ingreso</td>
                <td>
                    <asp:Label ID="LIngreso" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td>Marca</td>
                <td class="tdr">
                    <asp:Label ID="LMarca" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="c">
                <td class="tdl">CAC</td>
                <td>
                    <asp:Label ID="LCAC" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td>Modelo</td>
                <td class="tdr">
                    <asp:Label ID="LModelo" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="a">
                <td nowrap="nowrap" class="tdl">Condición de ingreso</td>
                <td>
                    <asp:Label ID="LCondicionIngreso" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td>IMEI</td>
                <td class="tdr">
                    <asp:Label ID="LIMEI" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="c">
                <td class="tdl"></td>
                <td></td>
                <td>Fecha de compra</td>
                <td class="tdr">
                    <asp:Label ID="LFCompra" runat="server" Text="" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="4" class="ui-widget-header" align="center">Reparación</td>
            </tr>
            <tr class="a">
                <td nowrap=nowrap class="tdl">Falla usuario</td>
                <td class="tdr" colspan="3">
                    <asp:Label ID="LFallas" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="c">
                <td class="tdl">Comentarios adicionales</td>
                <td class="tdr" colspan="3">
                    <asp:Label ID="LComentariosUsuario" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr class="a">
                <td class="tdl">Diagnostico técnico</td>
                <td class="tdr" colspan="3"><b>
                    <asp:Literal ID="LSintomas" runat="server"></asp:Literal>
                    </b></td>
            </tr>
            <tr class="c">
                <td class="tdl">Descripción de la reparación</td>
                <td class="tdr" colspan="3"><b>
                    <asp:Literal ID="LReparacion" runat="server"></asp:Literal>
                    </b></td>
            </tr>
            <tr class="a">
                <td class="tdl">Observaciones</td>
                <td class="tdr" colspan="3"><b>
                    <asp:Literal ID="LObservacionesReparacion" runat="server"></asp:Literal>
                    </b></td>
            </tr>
            <tr class="c">
                <td class="tdl">Estado final</td>
                <td><b>
                    <asp:Literal ID="LEstadoFinal" runat="server"></asp:Literal>
                    </b></td>
                <td>Valor reparación</td>
                <td class="tdr"><asp:Label runat="server" id="LTotal" Font-Bold="true"></asp:Label></td>
            </tr>
            <tr class="a">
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
                <td colspan="4" class="ui-widget-header">Seguimiento teléfonico</td>
            </tr>
            <tr>
                <td colspan="4" class="tdr tdl">
                    <asp:GridView ID="GSeguimiento" runat="server" AutoGenerateColumns="False" 
                        DataSourceID="SSeguimiento" EmptyDataText="No se encontró seguimiento" 
                        Width="100%" DataKeyNames="id" 
                        onselectedindexchanged="GSeguimiento_SelectedIndexChanged" >
                        <RowStyle CssClass="GridRow"></RowStyle>
                        <FooterStyle CssClass="GridFooter"></FooterStyle>
                        <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
                        <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                        <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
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
                                ,usuariocc.nombre,seguimiento_telefonico.contactado,seguimiento_telefonico.observaciones
                                ,respuesta.nombre AS respuesta
                                FROM seguimiento_telefonico
                                LEFT JOIN usuariocc ON (usuariocc.id=seguimiento_telefonico.contactadopor)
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
                   <asp:DropDownList ID="DEstado" runat="server" DataSourceID="SEstado" AppendDataBoundItems="true"
                        DataTextField="nombre" DataValueField="id">
                        <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SEstado" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=10001 AND szReservado IS NULL ORDER BY nombre">
                    </asp:SqlDataSource>
                </td>
                <td nowrap=nowrap>Persona contactada</td>
                <td class="tdr"><asp:TextBox runat="server" ID="TContactada"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="tdl">Observaciones</td>
                <td  colspan="3" class="tdr"><asp:TextBox runat="server" ID="TObservaciones" Width="99%"></asp:TextBox></td>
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
        <asp:Panel runat="server" ID="PPQR" Visible="false">
            <div id="dPQR" class="hide" title="PQR">
                <table>
                    <tr>
                        <td>Nombre titular<asp:RequiredFieldValidator ControlToValidate="TTitular" ErrorMessage="Por favor ingrese un titular." ValidationGroup="pqr" ID="RequiredFieldValidator9" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                        <td colspan="3"><asp:TextBox runat="server" ID="TTitular" Width="100%"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Teléfono contacto<asp:RequiredFieldValidator ControlToValidate="TTelefonoPQR" ErrorMessage="Por favor ingrese un teléfono." ValidationGroup="pqr" ID="RequiredFieldValidator10" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                        <td><asp:TextBox runat="server" ID="TTelefonoPQR"></asp:TextBox></td>
                        <td>E-Mail<asp:RequiredFieldValidator ControlToValidate="TEmail" ErrorMessage="Por favor ingrese una dirección de correo." ValidationGroup="pqr" ID="RequiredFieldValidator11" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ValidationGroup="pqr" 
                                ID="RegularExpressionValidator2" ControlToValidate="TEmail" 
                                ErrorMessage="Por favor ingrese una direción de correo valida." 
                                Display="Dynamic" SetFocusOnError="true" runat="server" 
                                ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" >*</asp:RegularExpressionValidator></td>
                        <td><asp:TextBox runat="server" ID="TEmail"></asp:TextBox></td>                        
                    </tr>
                    <tr>
                        <td>Motivo<asp:RequiredFieldValidator ControlToValidate="TMotivo" ErrorMessage="Por favor ingrese un motivo." ValidationGroup="pqr" ID="RequiredFieldValidator12" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                        <td colspan="3"><asp:TextBox runat="server" ID="TMotivo" TextMode="MultiLine" Width="100%"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td colspan="4"><asp:ValidationSummary runat="server" ValidationGroup="pqr" /></td>
                    </tr>
                    <tr>
                        <td colspan="4" align="right"><asp:Button runat="server" ID="BAceptarPQR" Text="Aceptar" ValidationGroup="pqr" OnClick="BAceptarPQR_Click" />
                        <asp:Button runat="server" ID="BCancelarPQR" Text="Cancelar" CausesValidation="false" onclick="BCancelarPQR_Click" />
                        </td>
                    </tr>
                </table>
            </div>
        </asp:Panel>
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

