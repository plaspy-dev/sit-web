<%@ Page Title="Teléfonos sin reparar" Language="C#" MasterPageFile="~/ingreso.master" AutoEventWireup="true" CodeFile="alarmas.aspx.cs" Inherits="alarmas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script type="text/javascript">
    $(function() {
        $("#accordion").accordion({ autoHeight: false, navigation: true, collapsible: true, active: false, animated: false,
            change: function(event, ui) {
                ui.newContent.children('div:eq(0)').children(':submit').click();
            }
        });
        $(".ods a").click(function() {

            external.getODS($(this).attr("href"));
            return false;
        });
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<table>
    <tr>
        <td>Modelo</td>
        <td>CAC</td>
        <td>Observaciones de Reparación</td>
        <td colspan="2"><asp:CheckBox runat="server" ID="CAgrupar" Text="Agrupar" /></td>
    </tr>
    <tr>
        <td><asp:DropDownList ID="DModelos" runat="server" DataSourceID="SModelos" 
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
            <asp:SqlDataSource ID="SModelos" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=13 AND szReservado!='-1' ORDER BY nombre">
            </asp:SqlDataSource></td>
        <td>
            <asp:DropDownList ID="DCAC" runat="server" DataSourceID="SCAC" 
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
            <asp:SqlDataSource ID="SCAC" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=5 AND (szReservado!='-1' OR szReservado IS NULL) ORDER BY nombre">
            </asp:SqlDataSource>
        </td>
        <td>
            <asp:DropDownList ID="DObservaciones" runat="server">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                    <asp:ListItem Text="Con observaciones" Value="1"></asp:ListItem>
                    <asp:ListItem Text="Sin observaciones" Value="2"></asp:ListItem>
            </asp:DropDownList>
        </td>
        <td><asp:Button runat="server" ID="BSinReparar" Text="Buscar" 
                onclick="BSinReparar_Click" /></td>
        <td width="100%"></td>
    </tr>
    <tr>
        <td colspan="5" class="tabs" align="right"><asp:Label runat="server" ID="LResultados"></asp:Label></td>
    </tr>
    <tr>
        <td colspan="5">
        <asp:Repeater runat="server" ID="RAlertas" DataSourceID="SAlertas" Visible="false">
    <HeaderTemplate>
        <div id="accordion">
    </HeaderTemplate>
    <ItemTemplate>
        <h3><a href="#"><asp:Label runat="server" ID="LT" Text='<%# Eval("dias") %>'></asp:Label> Días (<asp:Label runat="server" ID="LC" Text='<%# Eval("total") %>'></asp:Label> Teléfonos)</a></h3>
        <div class="hide">
            <asp:UpdatePanel runat="server" ID="UD" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:HiddenField runat="server" ID="HD" Value='<%# Eval("dias") %>' />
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
                            <asp:HyperLinkField HeaderText="ODS" DataTextField="numero" SortExpression="numero" DataNavigateUrlFields="numero" DataNavigateUrlFormatString="{0}" ItemStyle-HorizontalAlign="Right" ItemStyle-CssClass="ods" />
                            <asp:BoundField DataField="dias" SortExpression="dias" HeaderText="Días" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField DataField="cac" SortExpression="cac" HeaderText="CAC"/>
                            <asp:BoundField DataField="modelo" SortExpression="modelo" HeaderText="Modelo" />
                            <asp:BoundField DataField="nombre" SortExpression="nombre" HeaderText="Nombre usuario" />
                            <asp:BoundField DataField="telefono" SortExpression="telefono" HeaderText="Teléfono" />
                            <asp:BoundField DataField="observaciones" SortExpression="observaciones" HeaderText="Observaciones" />
                        </Columns>
                    </asp:GridView>
                    <asp:SqlDataSource ID="SO" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        SelectCommand="SELECT dias, numero, cac, modelo,nombre,telefono,observaciones FROM
                                    (SELECT
                                    ToWorkingDays(DATE(fechas.ingreso), DATE(sysdate())) AS dias
                                    ,ods.numero,cac.nombre AS cac,modelo.nombre AS modelo
                                    ,clienteods.nombre,clienteods.telefono,ods.ObservacionFinal AS observaciones
                                    FROM descripcion
                                    LEFT JOIN fechas ON (fechas.id=descripcion.id)
                                    LEFT JOIN empleados ON (empleados.id=descripcion.id)
                                    LEFT JOIN telefono ON (telefono.id=descripcion.id)
                                    LEFT JOIN ods ON (ods.numero=descripcion.id)
                                    LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)
                                    LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo)
                                    LEFT JOIN clienteods ON (clienteods.ods=descripcion.id)
                                    WHERE descripcion.PropiedadesEx IS NULL AND descripcion.estado IS NULL
                                    AND fechas.ingreso!='0000-00-00'
                                    AND (@modelo=0 OR telefono.modelo=@modelo)
                                    AND (@cac=0 OR empleados.sucursal=@cac)
                                    AND (@observaciones=0 OR (@observaciones=1 AND ods.observacionFinal IS NOT NULL) OR (@observaciones=2 AND ods.observacionFinal IS NULL))
                                    ) AS t
                                    WHERE dias=@dias">
                          <SelectParameters>
                            <asp:ControlParameter ControlID="DModelos" Name="modelo" PropertyName="SelectedValue" />
                            <asp:ControlParameter ControlID="DCAC" Name="cac" PropertyName="SelectedValue" />
                            <asp:ControlParameter ControlID="DObservaciones" PropertyName="SelectedValue" Name="observaciones" />
                            <asp:ControlParameter ControlID="HD" PropertyName="Value" Name="dias" />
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
    SelectCommand="SELECT dias,COUNT(*) AS total FROM
            (SELECT ToWorkingDays(DATE(fechas.ingreso), DATE(sysdate())) AS dias
            FROM descripcion
            LEFT JOIN fechas ON (fechas.id=descripcion.id)
            LEFT JOIN empleados ON (empleados.id=descripcion.id)
            LEFT JOIN telefono ON (telefono.id=descripcion.id)
            LEFT JOIN ods ON (ods.numero=descripcion.id)
            WHERE descripcion.PropiedadesEx IS NULL AND descripcion.estado IS NULL
            AND fechas.ingreso!='0000-00-00'
            AND (@modelo=0 OR telefono.modelo=@modelo)
            AND (@cac=0 OR empleados.sucursal=@cac)
            AND (@observaciones=0 OR (@observaciones=1 AND ods.observacionFinal IS NOT NULL) OR (@observaciones=2 AND ods.observacionFinal IS NULL))
            ) AS t
            WHERE dias>2
            GROUP BY dias
            ORDER BY dias DESC
            ;">
    <SelectParameters>
        <asp:ControlParameter ControlID="DModelos" Name="modelo" PropertyName="SelectedValue" />
        <asp:ControlParameter ControlID="DCAC" Name="cac" PropertyName="SelectedValue" />
        <asp:ControlParameter ControlID="DObservaciones" PropertyName="SelectedValue" Name="observaciones" />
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
                <asp:HyperLinkField HeaderText="ODS" DataTextField="numero" SortExpression="numero" DataNavigateUrlFields="numero" DataNavigateUrlFormatString="{0}" ItemStyle-HorizontalAlign="Right" ItemStyle-CssClass="ods" />
                <asp:BoundField DataField="dias" SortExpression="dias" HeaderText="Días" ItemStyle-HorizontalAlign="Right" />
                <asp:BoundField DataField="cac" SortExpression="cac" HeaderText="CAC"/>
                <asp:BoundField DataField="modelo" SortExpression="modelo" HeaderText="Modelo" />
                <asp:BoundField DataField="nombre" SortExpression="nombre" HeaderText="Nombre usuario" />
                <asp:BoundField DataField="telefono" SortExpression="telefono" HeaderText="Teléfono" />
                <asp:BoundField DataField="observaciones" SortExpression="observaciones" HeaderText="Observaciones" />
            </Columns>
        </asp:GridView>
        <asp:SqlDataSource ID="SOrdenes" runat="server" 
            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
            SelectCommand="SELECT dias, numero, cac, modelo,nombre,telefono,observaciones FROM
                        (SELECT
                        ToWorkingDays(DATE(fechas.ingreso), DATE(sysdate())) AS dias
                        ,ods.numero,cac.nombre AS cac,modelo.nombre AS modelo
                        ,clienteods.nombre,clienteods.telefono,ods.ObservacionFinal AS observaciones
                        FROM descripcion
                        LEFT JOIN fechas ON (fechas.id=descripcion.id)
                        LEFT JOIN empleados ON (empleados.id=descripcion.id)
                        LEFT JOIN telefono ON (telefono.id=descripcion.id)
                        LEFT JOIN ods ON (ods.numero=descripcion.id)
                        LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)
                        LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo)
                        LEFT JOIN clienteods ON (clienteods.ods=descripcion.id)
                        WHERE descripcion.PropiedadesEx IS NULL AND descripcion.estado IS NULL
                        AND fechas.ingreso!='0000-00-00'
                        AND (@modelo=0 OR telefono.modelo=@modelo)
                        AND (@cac=0 OR empleados.sucursal=@cac)
                        AND (@observaciones=0 OR (@observaciones=1 AND ods.observacionFinal IS NOT NULL) OR (@observaciones=2 AND ods.observacionFinal IS NULL))
                        ) AS t
                        WHERE dias>2 ORDER BY dias DESC">
              <SelectParameters>
                <asp:ControlParameter ControlID="DModelos" Name="modelo" PropertyName="SelectedValue" />
                <asp:ControlParameter ControlID="DCAC" Name="cac" PropertyName="SelectedValue" />
                <asp:ControlParameter ControlID="DObservaciones" PropertyName="SelectedValue" Name="observaciones" />
              </SelectParameters>
        </asp:SqlDataSource>
        </td>
    </tr>
</table>
</asp:Content>

