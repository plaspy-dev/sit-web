<%@ Page Title="Agenda" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="agenda.aspx.cs" Inherits="callcenter_agenda" %>
<%@ Register src="domicilio.ascx" tagname="domicilio" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<link rel="Stylesheet" type="text/css" href="<%=SITVersion.JSPath("fullcalendar/fullcalendar.css")%>" />
<link rel="Stylesheet" type="text/css" href="<%=SITVersion.JSPath("fullcalendar/fullcalendar.print.css")%>" media="print" />
<script type="text/javascript" src="<%=SITVersion.JSPath("fullcalendar/fullcalendar.min.js")%>"></script>
<script type="text/javascript" src="<%=SITVersion.JSPath("jquery.cookie.js")%>"></script>
<script type="text/javascript">

    $(function() {

        function updatePrint() {
            var view = $('#calendar').fullCalendar('getView');
            var parametros = "&s=" + view.start.getTime() / 1000
                        + "&e=" + view.end.getTime() / 1000
                        + "&v=" + view.name
                        + "&m=" + $("#<%= DMensajero.ClientID %>").val()
                        + "&c=" + $("#<%= DCiudad.ClientID %>").val();
            linkimprimir.attr("href",urlimprimir + parametros);
            linkguardar.attr("href", urlguardar + parametros);
        }

        var linkimprimir = $("#limprimir").find("a");
        var urlimprimir = linkimprimir.attr("href");

        var linkguardar = $("#lguardar").find("a");
        var urlguardar = linkguardar.attr("href");

        var viewcal = $.cookie("viewcal");
        if (viewcal == null)
            viewcal = "month";
        var date = new Date();
        var d = date.getDate();
        var m = date.getMonth();
        var y = date.getFullYear();

        $('#calendar').fullCalendar({
            theme: true,
            buttonText: {
                prev: '&lt;',
                next: '&gt;',
                today: 'Hoy',
                month: 'Mes',
                week: 'Semana',
                day: 'Día'
            },
            hiddenDays: [0],
            minTime: 8,
            maxTime: 18,
            defaultView: viewcal,
            allDaySlot: false,
            allDayText: 'Todo el día',
            firstHour: 8,
            axisFormat: 'hh:mm tt',
            dayNames: ['Domingo', 'Lunes', 'Martes', 'Miercoles', 'Jueves', 'Viernes', 'Sabado'],
            dayNamesShort: ['Dom', 'Lun', 'Mar', 'Mie', 'Jue', 'Vie', 'Sab'],
            monthNames: ['Enero', 'Febrero', 'Marzo', 'Abril', 'Mayo', 'Junio', 'Julio', 'Agosto', 'Septiembre', 'Octubre', 'Noviembre', 'Diciembre'],
            monthNamesShort: ['Ene', 'Feb', 'Mar', 'Abr', 'May', 'Jun', 'Jul', 'Ago', 'Sep', 'Oct', 'Nov', 'Dec'],
            timeFormat: 'HH:mm',
            titleFormat: {
                month: 'MMMM yyyy',
                week: "d  ['de' MMMM] ['de' yyyy] { '-' d 'de' MMMM yyyy}",
                day: "dddd, d 'de' MMMM 'de' yyyy"
            },
            header: {
                left: 'prev,next today',
                center: 'title',
                right: 'month,agendaWeek,agendaDay'
            },
            editable: false,
            events: {
                url: 'agenda.ashx',
                data: function() {
                    updatePrint();
                    return {
                        m: $("#<%= DMensajero.ClientID %>").val()
                        , c: $("#<%= DCiudad.ClientID %>").val()
                    };
                }
            },
            eventClick: function(calEvent, jsEvent, view) {

                $("#<%= TId.ClientID %>").val(calEvent.id);
                $("#<%= BVer.ClientID %>").click();
                // $(this).css('border-color', 'red');
            },
            loading: function(bool) {
                if (bool) $('#loading').show();
                else $('#loading').hide();
            },
            viewDisplay: function(view) {
                $.cookie("viewcal", view.name, { expires: 30 });
                updatePrint();
            }
        });

        $("#<%=DCiudad.ClientID %>, #<%=DMensajero.ClientID %>").change(function() {
            $('#calendar').fullCalendar('refetchEvents');
        });
        $("#<%=BBuscar.ClientID %>").click(function() {
            $('#calendar').fullCalendar('refetchEvents');
            return false;
        });
    });
