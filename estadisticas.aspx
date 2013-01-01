<%@ Page Title="Estadísticas" Language="C#" MasterPageFile="~/ingreso.master" AutoEventWireup="true" CodeFile="estadisticas.aspx.cs" Inherits="estadisticas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script type="text/javascript">
    $(function() {
        $("#accordion").accordion({ autoHeight: false, navigation: true, collapsible: true, active: false, animated: false,
            change: function(event, ui) {
                ui.newContent.children('div:eq(0)').children(':submit').click();
            }
        });
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<table>
    <tr>
        <td width="1">Desde<asp:RequiredFieldValidator ControlToValidate="TDesde" ErrorMessage="Por favor ingrese una fecha." ID="RequiredFieldValidator4" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
<asp:RangeValidator ControlToValidate="TDesde" runat="server" ErrorMessage="Por favor ingrese una fecha valida." MinimumValue="01/01/1930" MaximumValue="01/01/2100" ID="RangeValidator3" Display="Dynamic" Type="Date">*</asp:RangeValidator></td>
        <td width="1">Hasta<asp:RequiredFieldValidator ControlToValidate="THasta" ErrorMessage="Por favor ingrese una fecha." ID="RequiredFieldValidator1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
<asp:RangeValidator ControlToValidate="THasta" runat="server" ErrorMessage="Por favor ingrese una fecha valida." MinimumValue="01/01/1930" MaximumValue="01/01/2100" ID="RangeValidator1" Display="Dynamic" Type="Date">*</asp:RangeValidator></td>
        <td width="1">Concepto</td>
        <td width="1" nowrap="nowrap"><asp:CheckBox runat="server" ID="CAgrupar" Text="Agrupar" Checked="true" /></td>
        <td width="100%"></td>
    </tr>
    <tr>
        <td><asp:TextBox runat="server" ID="TDesde" CssClass="fecha"></asp:TextBox></td>
        <td><asp:TextBox runat="server" ID="THasta" CssClass="fecha"></asp:TextBox></td>
        <td>
            <asp:DropDownList ID="DConcepto" runat="server">
                    <asp:ListItem Text="Digitador ingreso" Value="0"></asp:ListItem>
                    <asp:ListItem Text="Digitador reparación" Value="1"></asp:ListItem>
                    <asp:ListItem Text="Digitador envío" Value="2"></asp:ListItem>
                    <asp:ListItem Text="Técnico" Value="3"></asp:ListItem>
                    <asp:ListItem Text="CAC" Value="4"></asp:ListItem>
            </asp:DropDownList>
        </td>
        <td><asp:Button runat="server" ID="BSinReparar" Text="Buscar" onclick="BSinReparar_Click" /></td>
        <td width="100%">&nbsp;</td>
    </tr>
    <tr>
        <td colspan="5" class="tabs">&nbsp;</td>
    </tr>
    <tr>
        <td colspan="5">
        <asp:Repeater runat="server" ID="RAlertas" DataSourceID="SAlertas" Visible="false">
    <HeaderTemplate>
        <script type="text/javascript" src="https://www.google.com/jsapi"></script>
        <script type="text/javascript">
            google.load("visualization", "1", { packages: ["corechart"] });
            google.setOnLoadCallback(drawChart);
            function drawChart() {
                var data = google.visualization.arrayToDataTable([
                  ['Concepto', 'Teléfonos']
                  <asp:Repeater runat="server" ID="RChart" DataSourceID="SAlertas">
                    <ItemTemplate>
                        ,['<%# Eval("concepto") %>', <%# Eval("total") %>]
                    </ItemTemplate>
                </asp:Repeater>
                ]);

                var options = {
                    title: 'Estadísticas',
                    hAxis: { title: '<%= DConcepto.SelectedItem.Text %>' }
                };

                var chart = new google.visualization.ColumnChart(document.getElementById('chart_div'));
                chart.draw(data, options);
            }
        </script>                
        <div id="chart_div"></div>
        <div id="accordion">
    </HeaderTemplate>
    <ItemTemplate>
        <h3><a href="#"><asp:Label runat="server" ID="LT" Text='<%# Eval("concepto") %>'></asp:Label> (<asp:Label runat="server" ID="LC" Text='<%# Eval("total") %>'></asp:Label> Teléfonos)</a></h3>
        <div class="hide">
            <asp:UpdatePanel runat="server" ID="UD" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:HiddenField runat="server" ID="HD" Value='<%# Eval("concepto") %>' />
                    <asp:Image runat="server" ID="IL" ImageUrl="~/css/ajax-loader.gif" />
                    <asp:Button runat="server" ID="BA" OnClick="OnClickBA" CssClass="hide" />
                    <asp:GridView ID="GO" Visible="false" runat="server" AutoGenerateColumns="False" EmptyDataText="No se encontraron ordenes" AllowSorting="true">
                        <RowStyle CssClass="GridRow"></RowStyle>
                        <FooterStyle CssClass="GridFooter"></FooterStyle>
                        <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
                        <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                        <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
                        <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                        <Columns>
                            <asp:BoundField DataField="fecha" SortExpression="fecha" HeaderText="Fecha" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:d}" />
                            <asp:BoundField DataField="total" SortExpression="total" HeaderText="Total" ItemStyle-HorizontalAlign="Right" />
                        </Columns>
                    </asp:GridView>
                    <asp:SqlDataSource ID="SO" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        SelectCommand="(
                                        SELECT DATE(fechas.digitacion) AS fecha
                                        ,COUNT(*) AS total
                                        FROM fechas
                                        LEFT JOIN empleados ON (empleados.id=fechas.id)
                                        LEFT JOIN usuarios AS digitador ON (digitador.id=empleados.digitador)
                                        WHERE
                                        @concepto=0
                                        AND fechas.digitacion BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y') AND STR_TO_DATE(@hasta, '%d/%m/%Y')
                                        AND digitador.nombre=@selconcepto
                                        GROUP BY fecha
                                        ORDER BY fecha
                                    ) UNION (
                                        SELECT DATE(fechas.reparacion) AS fecha
                                        ,COUNT(*) AS total
                                        FROM fechas
                                        LEFT JOIN empleados ON (empleados.id=fechas.id)
                                        LEFT JOIN usuarios AS digitador ON (digitador.id=empleados.digitadorf)
                                        WHERE
                                        @concepto=1
                                        AND fechas.reparacion BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y') AND STR_TO_DATE(@hasta, '%d/%m/%Y')
                                        AND digitador.nombre=@selconcepto
                                        GROUP BY fecha
                                        ORDER BY fecha
                                    ) UNION (
                                        SELECT DATE(fechas.digitacion) AS fecha
                                        ,COUNT(*) AS total
                                        FROM fechas
                                        LEFT JOIN empleados ON (empleados.id=fechas.id)
                                        LEFT JOIN usuarios AS digitador ON (digitador.id=empleados.digitadorEnvio)
                                        WHERE
                                        @concepto=2
                                        AND fechas.digitacion BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y') AND STR_TO_DATE(@hasta, '%d/%m/%Y')
                                        AND digitador.nombre=@selconcepto
                                        GROUP BY fecha
                                        ORDER BY fecha
                                    ) UNION (
                                        SELECT DATE(fechas.reparacion) AS fecha
                                        ,COUNT(*) AS total
                                        FROM fechas
                                        LEFT JOIN empleados ON (empleados.id=fechas.id)
                                        LEFT JOIN shared AS tecnico ON (tecnico.id=empleados.tecnico)
                                        WHERE
                                        @concepto=3
                                        AND fechas.reparacion BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y') AND STR_TO_DATE(@hasta, '%d/%m/%Y')
                                        AND tecnico.nombre=@selconcepto
                                        GROUP BY fecha
                                        ORDER BY fecha
                                    ) UNION (
                                        SELECT DATE(fechas.ingreso) AS fecha
                                        ,COUNT(*) AS total
                                        FROM fechas
                                        LEFT JOIN empleados ON (empleados.id=fechas.id)
                                        LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)
                                        WHERE
                                        @concepto=4
                                        AND fechas.ingreso BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y') AND STR_TO_DATE(@hasta, '%d/%m/%Y')
                                        AND cac.nombre=@selconcepto
                                        GROUP BY fecha
                                        ORDER BY fecha
                                    )">
                          <SelectParameters>
                            <asp:ControlParameter ControlID="TDesde" Name="desde" PropertyName="Text" />
                            <asp:ControlParameter ControlID="THasta" Name="hasta" PropertyName="Text" />
                            <asp:ControlParameter ControlID="DConcepto" PropertyName="SelectedValue" Name="concepto" />
                            <asp:ControlParameter ControlID="HD" PropertyName="Value" Name="selconcepto" />
                          </SelectParameters>
                    </asp:SqlDataSource>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="BA" EventName="Click" />
                </Triggers>
            </asp:UpdatePanel>
        </div>
    </ItemTemplate>
    <FooterTemplate>
        </div>
    </FooterTemplate>
