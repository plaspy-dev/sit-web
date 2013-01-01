<%@ Page Title="Teléfonos sin reclamar" Language="C#" MasterPageFile="~/ingreso.master" AutoEventWireup="true" CodeFile="sinreclamar.aspx.cs" Inherits="sinreclamar" %>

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
                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=5 AND nombre NOT LIKE 'cps%' AND szReservado!='-1' ORDER BY nombre">
            </asp:SqlDataSource>
        </td>
        <td><asp:Button runat="server" ID="BSinReparar" Text="Buscar" 
                onclick="BSinReparar_Click" /></td>
        <td width="100%"></td>
    </tr>
    <tr>
        <td colspan="4" class="tabs">&nbsp;</td>
    </tr>
    <tr>
        <td colspan="4">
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
                        SelectCommand="SELECT 
                                    TO_DAYS(sysdate())-TO_DAYS(fechas.ingreso) AS dias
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
                                    WHERE 
                                    fechas.reparacion IS NOT NULL
                                    AND (@cac=0 OR empleados.sucursal=@cac)
                                    AND (fechas.salidafinal IS NULL
                                    AND cac.nombre NOT LIKE 'cps%'
                                    AND (cac.szReservado IS NOT NULL OR cac.szReservado NOT LIKE '-1'))
                                    AND (@modelo=0 OR empleados.sucursal=@modelo)
                                    AND TO_DAYS(sysdate())-TO_DAYS(fechas.ingreso)=@dias">
                          <SelectParameters>
                            <asp:ControlParameter ControlID="DModelos" Name="modelo" PropertyName="SelectedValue" />
                            <asp:ControlParameter ControlID="DCAC" Name="cac" PropertyName="SelectedValue" />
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
    SelectCommand="SELECT TO_DAYS(sysdate())-TO_DAYS(fechas.ingreso) AS dias, count(*) AS total FROM ods
                LEFT JOIN fechas ON (fechas.id=ods.numero)
                LEFT JOIN movimiento ON (movimiento.id=ods.numero)
                LEFT JOIN empleados ON (empleados.id=ods.numero)
                LEFT JOIN shared ON (shared.id=empleados.sucursal)
                WHERE
                fechas.reparacion IS NOT NULL
                AND (@cac=0 OR empleados.sucursal=@cac)
                AND (fechas.salidafinal IS NULL
                AND cac.nombre NOT LIKE 'cps%'
                AND (cac.szReservado IS NOT NULL OR cac.szReservado NOT LIKE '-1'))
                AND (@modelo=0 OR empleados.sucursal=@modelo)
                GROUP BY dias ORDER BY dias DESC;">
    <SelectParameters>
        <asp:ControlParameter ControlID="DModelos" Name="modelo" PropertyName="SelectedValue" />
        <asp:ControlParameter ControlID="DCAC" Name="cac" PropertyName="SelectedValue" />
    </SelectParameters>
</asp:SqlDataSource>    
        </td>
    </tr>
    
    <tr>
        <td colspan="4">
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
            SelectCommand="SELECT 
                            TO_DAYS(sysdate())-TO_DAYS(fechas.ingreso) AS dias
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
                            WHERE 
                            fechas.reparacion IS NOT NULL
                            AND (@cac=0 OR empleados.sucursal=@cac)
                            AND (fechas.salidafinal IS NULL
                            AND cac.nombre NOT LIKE 'cps%'
                            AND (cac.szReservado IS NOT NULL OR cac.szReservado NOT LIKE '-1'))
                            AND (@modelo=0 OR empleados.sucursal=@modelo)
                            ORDER BY dias DESC">
              <SelectParameters>
                <asp:ControlParameter ControlID="DModelos" Name="modelo" PropertyName="SelectedValue" />
                <asp:ControlParameter ControlID="DCAC" Name="cac" PropertyName="SelectedValue" />
              </SelectParameters>
        </asp:SqlDataSource>
        </td>
    </tr>
</table>
</asp:Content>