</script>
<style type="text/css">
#calendar {
		min-width: 900px;
		margin: 0 auto;
}
.ui-dialog 
{
    z-index: 10;
}
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<asp:Panel runat="server" ID="PBuscar" DefaultButton="BBuscar">
    <table>
        <tr>
            <td>Ciudad</td>
            <td>Mensajero</td>
        </tr>
        <tr>
            <td>
                <asp:DropDownList ID="DCiudad" runat="server" DataSourceID="SCiudad" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Todas)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SCiudad" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT ciudad.id,ciudad.nombre FROM shared 
                        LEFT JOIN shared AS ciudad ON (ciudad.nReservado=1 AND ciudad.nombre=shared.descripcion)
                        WHERE shared.nReservado=5 
                        AND shared.szReservado IS NOT NULL AND shared.szReservado!='-1'
                        GROUP BY ciudad.id
                        ORDER BY ciudad.nombre;">
                </asp:SqlDataSource>
            </td>
            <td>
                <asp:DropDownList ID="DMensajero" runat="server" DataSourceID="SMensajero" AppendDataBoundItems="true"
                    DataTextField="nombre" DataValueField="id">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SMensajero" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=10002 AND szReservado IS NULL ORDER BY nombre">
                </asp:SqlDataSource>
            </td>
            <td>
                <asp:Button ID="BBuscar" runat="server" Text="Actualizar" />
            </td>
        </tr>
    </table>
</asp:Panel>
<div id='calendar'></div>
<asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UDomicilio">
<ContentTemplate>
<asp:Panel runat="server" CssClass="hide" >
    <asp:TextBox runat="server" ID="TId"></asp:TextBox>
    <asp:Button runat="server" ID="BVer" Text="Ver" onclick="BVer_Click" />
</asp:Panel>
<uc1:domicilio ID="UCDomicilio" runat="server" />
</ContentTemplate>
</asp:UpdatePanel>
<asp:GridView ID="GAgenda" runat="server" DataSourceID="SAgenda" Visible="false" AutoGenerateColumns="False" EmptyDataText="No se encontraron domicilios" AllowPaging="false" DataKeyNames="seguimiento">
    <RowStyle CssClass="GridRow"></RowStyle>
    <FooterStyle CssClass="GridFooter"></FooterStyle>
    <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
    <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
    <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
    <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
    <Columns>
        <asp:BoundField HeaderText="Fecha" DataField="fecha" />
        <asp:BoundField HeaderText="Contacto" DataField="contato" />
        <asp:BoundField HeaderText="Dirección" DataField="direccion" />
        <asp:BoundField HeaderText="Barrio" DataField="barrio" />
        <asp:BoundField HeaderText="Teléfono" DataField="telefono" />
        <asp:BoundField HeaderText="Mensajero" DataField="mensajero" />
        <asp:BoundField HeaderText="Ciudad" DataField="ciudad" />
        <asp:BoundField HeaderText="ODS" DataField="ods" />
        <asp:BoundField HeaderText="Marca" DataField="marca" />
        <asp:BoundField HeaderText="Modelo" DataField="modelo" />
    </Columns>
</asp:GridView>
<asp:SqlDataSource ID="SAgenda" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT 
                                seguimiento,contato,direccion,barrio,ciudad.nombre AS ciudad
                                ,telefono
                                ,seguimiento_domicilio.fecha
                                ,mensajero.nombre AS mensajero
                                ,modelo.nombre AS modelo
                                ,marca.nombre AS marca
                                ,telefono.id AS ods
                            FROM seguimiento_domicilio
                            LEFT JOIN shared AS ciudad ON (ciudad.id=seguimiento_domicilio.ciudad)
                            LEFT JOIN shared AS mensajero ON (mensajero.id=seguimiento_domicilio.mensajero)
                            LEFT JOIN seguimiento_telefonico ON (seguimiento_telefonico.id=seguimiento_domicilio.seguimiento)
                            LEFT JOIN telefono ON (telefono.id=seguimiento_telefonico.ods)
                            LEFT JOIN shared AS modelo ON (telefono.modelo=modelo.id)
                            LEFT JOIN shared AS marca ON (marca.id=modelo.parametro1)
                            WHERE 
                            seguimiento_domicilio.fecha BETWEEN @desde AND @hasta
                            AND (@mensajero=0 OR seguimiento_domicilio.mensajero=@mensajero)
                            AND (@ciudad=0 OR seguimiento_domicilio.ciudad=@ciudad) ORDER BY seguimiento_domicilio.fecha">
                <SelectParameters>
                    <asp:ControlParameter ControlID="DCiudad" Name="ciudad" PropertyName="SelectedValue" />
                    <asp:ControlParameter ControlID="DMensajero" Name="mensajero" PropertyName="SelectedValue" />
                </SelectParameters>
                </asp:SqlDataSource>
</asp:Content>