</asp:Repeater>
<asp:SqlDataSource ID="SAlertas" runat="server" 
    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
    SelectCommand="(
                SELECT digitador.nombre AS concepto
                ,COUNT(*) AS total
                FROM fechas
                LEFT JOIN empleados ON (empleados.id=fechas.id)
                LEFT JOIN usuarios AS digitador ON (digitador.id=empleados.digitador)
                WHERE
                @concepto=0
                AND empleados.digitador IS NOT NULL
                AND fechas.digitacion BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y') AND STR_TO_DATE(@hasta, '%d/%m/%Y')
                GROUP BY concepto
                ORDER BY concepto
            ) UNION (
                SELECT digitador.nombre AS concepto
                ,COUNT(*) AS total
                FROM fechas
                LEFT JOIN empleados ON (empleados.id=fechas.id)
                LEFT JOIN usuarios AS digitador ON (digitador.id=empleados.digitadorf)
                WHERE
                @concepto=1
                AND empleados.digitadorf IS NOT NULL
                AND fechas.reparacion BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y') AND STR_TO_DATE(@hasta, '%d/%m/%Y')
                GROUP BY concepto
                ORDER BY concepto
            ) UNION (
                SELECT digitador.nombre AS concepto
                ,COUNT(*) AS total
                FROM fechas
                LEFT JOIN empleados ON (empleados.id=fechas.id)
                LEFT JOIN usuarios AS digitador ON (digitador.id=empleados.digitadorEnvio)
                WHERE
                @concepto=2
                AND empleados.digitadorEnvio IS NOT NULL
                AND fechas.digitacion BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y') AND STR_TO_DATE(@hasta, '%d/%m/%Y')
                GROUP BY concepto
                ORDER BY concepto
            ) UNION (
                SELECT tecnico.nombre AS concepto
                ,COUNT(*) AS total
                FROM fechas
                LEFT JOIN empleados ON (empleados.id=fechas.id)
                LEFT JOIN shared AS tecnico ON (tecnico.id=empleados.tecnico)
                WHERE
                @concepto=3
                AND empleados.tecnico IS NOT NULL
                AND fechas.reparacion BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y') AND STR_TO_DATE(@hasta, '%d/%m/%Y')
                GROUP BY concepto
                ORDER BY concepto
            ) UNION (
                SELECT cac.nombre AS concepto
                ,COUNT(*) AS total
                FROM fechas
                LEFT JOIN empleados ON (empleados.id=fechas.id)
                LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)
                WHERE
                @concepto=4
                AND empleados.sucursal IS NOT NULL
                AND fechas.ingreso BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y') AND STR_TO_DATE(@hasta, '%d/%m/%Y')
                GROUP BY concepto
                ORDER BY concepto
            ) ORDER BY total DESC
            ">
    <SelectParameters>
        <asp:ControlParameter ControlID="TDesde" Name="desde" PropertyName="Text" />
        <asp:ControlParameter ControlID="THasta" Name="hasta" PropertyName="Text" />
        <asp:ControlParameter ControlID="DConcepto" PropertyName="SelectedValue" Name="concepto" />
    </SelectParameters>
