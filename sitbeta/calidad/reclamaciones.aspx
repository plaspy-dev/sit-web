<%@ Page Title="Reclamaciones" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="reclamaciones.aspx.cs" Inherits="calidad_reclamaciones" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <asp:Panel runat="server" ID="P" DefaultButton="BActualizar">
    <table class="table table-condensed">
        <tr>
            <td class="px">CAC</td>
            <td class="px nw">Estado</td>
            <td></td>
        </tr>
        <tr>
            <td><asp:DropDownList ID="DCAC" runat="server" DataSourceID="SCAC" AppendDataBoundItems="true"
                    DataTextField="nombre" DataValueField="id">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SCAC" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=5 AND szReservado IS NOT NULL AND szReservado!=-1 AND (extra IS NULL OR extra!=-1) ORDER BY nombre">
                </asp:SqlDataSource></td>
            <td>
                <asp:DropDownList ID="DEstado" runat="server" DataSourceID="SEstado" AppendDataBoundItems="true"
                    DataTextField="nombre" DataValueField="id">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SEstado" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id AS id, nombre FROM shared WHERE nReservado IN (14,25) AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre">
                </asp:SqlDataSource>
            </td>
            <td>
                <asp:Button runat="server" ID="BActualizar" Text="Actualizar" CssClass="btn btn-submit" OnClick="BActualizar_Click" />
            </td>
        </tr>
    </table>
    </asp:Panel>
    <asp:GridView ID="GResultados" runat="server" AutoGenerateColumns="False" 
        DataSourceID="SResultados" EmptyDataText="No se encontraron resultados"
        CssClass="table table-condensed table-bordered table-hover table-striped"
        >
        <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
        <Columns>
            <asp:HyperLinkField DataTextField="id" HeaderText="ODS" SortExpression="id" DataNavigateUrlFormatString="~/Calidad/Reclamacion?ods={0}" DataNavigateUrlFields="id" ItemStyle-CssClass="r" />
            <asp:BoundField DataField="ingreso" HeaderText="Ingreso" SortExpression="ingreso" ItemStyle-CssClass="nw r" />
            <asp:BoundField DataField="cac" HeaderText="CAC" SortExpression="cac" />
            <asp:BoundField DataField="elaboracion" HeaderText="Revisión" SortExpression="elaboracion" ItemStyle-CssClass="nw r" DataFormatString="{0:d}" />
            <asp:BoundField DataField="reparacion" HeaderText="Reparación" SortExpression="reparacion" ItemStyle-CssClass="nw r" />
            <asp:BoundField DataField="estado" HeaderText="Estado Intermedio" SortExpression="estado" />
            <asp:BoundField DataField="estadofinal" HeaderText="Estado Final" SortExpression="estadofinal" />
            <asp:BoundField DataField="ureclamacion" HeaderText="Última reclamación" SortExpression="ureclamacion" ItemStyle-CssClass="nw r" />
        </Columns>
    </asp:GridView>
        <asp:SqlDataSource ID="SResultados" runat="server" 
            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
            SelectCommand="SELECT fechas.id,fechas.ingreso,cac.nombre AS cac,fechas.reparacion,fechas.elaboracion
            ,(SELECT revision_reclamacion.fecha FROM revision_reclamacion WHERE revision_reclamacion.ods=fechas.id ORDER BY revision_reclamacion.fecha DESC LIMIT 1) AS ureclamacion
            ,estado.nombre AS estado, estadofinal.nombre AS estadofinal
            FROM empleados 
            LEFT JOIN descripcion ON (descripcion.id=empleados.id)
            LEFT JOIN fechas ON (fechas.id=empleados.id)
            LEFT JOIN revision_reclamacion ON (revision_reclamacion.ods=empleados.id AND revision_reclamacion.estado IS NOT NULL)
            LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)
            LEFT JOIN shared AS estado ON (estado.id=descripcion.estado)
            LEFT JOIN shared AS estadofinal ON (estadofinal.id=descripcion.propiedadesEx)
            WHERE 
            fechas.ingreso>'2016-11-20 00:00:00'
            AND fechas.salidaFinal IS NULL 
            AND revision_reclamacion.estado IS NULL
            AND (@cac=0 OR @cac=empleados.sucursal)
            AND (@estado=0 OR @estado=descripcion.estado OR @estado=descripcion.propiedadesEx)
            AND (descripcion.estado IS NOT NULL OR descripcion.propiedadesEx IS NOT NULL)
            AND NOT EXISTS (SELECT 1 FROM movimiento WHERE movimiento.id=fechas.id AND movimiento.enviof IS NULL)
            ORDER BY ureclamacion,
            IFNULL(fechas.reparacion,fechas.elaboracion)
            LIMIT 50">
            <SelectParameters>
                <asp:ControlParameter ControlID="DCAC" Name="cac" PropertyName="SelectedValue" /> 
                <asp:ControlParameter ControlID="DEstado" Name="estado" PropertyName="SelectedValue" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
</asp:Content>

