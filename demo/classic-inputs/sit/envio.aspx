<%@ Page Title="Envío" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="envio.aspx.cs" Inherits="sit_envio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script type="text/javascript" src="<%= ResolveUrl("~/js/jquery.autogrowtextarea.min.js") %>"></script>
<script type="text/javascript" src="<%= ResolveUrl("~/js/jquery.inputmask.bundle.min.js") %>"></script>
<style type="text/css">
.tabla 
{
    border-collapse: collapse;
}
.tabla td 
{
    padding: 1px;
}
</style>
<script type="text/javascript">
    function getMaximunDateTime() {
        var maximo = getDateTime(arguments[0]);
        var index = 0;
        for (var i = 0; i < arguments.length; i++) {
            try {
                var temp = getDateTime(arguments[i]);
                if (maximo < temp) {
                    index = i;
                    maximo = temp;
                }
            } catch (e) { }
        }
        return arguments[index];
    }
    function updateDateTimeValidators() {

        $("#<%= DTVEnvio.ClientID %>")[0].minimunValue = getMaximunDateTime(ingreso, reparacion);
        $("#<%= DTVLlegada.ClientID %>")[0].minimunValue = getMaximunDateTime(ingreso, reparacion, $("#<%= TEnvio.ClientID %>").val());
        $("#<%= DTVDevolucion.ClientID %>")[0].minimunValue = getMaximunDateTime(ingreso, reparacion, $("#<%= TEnvio.ClientID %>").val(), $("#<%= TLlegada.ClientID %>").val());
        $("#<%= DTVRegreso.ClientID %>")[0].minimunValue = getMaximunDateTime(ingreso, reparacion, $("#<%= TEnvio.ClientID %>").val(), $("#<%= TLlegada.ClientID %>").val(), $("#<%= TDevolucion.ClientID %>").val());
        $("#<%= DTVEntrega.ClientID %>")[0].minimunValue = getMaximunDateTime(ingreso, reparacion, $("#<%= TEnvio.ClientID %>").val(), $("#<%= TLlegada.ClientID %>").val(), $("#<%= TDevolucion.ClientID %>").val(), $("#<%= TRegreso.ClientID %>").val());
    }
    $(function() {
        $(".autogrow")
            .autoGrow();
        $("#<%= TEntrega.ClientID %>,#<%= TEnvio.ClientID %>,#<%= TRegreso.ClientID %>,#<%= TLlegada.ClientID %>,#<%= TDevolucion.ClientID %>").change(updateDateTimeValidators).datepicker({ onSelect: updateDateTimeValidators });
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<table class="tabla">
    <tr>
        <td>ODS</td>
        <td>
            <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:TextBox runat="server" ID="TODS" CssClass="entero" AutoPostBack="true" ontextchanged="TODS_TextChanged"></asp:TextBox>
                </ContentTemplate>
            </asp:UpdatePanel>
        </td>
        <td colspan="3"><asp:Label runat="server" ID="LDisponible"></asp:Label></td>
        <td><asp:Label runat="server" ID="LModelo"></asp:Label></td>
    </tr>
    <asp:PlaceHolder runat="server" ID="PDatos" Visible="false">
    <tr>
        <td colspan="6">&nbsp;</td>
    </tr>
    <tr>
        <td colspan="6" class="GridHeader">Entrega al usuario</td>
    </tr>
    <tr>
        <td class="tdl" width=1>Entrega</td>
        <td width=1><asp:DropDownList ID="DEntregadoPor" runat="server" DataSourceID="SEntrega" CssClass="anchomaxcombo"
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SEntrega" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT nombre,id FROM usuarios WHERE grupo=2 AND estado IS NULL ORDER BY nombre;">
                </asp:SqlDataSource></td>
        <td width=1>Fecha<sdg:DateTimeValidator runat="server" ID="DTVEntrega" ControlToValidate="TEntrega" ErrorMessage="Por favor ingrese una fecha valida." 
                    Display="Dynamic" SetFocusOnError="true">*</sdg:DateTimeValidator></td>
        <td width=1><asp:TextBox runat="server" ID="TEntrega" CssClass="fechahora"></asp:TextBox></td>
        <td width=1></td>
        <td class="tdr"></td>
    </tr>
    <asp:PlaceHolder runat="server" ID="PDomicilio" Visible="false">
    <tr>
        <td colspan="6" class="GridHeader">Seguimiento telefónico</td>
    </tr>
    <asp:PlaceHolder runat="server" ID="PStatus" Visible="false">
    <tr>
        <td class="tdl">Status</td>
        <td><asp:DropDownList ID="DStatus" runat="server" DataSourceID="SStatus" CssClass="anchomaxcombo" 
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SStatus" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=37 AND szReservado IS NULL ORDER BY nombre">
                </asp:SqlDataSource></td>
        <td>Observaciones</td>
        <td><asp:DropDownList ID="DObservaciones" runat="server" DataSourceID="SObservaciones" CssClass="anchomaxcombo" 
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SObservaciones" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=36 AND szReservado IS NULL ORDER BY nombre">
                </asp:SqlDataSource></td>
        <td></td>
        <td class="tdr"></td>
    </tr>
    </asp:PlaceHolder>
    <tr>
        <td colspan="6" class="tdl tdr">
            <asp:GridView ID="GDomicilio" runat="server" AutoGenerateColumns="False" DataSourceID="SDomicilio" EmptyDataText="No se encontraron domicilios" DataKeyNames="id" Width="100%">
                <RowStyle CssClass="GridRow"></RowStyle>
                <FooterStyle CssClass="GridFooter"></FooterStyle>
                <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                <Columns>
                    <asp:BoundField DataField="fecha" HeaderText="Fecha" DataFormatString="{0:d} {0:hh:mm}" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="resultado" HeaderText="Resultado" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="agendamiento" HeaderText="Agendamiento" DataFormatString="{0:d} {0:hh:mm}" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="mensajero" HeaderText="Mensajero" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="status" HeaderText="Status" />
                    <asp:BoundField DataField="obs" HeaderText="Observaciones" />
                </Columns>
            </asp:GridView>
            <asp:SqlDataSource ID="SDomicilio" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT 
                            seguimiento_telefonico.id
                            ,seguimiento_telefonico.fecha
                            ,resultado.nombre AS resultado
                            ,seguimiento_domicilio.fecha AS agendamiento
                            ,mensajero.nombre AS mensajero
                            ,status.nombre AS status
                            ,statusobs.nombre AS obs
                            FROM seguimiento_telefonico 
                            LEFT JOIN shared AS resultado ON (resultado.id=seguimiento_telefonico.estado)
							LEFT JOIN seguimiento_domicilio ON (seguimiento_domicilio.seguimiento=seguimiento_telefonico.id)
							LEFT JOIN shared AS mensajero ON (mensajero.id=seguimiento_domicilio.mensajero)
							LEFT JOIN shared AS status ON (status.id=seguimiento_domicilio.status)
							LEFT JOIN shared AS statusobs ON (statusobs.id=seguimiento_domicilio.status_obs)
                            WHERE seguimiento_telefonico.ods=@ods ORDER BY seguimiento_telefonico.fecha DESC">
                            <SelectParameters>
                                <asp:Parameter Name="ods" />
                            </SelectParameters>
            </asp:SqlDataSource>
        </td>
    </tr>
    </asp:PlaceHolder>
    <tr>
        <td colspan="6" class="GridHeader">Factura</td>
    </tr>
    <tr>
        <td class="tdl">Número<asp:RegularExpressionValidator ID="RFactura" ControlToValidate="TFactura" ErrorMessage="Por favor ingrese una factura valida." Display="Dynamic" SetFocusOnError="true" ValidationExpression="^$" runat="server" >*</asp:RegularExpressionValidator></td>
        <td>Valor</td>
        <td>Numero 2<asp:RegularExpressionValidator ID="RFactura2" ControlToValidate="TFactura2" ErrorMessage="Por favor ingrese una factura valida." Display="Dynamic" SetFocusOnError="true" ValidationExpression="^$" runat="server" >*</asp:RegularExpressionValidator></td>
        <td>Valor 2</td>
        <td></td>
        <td class="tdr"></td>
    </tr>
    <tr>
        <td class="tdl"><asp:TextBox runat="server" ID="TFactura" CssClass="likenumero factura"></asp:TextBox></td>
        <td><asp:TextBox runat="server" ID="TValor" CssClass="dinero"></asp:TextBox></td>
        <td><asp:TextBox runat="server" ID="TFactura2" CssClass="likenumero factura"></asp:TextBox></td>
        <td><asp:TextBox runat="server" ID="TValor2" CssClass="dinero"></asp:TextBox></td>
        <td></td>
        <td class="tdr"></td>
    </tr>
    <tr>
        <td colspan="6" class="tdl tdr">Gridview envios</td>
    </tr>
    <tr>
        <td colspan="6" class="GridHeader">Envío</td>
    </tr>
    <tr>
        <td class="tdl">Destino</td>
        <td>Enviado por</td>
        <td>No. Guía<asp:RegularExpressionValidator ID="RGuiaEnvio" ControlToValidate="TGuiaEnvio" ErrorMessage="Por favor ingrese un guía valida." 
		    Display="Dynamic" SetFocusOnError="true" ValidationExpression="^$" runat="server" >*</asp:RegularExpressionValidator></td>
        <td>Fecha envío<sdg:DateTimeValidator runat="server" ID="DTVEnvio" ControlToValidate="TEnvio" ErrorMessage="Por favor ingrese una fecha valida." 
                    Display="Dynamic" SetFocusOnError="true">*</sdg:DateTimeValidator></td>
        <td>Fecha regreso<sdg:DateTimeValidator runat="server" ID="DTVRegreso" ControlToValidate="TRegreso" ErrorMessage="Por favor ingrese una fecha valida." 
                    Display="Dynamic" SetFocusOnError="true">*</sdg:DateTimeValidator></td>
        <td class="tdr"></td>
    </tr>
    <tr>
        <td class="tdl"><asp:DropDownList ID="DDestino" runat="server" DataSourceID="SCAC" CssClass="anchomaxcombo"
                DataTextField="nombre" DataValueField="id" AutoPostBack="True" AppendDataBoundItems="true">
                <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
            </asp:DropDownList>
            <asp:SqlDataSource ID="SCAC" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=5 AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre">
            </asp:SqlDataSource></td>
        <td><asp:DropDownList ID="DEnviadoPor" runat="server" DataSourceID="SEntrega" CssClass="anchomaxcombo"
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList></td>
        <td><asp:TextBox runat="server" ID="TGuiaEnvio" CssClass="likenumero"></asp:TextBox></td>
        <td><asp:TextBox runat="server" ID="TEnvio" CssClass="fecha"></asp:TextBox></td>
        <td><asp:TextBox runat="server" ID="TRegreso" CssClass="fechahora"></asp:TextBox></td>
        <td class="tdr"></td>
    </tr>
    <tr>
        <td colspan="6" class="GridHeader">Inconsistencias</td>
    </tr>
    <tr>
        <td class="tdb tdl" width=1>
            <asp:DropDownList ID="DIncosistencias" runat="server" DataSourceID="SIncosistencias" CssClass="anchomaxcombo" 
                DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                <asp:ListItem Text="(Ninguna)" Value=""></asp:ListItem>
            </asp:DropDownList>
            <asp:SqlDataSource ID="SIncosistencias" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=31 AND szReservado IS NULL ORDER BY nombre">
            </asp:SqlDataSource>
        </td>
        <td class="tdb" width=1>Observaciones</td>
        <td colspan="4" class="tdb"><asp:TextBox runat="server" ID="TInconsistencias" Width="99%"></asp:TextBox></td>
    </tr>
    <tr>
        <td colspan="6" class="GridHeader">Devolución</td>
    </tr>
    <tr>
        <td class="tdl">Fecha llegada<sdg:DateTimeValidator runat="server" ID="DTVLlegada" ControlToValidate="TLlegada" ErrorMessage="Por favor ingrese una fecha valida." 
                    Display="Dynamic" SetFocusOnError="true">*</sdg:DateTimeValidator></td>
        <td>Ciudad</td>
        <td>Devuelto por</td>
        <td>No. Guía<asp:RegularExpressionValidator ID="RGuiaDevol" ControlToValidate="TGuiaDevol" ErrorMessage="Por favor ingrese una guía valida." 
		    Display="Dynamic" SetFocusOnError="true" ValidationExpression="^$" runat="server" >*</asp:RegularExpressionValidator></td>
        <td>Fecha devolución<sdg:DateTimeValidator runat="server" ID="DTVDevolucion" ControlToValidate="TDevolucion" ErrorMessage="Por favor ingrese una fecha valida." 
                    Display="Dynamic" SetFocusOnError="true">*</sdg:DateTimeValidator></td>
        <td class="tdr"></td>
    </tr>
    <tr>
        <td class="tdl"><asp:TextBox runat="server" ID="TLlegada" CssClass="fecha"></asp:TextBox></td>
        <td><asp:DropDownList ID="DDevolucion" runat="server" DataSourceID="SCAC" CssClass="anchomaxcombo" AppendDataBoundItems="true"
                DataTextField="nombre" DataValueField="id" AutoPostBack="True">
                <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
            </asp:DropDownList></td>
        <td><asp:DropDownList ID="DDevueltoPor" runat="server" DataSourceID="SEntrega" CssClass="anchomaxcombo"
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList></td>
        <td><asp:TextBox runat="server" ID="TGuiaDevol" CssClass="likenumero"></asp:TextBox></td>
        <td><asp:TextBox runat="server" ID="TDevolucion" CssClass="fecha"></asp:TextBox></td>
        <td class="tdr"></td>
    </tr>
    <tr>
        <td colspan="6" class="GridHeader">Observaciones</td>
    </tr>
    <tr>
        <td colspan="6" class="tdl tdr"><asp:Label runat="server" ID="LObservaciones"></asp:Label></td>
    </tr>
    <tr>
        <td colspan="6" class="tdl tdr tdb"><asp:TextBox runat="server" ID="TObservaciones" TextMode="MultiLine" Rows="1" Width="98%" CssClass="autogrow"></asp:TextBox></td>
    </tr>
    <tr>
        <td colspan="6">
            <asp:Label runat="server" ID="LMensaje"></asp:Label>
            <asp:ValidationSummary runat="server" />
        </td>
    </tr>
    <tr>
        <td colspan="6" align="right">
            <asp:Button runat="server" ID="BAceptar" Text="Aceptar" onclick="BAceptar_Click" />&nbsp;<asp:Button runat="server" ID="BCancelar" Text="Cancelar" CausesValidation="false" onclick="BCancelar_Click" />
        </td>
    </tr>
    </asp:PlaceHolder>    
</table>
</asp:Content>