</asp:SqlDataSource>    
        </td>
    </tr>
    
    <tr>
        <td colspan="5">
        <asp:GridView ID="GOrdenes" Visible="false" runat="server" AutoGenerateColumns="False" DataSourceID="SOrdenes" EmptyDataText="No se encontraron ordenes"
        AllowPaging="true" AllowSorting="true" PageSize="50">
            <RowStyle CssClass="GridRow"></RowStyle>
            <FooterStyle CssClass="GridFooter"></FooterStyle>
            <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
            <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
            <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
            <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
            <Columns>
                <asp:BoundField DataField="concepto" SortExpression="concepto" HeaderText="Concepto" />
                <asp:BoundField DataField="fecha" SortExpression="fecha" HeaderText="Fecha" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:d}" />
                <asp:BoundField DataField="total" SortExpression="total" HeaderText="Total" ItemStyle-HorizontalAlign="Right" />
            </Columns>
        </asp:GridView>
        <asp:SqlDataSource ID="SOrdenes" runat="server" 
            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
            SelectCommand="(
                                        SELECT DATE(fechas.digitacion) AS fecha
                                        ,digitador.nombre AS concepto
                                        ,COUNT(*) AS total
                                        FROM fechas
                                        LEFT JOIN empleados ON (empleados.id=fechas.id)
                                        LEFT JOIN usuarios AS digitador ON (digitador.id=empleados.digitador)
                                        WHERE
                                        @concepto=0
                                        AND empleados.digitador IS NOT NULL
                                        AND fechas.digitacion BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y') AND STR_TO_DATE(@hasta, '%d/%m/%Y')
                                        GROUP BY concepto,fecha
                                        ORDER BY concepto,fecha
                                    ) UNION (
                                        SELECT DATE(fechas.reparacion) AS fecha
                                        ,digitador.nombre AS concepto
                                        ,COUNT(*) AS total
                                        FROM fechas
                                        LEFT JOIN empleados ON (empleados.id=fechas.id)
                                        LEFT JOIN usuarios AS digitador ON (digitador.id=empleados.digitadorf)
                                        WHERE
                                        @concepto=1
                                        AND empleados.digitadorf IS NOT NULL
                                        AND fechas.reparacion BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y') AND STR_TO_DATE(@hasta, '%d/%m/%Y')
                                        GROUP BY concepto,fecha
                                        ORDER BY concepto,fecha
                                    ) UNION (
                                        SELECT DATE(fechas.digitacion) AS fecha
                                        ,digitador.nombre AS concepto
                                        ,COUNT(*) AS total
                                        FROM fechas
                                        LEFT JOIN empleados ON (empleados.id=fechas.id)
                                        LEFT JOIN usuarios AS digitador ON (digitador.id=empleados.digitadorEnvio)
                                        WHERE
                                        @concepto=2
                                        AND empleados.digitadorEnvio IS NOT NULL
                                        AND fechas.digitacion BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y') AND STR_TO_DATE(@hasta, '%d/%m/%Y')
                                        GROUP BY concepto,fecha
                                        ORDER BY concepto,fecha
                                    ) UNION (
                                        SELECT DATE(fechas.reparacion) AS fecha
                                        ,tecnico.nombre AS concepto
                                        ,COUNT(*) AS total
                                        FROM fechas
                                        LEFT JOIN empleados ON (empleados.id=fechas.id)
                                        LEFT JOIN shared AS tecnico ON (tecnico.id=empleados.tecnico)
                                        WHERE
                                        @concepto=3
                                        AND empleados.tecnico IS NOT NULL
                                        AND fechas.reparacion BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y') AND STR_TO_DATE(@hasta, '%d/%m/%Y')
                                        GROUP BY concepto,fecha
                                        ORDER BY concepto,fecha
                                    ) UNION (
                                        SELECT DATE(fechas.ingreso) AS fecha
                                        ,cac.nombre AS concepto
                                        ,COUNT(*) AS total
                                        FROM fechas
                                        LEFT JOIN empleados ON (empleados.id=fechas.id)
                                        LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)
                                        WHERE
                                        @concepto=4
                                        AND empleados.sucursal IS NOT NULL
                                        AND fechas.ingreso BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y') AND STR_TO_DATE(@hasta, '%d/%m/%Y')
                                        GROUP BY concepto,fecha
                                        ORDER BY concepto,fecha
                                    )">
              <SelectParameters>
                <asp:ControlParameter ControlID="TDesde" Name="desde" PropertyName="Text" />
                <asp:ControlParameter ControlID="THasta" Name="hasta" PropertyName="Text" />
                <asp:ControlParameter ControlID="DConcepto" PropertyName="SelectedValue" Name="concepto" />
              </SelectParameters>
        </asp:SqlDataSource>
        </td>
    </tr>
</table>
</asp:Content>

