<%@ Page Title="Solicitudes" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="solicitudes.aspx.cs" Inherits="almacen_solicitudes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
    .deleted {
        color: #ccc;
    }
    .d
    {
        width: 400px;
        white-space: nowrap;
        overflow: hidden;
        text-overflow: ellipsis;
    }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <table>
        <tr>
            <td>Inicio</td>
            <td>Fin</td>
            <td>CAC</td>
            <td>Marca</td>
            <td>Estado Intermedio</td>
        </tr>
        <tr>
            <td><asp:TextBox runat="server" ID="TDesde" CssClass="fechahora"></asp:TextBox></td>
            <td><asp:TextBox runat="server" ID="THasta" CssClass="fechahora"></asp:TextBox></td>
            <td><asp:DropDownList ID="DCAC" runat="server" DataSourceID="SCAC" CssClass="amc"
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SCAC" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=5 AND (szReservado IS NULL OR szReservado!=-1) AND (extra IS NULL OR extra!=-1) ORDER BY nombre">
                </asp:SqlDataSource></td>
            <td>
                <asp:DropDownList ID="DMarca" runat="server" DataSourceID="SMarca" CssClass="amc"
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Todas)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SMarca" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=6 AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre">
                </asp:SqlDataSource>
            </td>
            <td>
                <asp:DropDownList ID="DEstado" runat="server" DataSourceID="SEstado" CssClass="amc" AppendDataBoundItems="true"
                    DataTextField="nombre" DataValueField="id">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SEstado" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT nombre,id FROM shared 
                            WHERE nReservado=25
                            AND (szReservado NOT LIKE -1 OR szReservado IS NULL) 
                            ORDER BY nombre">
                </asp:SqlDataSource>
            </td>
            <td>
                <asp:Button runat="server" ID="BActualizar" Text="Actualizar" OnClick="BActualizar_Click" />
            </td>
        </tr>
    </table>
    <asp:GridView ID="GResultados" runat="server" CssClass="GridView" AutoGenerateColumns="False" DataSourceID="SResultados" EmptyDataText="No se encontraron solicitudes">
        <PagerStyle CssClass="GridPager"></PagerStyle>
        <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
        <Columns>
            <asp:HyperLinkField DataTextField="ods" Target="_blank" HeaderText="ODS" DataNavigateUrlFields="ods" DataNavigateUrlFormatString="~/Almacen/ods?ods={0}" SortExpression="ods" />
            <asp:BoundField DataField="fecha" HeaderText="Fecha" SortExpression="fecha" ItemStyle-Wrap="false"/>
            <asp:BoundField DataField="nombre" HeaderText="Código" SortExpression="nombre" />
            <asp:TemplateField HeaderText="Descripción" SortExpression="descripcion" ItemStyle-Width="100%">
                <ItemTemplate>
                    <div class="d"><%# Eval("descripcion") %></div>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="tecnico" HeaderText="Tecnico" SortExpression="tecnico" ItemStyle-Wrap="false"/>
        </Columns>
    </asp:GridView>
    <asp:SqlDataSource ID="SResultados" runat="server" 
        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
        SelectCommand="SELECT solicitud_items.ods,solicitud_items.fecha 
            ,items.nombre,items.descripcion,items.codigo,tecnico.nombre AS tecnico
            FROM solicitud_items 
            LEFT JOIN fechas ON (fechas.id=solicitud_items.ods)
            LEFT JOIN empleados ON (empleados.id=solicitud_items.ods)
            LEFT JOIN telefono ON (telefono.id=solicitud_items.ods)
            LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo)
            LEFT JOIN items ON (items.id=solicitud_items.repuesto)
            LEFT JOIN usuarios AS tecnico ON (tecnico.id=solicitud_items.solicitante)
            WHERE 
            solicitud_items.entrega IS NULL AND solicitud_items.removido='0000-00-00 00:00:00'
            AND fechas.reparacion IS NULL
            AND solicitud_items.fecha BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y %H:%i') AND STR_TO_DATE(@hasta, '%d/%m/%Y %H:%i')
            AND (@cac=0 OR @cac=empleados.sucursal)
            AND (@marca=0 OR @marca=modelo.parametro1)
            ORDER BY fecha
        ">
        <SelectParameters>
            <asp:ControlParameter ControlID="TDesde" PropertyName="Text" Name="desde" />
            <asp:ControlParameter ControlID="THasta" PropertyName="Text" Name="hasta" />
            <asp:ControlParameter ControlID="DCAC" PropertyName="SelectedValue" Name="cac" Type="Int32" />
            <asp:ControlParameter ControlID="DMarca" PropertyName="SelectedValue" Name="marca" Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
</asp:Content>