<%@ Page Title="Contactos realizados" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="contactosrealizados.aspx.cs" Inherits="callcenter_contactosrealizados" %>
<%@ Register src="domicilio.ascx" tagname="domicilio" tagprefix="uc1" %>
<%@ Register src="pqr.ascx" tagname="pqr" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<link rel="Stylesheet" type="text/css" href="<%=SITVersion.JSPath("fullcalendar/fullcalendar.css")%>" />
<link rel="Stylesheet" type="text/css" href="<%=SITVersion.JSPath("fullcalendar/fullcalendar.print.css")%>" media="print" />
<script type="text/javascript" src="<%=SITVersion.JSPath("fullcalendar/fullcalendar.min.js")%>"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<asp:Panel runat="server" ID="PBuscar" DefaultButton="BBuscar">
    <table>
        <tr>
            <td>Desde</td>
            <td>Hasta</td>
            <td>Resultado</td>
            <td>Ciudad</td>
            <td>CAC</td>
            <td>Contactado por</td>
            <td>Mensajero</td>
            <td></td>
        </tr>
        <tr>
            <td>
                <asp:TextBox ID="TDesde" runat="server" CssClass="fechahora"></asp:TextBox>
                <asp:RequiredFieldValidator ControlToValidate="TDesde" ErrorMessage="Por favor ingrese una fecha desde." ID="RequiredFieldValidator4" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ControlToValidate="TDesde" ErrorMessage="Por favor ingrese una fecha valida" Display="Dynamic" SetFocusOnError="true" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((19|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((19|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((19|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)))) (0[0-9]|1\d|2[0-3]):([0-5]\d)$" runat="server" >*</asp:RegularExpressionValidator>
            </td>
            <td>
                <asp:TextBox ID="THasta" runat="server" CssClass="fechahora"></asp:TextBox>
                <asp:RequiredFieldValidator ControlToValidate="THasta" ErrorMessage="Por favor ingrese una fecha hasta." ID="RequiredFieldValidator1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" ControlToValidate="THasta" ErrorMessage="Por favor ingrese una fecha valida" Display="Dynamic" SetFocusOnError="true" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((19|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((19|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((19|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)))) (0[0-9]|1\d|2[0-3]):([0-5]\d)$" runat="server" >*</asp:RegularExpressionValidator>
            </td>
            <td>
                <asp:DropDownList ID="DResultado" runat="server" DataSourceID="SResultado" AppendDataBoundItems="true" CssClass="anchomaxcombo"
                    DataTextField="nombre" DataValueField="id">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SResultado" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=10001 AND szReservado IS NULL ORDER BY nombre">
                </asp:SqlDataSource> 
            </td>
            <td>
                <asp:DropDownList ID="DCiudad" runat="server" DataSourceID="SCiudad" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" CssClass="anchomaxcombo">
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
               <asp:DropDownList ID="DCAC" runat="server" DataSourceID="SCAC" AppendDataBoundItems="true" CssClass="anchomaxcombo"
                    DataTextField="nombre" DataValueField="id">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SCAC" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=5 AND szReservado IS NOT NULL AND szReservado!=-1 AND (extra IS NULL OR extra!=-1) ORDER BY nombre">
                </asp:SqlDataSource> 
            </td>
            <td>
                <asp:DropDownList ID="DUsuario" runat="server" DataSourceID="SUsuario" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" CssClass="anchomaxcombo">
                    <asp:ListItem Text="(Todas)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SUsuario" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT usuarios.id AS id,usuarios.nombre AS nombre FROM usuarios WHERE usuarios.grupo IN (4121,4124) AND (usuarios.estado IS NULL OR usuarios.estado!=-1) ORDER BY usuarios.nombre;">
                </asp:SqlDataSource>
            </td>
            <td>
                <asp:DropDownList ID="DMensajero" runat="server" DataSourceID="SMensajero" AppendDataBoundItems="true" CssClass="anchomaxcombo"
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
                <asp:Button ID="BBuscar" runat="server" Text="Buscar" onclick="BBuscar_Click" />
            </td>
        </tr>
    </table>
    <asp:Panel runat="server" ID="PGrafica" Visible="false"> 
        <style type="text/css">
            .zoomb
            {
                position: absolute;
                display: none;
                z-index: 1;
                padding-left: 30px;
            }
        </style>
        <script type="text/javascript" src="https://www.google.com/jsapi"></script>
        <script type="text/javascript">
                var chart = null;
                var zoom_factor=2;
                function setTotalView() {
                    
                    zoom_factor=2;
                    if(chart.getDataTable().getNumberOfRows()<3) {
                        if(chart.getDataTable().getNumberOfRows()<2)
                            zoom_factor=1;
                        setDetailView();
                        $(".zoomb").hide();
                        return;
                    }
                    var options = chart.getOptions();
                    options.hAxis.viewWindow.max = chart.getDataTable().getNumberOfRows()<20 ? chart.getDataTable().getNumberOfRows() : 20;
                    options.hAxis.showTextEvery = parseInt(options.hAxis.viewWindow.max/3);
                    options.hAxis.viewWindow.min = 0;
                    $(".zoomb").hide();
                    chart.setView({
                      'columns': [0, chart.getDataTable().getNumberOfColumns()-1]
                    });
                    chart.draw();
                  }

                    var selectedPointOld=null;
                  function setDetailView() {
                  
                    if(zoom_factor<=0) {
                        zoom_factor=0;
                        return;
                    }
                    zoom_factor--;
                    var options = chart.getOptions();
                    var selectedPoint = chart.getChart().getSelection()[0];
                    if(!selectedPoint)
                        selectedPoint =selectedPointOld;
                    selectedPointOld= selectedPoint;
                    var center = selectedPoint ? selectedPoint.row : (chart.getDataTable().getNumberOfRows()<2 ? 0 : 1);
                    options.hAxis.viewWindow.min = center - zoom_factor;
                    options.hAxis.viewWindow.max = center + zoom_factor+1;
                    options.hAxis.showTextEvery = 1;
                    var columnas= new Array();
			// corrige bug del mono con el signo menor que
                    for(var i=0; i<=chart.getDataTable().getNumberOfColumns()-2;i++)
                        columnas.push(i);
                    chart.setView({
                      'columns': columnas
                    });
                    chart.draw();
                    $(".zoomb").show();
                    chart.draw();
                  }
      
                google.load("visualization", "1", { packages: ["corechart"] });
                google.setOnLoadCallback(drawChart);
                function drawChart() {
                    var data = google.visualization.arrayToDataTable([
                      ['Contactado por', 'Llamadas']<asp:Repeater runat="server" ID="RDigitador" DataSourceID="SDigitador"><ItemTemplate>,['<%# Eval("nombre") %>', <%# Eval("total") %>]</ItemTemplate></asp:Repeater>
                    ]);
                    chart = new google.visualization.PieChart(document.getElementById('dDigitador'));
                    chart.draw(data, { title: 'Contactado por','chartArea': {width: '100%', height: '90%'}});
                    
                    chart = new google.visualization.ChartWrapper({
                      chartType: 'ColumnChart',
                      containerId: 'dResultado',
                      dataTable: [<asp:Literal runat="server" ID="LEstados"></asp:Literal>],
                      options: {
                        hAxis: {
                          viewWindow: {}
                        },
                        animation: {
                          'duration': 1000,
                          'easing': 'in'
                        }
                        ,chartArea: {left:30,top:20,width: '75%', height: '80%'}
                      }
                    });
                    chart.draw();
                    
                    $("#zatras").click(function() {
                        setTotalView();
                        return false;
                      });
                      $("#zoomin").click(function() {
                        setDetailView();
                        return false;
                      });
                      $("#zoomout").click(function() {
                        zoom_factor+=2;
                        setDetailView();
                        return false;
                      });
                    
                    setTotalView();
                    google.visualization.events.addListener(chart, 'select', setDetailView);
                }
        </script>
        <asp:SqlDataSource ID="SDigitador" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT contactadopor.id, contactadopor.nombre,COUNT(seguimiento_telefonico.id) AS total
                        FROM seguimiento_telefonico
                        LEFT JOIN seguimiento_domicilio ON (seguimiento_domicilio.seguimiento=seguimiento_telefonico.id)
                        LEFT JOIN usuarios AS contactadopor ON (contactadopor.id=seguimiento_telefonico.contactadopor)
                        LEFT JOIN empleados ON (empleados.id=seguimiento_telefonico.ods)
                        LEFT JOIN ods ON (ods.numero=seguimiento_telefonico.ods)
                        LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)
                        WHERE 
                        seguimiento_telefonico.fecha BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y %H:%i') AND STR_TO_DATE(@hasta, '%d/%m/%Y %H:%i')
                        AND (@resultado=0 OR @resultado=seguimiento_telefonico.estado)
                        AND (@usuario=0 OR @usuario=seguimiento_telefonico.contactadopor)
                        AND (@mensajero=0 OR @mensajero=seguimiento_domicilio.mensajero)
                        AND (@ciudad=0 OR @ciudad=ods.ciudad)
                        AND (@cac=0 OR @cac=empleados.sucursal)
                        GROUP BY contactadopor.id
                        ORDER BY total DESC">
                 <SelectParameters>
                    <asp:ControlParameter ControlID="TDesde" Name="desde" PropertyName="Text" />
                    <asp:ControlParameter ControlID="THasta" Name="hasta" PropertyName="Text" />
                    <asp:ControlParameter ControlID="DCAC" Name="cac" PropertyName="SelectedValue" />
                    <asp:ControlParameter ControlID="DCiudad" Name="ciudad" PropertyName="SelectedValue" />
                    <asp:ControlParameter ControlID="DMensajero" Name="mensajero" PropertyName="SelectedValue" />
                    <asp:ControlParameter ControlID="DUsuario" Name="usuario" PropertyName="SelectedValue" />
                    <asp:ControlParameter ControlID="DResultado" Name="resultado" PropertyName="SelectedValue" />
                 </SelectParameters>
        </asp:SqlDataSource>
        <table>
            <tr>
                <td><div id="dDigitador" style="width: 400px; height: 300px;"></div></td>
                <td><div class="zoomb"><button id="zatras">Atras</button><button id="zoomin">+</button><button id="zoomout">-</button></div><div id="dResultado" style="width: 700px; height: 300px;"></div></td>
            </tr>
        </table>
    </asp:Panel>
    <asp:UpdatePanel runat="server">
    <ContentTemplate>
    <asp:GridView ID="GResultados" runat="server" DataSourceID="SResultados" Visible="false"
        AutoGenerateColumns="False" EmptyDataText="No se encontraron ODS" 
        AllowPaging="true" PageSize="50"
        AllowSorting="True" DataKeyNames="id" 
        onrowcommand="GResultados_RowCommand">
        <RowStyle CssClass="GridRow"></RowStyle>
        <FooterStyle CssClass="GridFooter"></FooterStyle>
        <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
        <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
        <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
        <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
        <Columns>
            <asp:HyperLinkField DataNavigateUrlFormatString="~/callcenter/contacto.aspx?ods={0}" DataNavigateUrlFields="numero" DataTextField="numero" HeaderText="ODS" ItemStyle-HorizontalAlign="Right" Target="_blank" />
            <asp:BoundField HeaderText="Fecha" DataField="fecha" SortExpression="fecha" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
            <asp:BoundField HeaderText="Resultado" DataField="estado" SortExpression="estado" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Contactado por" DataField="nombre" SortExpression="nombre" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Persona contactada" DataField="contactado" SortExpression="contactado" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Observaciones" DataField="observaciones" SortExpression="observaciones" />
            <asp:BoundField HeaderText="CAC" DataField="cac" SortExpression="cac" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="CAC Actual" DataField="cacactual" SortExpression="cacactual" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Ciudad" DataField="ciudad" SortExpression="ciudad" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Estado intermedio" DataField="estadointermedio" SortExpression="estadointermedio" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Estado final" DataField="estadofinal" SortExpression="estadofinal" ItemStyle-Wrap="false" />
            <asp:TemplateField HeaderText="Domicilio" SortExpression="domicilio" ItemStyle-HorizontalAlign="Right" ItemStyle-Wrap="false">
                <ItemTemplate>
                    <asp:LinkButton ID="LinkButton1" runat="server" CommandName="domicilio" CommandArgument='<%# Eval("id") %>' Text='<%# Eval("domicilio") %>'></asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField HeaderText="Mensajero" DataField="mensajero" SortExpression="mensajero" ItemStyle-Wrap="false" />
            <asp:TemplateField HeaderText="Escalamiento" SortExpression="pqr">
                <ItemTemplate>
                    <asp:LinkButton ID="LinkButton2" runat="server" CommandName="pqr" CommandArgument='<%# Eval("id") %>' Text='<%# Eval("pqr") %>'></asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField HeaderText="Contactos realizados" DataField="total" SortExpression="total" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
        </Columns>
    </asp:GridView>
    <div style="text-align: right;">
        <asp:Label ID="LTotal" runat="server" Text=""></asp:Label>
    </div>
    <uc1:domicilio ID="UCDomicilio" runat="server" />
    <uc1:pqr ID="UCPQR" runat="server" />
    </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SResultados" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT seguimiento_telefonico.id,seguimiento_telefonico.ods AS numero
                        ,seguimiento_telefonico.fecha
                        ,contactadopor.nombre
                        ,seguimiento_telefonico.contactado
                        ,seguimiento_telefonico.observaciones
                        ,estado.nombre AS estado
                        ,cac.nombre AS cac
                        ,ciudad.nombre AS ciudad
                        ,seguimiento_domicilio.fecha AS domicilio
                        ,seguimiento_pqr.motivo AS pqr
                        ,mensajero.nombre AS mensajero
                        ,EstadoIntermedio.nombre AS estadointermedio
                        ,estadofinal.nombre AS estadofinal
                        ,IF(movimiento.envio IS NOT NULL AND movimiento.llegada IS NULL,cacactual.nombre,'') AS cacactual
                        ,COUNT(s.id) AS total
                        FROM seguimiento_telefonico
                        LEFT JOIN seguimiento_domicilio ON (seguimiento_domicilio.seguimiento=seguimiento_telefonico.id)
                        LEFT JOIN seguimiento_pqr ON (seguimiento_pqr.seguimiento=seguimiento_telefonico.id)
                        LEFT JOIN usuarios AS contactadopor ON (contactadopor.id=seguimiento_telefonico.contactadopor)
                        LEFT JOIN shared AS estado ON (estado.id=seguimiento_telefonico.estado) 
                        LEFT JOIN empleados ON (empleados.id=seguimiento_telefonico.ods)
                        LEFT JOIN ods ON (ods.numero=seguimiento_telefonico.ods)
                        LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)
                        LEFT JOIN shared AS ciudad ON (ciudad.id=ods.ciudad)
                        LEFT JOIN seguimiento_telefonico AS s ON (s.ods=seguimiento_telefonico.ods)
                        LEFT JOIN shared AS mensajero ON (seguimiento_domicilio.mensajero=mensajero.id)
                        LEFT JOIN movimiento ON (movimiento.id=seguimiento_telefonico.ods)
                        LEFT JOIN shared AS cacactual ON (cacactual.id=movimiento.ciudad)
                        LEFT JOIN descripcion ON (descripcion.id=ods.numero)
                        LEFT JOIN shared AS estadofinal ON (estadofinal.id=SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1))
                        LEFT JOIN shared AS EstadoIntermedio ON (EstadoIntermedio.id=descripcion.estado)
                        WHERE 
                        seguimiento_telefonico.fecha BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y %H:%i') AND STR_TO_DATE(@hasta, '%d/%m/%Y %H:%i')
                        AND (@resultado=0 OR @resultado=seguimiento_telefonico.estado)
                        AND (@usuario=0 OR @usuario=seguimiento_telefonico.contactadopor)
                        AND (@mensajero=0 OR @mensajero=seguimiento_domicilio.mensajero)
                        AND (@ciudad=0 OR @ciudad=ods.ciudad)
                        AND (@cac=0 OR @cac=empleados.sucursal)
                        GROUP BY seguimiento_telefonico.id
                        ORDER BY fecha">
                 <SelectParameters>
                    <asp:ControlParameter ControlID="TDesde" Name="desde" PropertyName="Text" />
                    <asp:ControlParameter ControlID="THasta" Name="hasta" PropertyName="Text" />
                    <asp:ControlParameter ControlID="DCAC" Name="cac" PropertyName="SelectedValue" />
                    <asp:ControlParameter ControlID="DCiudad" Name="ciudad" PropertyName="SelectedValue" />
                    <asp:ControlParameter ControlID="DMensajero" Name="mensajero" PropertyName="SelectedValue" />
                    <asp:ControlParameter ControlID="DUsuario" Name="usuario" PropertyName="SelectedValue" />
                    <asp:ControlParameter ControlID="DResultado" Name="resultado" PropertyName="SelectedValue" />
                 </SelectParameters>
    </asp:SqlDataSource>
</asp:Panel>
</asp:Content>