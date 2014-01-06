<%@ Control Language="C#" AutoEventWireup="true" CodeFile="sit.ascx.cs" Inherits="propiedades_sit" %>
<asp:DetailsView ID="DResumen" runat="server" DataSourceID="SResumen" AutoGenerateRows="true" Width="100%">
    <RowStyle CssClass="GridRow" Font-Size="11px"></RowStyle>
    <AlternatingRowStyle CssClass="GridAltRow" Font-Size="11px"></AlternatingRowStyle>
</asp:DetailsView>
<asp:SqlDataSource ID="SResumen" runat="server" 
    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
    SelectCommand="SELECT ods.numero AS ODS,cac.nombre AS CAC,clienteods.nombre AS Usuario,telefonomodelo.nombre AS Modelo,telefono.esn AS IMEI,digitador.nombre AS 'Digitador Ingreso'
                ,digitadorrep.nombre AS 'Digitador Reparación',digitadorenvio.nombre AS 'Digitador envío',fechas.digitacion AS 'Fecha digitación',fechas.lastAccess AS 'Última modificación'
                ,SUBSTRING_INDEX(ods.claim,'?', -1) AS claim
                FROM ods 
                LEFT JOIN empleados ON (empleados.id=ods.numero) 
                LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal) 
                LEFT JOIN clienteods ON (clienteods.ods=ods.numero) 
                LEFT JOIN telefono ON (telefono.id=ods.numero) 
                LEFT JOIN shared AS telefonomodelo ON (telefonomodelo.id=telefono.modelo) 
                LEFT JOIN  usuarios AS digitador ON (digitador.id=empleados.digitador) 
                LEFT JOIN  usuarios AS digitadorrep ON (digitadorrep.id=empleados.digitadorf) 
                LEFT JOIN  usuarios AS digitadorenvio ON (digitadorenvio.id=empleados.digitadorEnvio) 
                LEFT JOIN fechas ON (fechas.id=ods.numero)
                WHERE ods.numero=@ods">
                <SelectParameters>
                    <asp:Parameter Name="ods" />
                </SelectParameters>
</asp:SqlDataSource>
<table cellpadding=0 cellspacing=0 width="100%">
    <asp:PlaceHolder runat="server" ID="PModificaciones">
    <tr>
        <td class="GridHeader">Modificaciones</td>
    </tr>
    <tr>
        <td>
            <asp:GridView ID="GModificaciones" runat="server" DataSourceID="SModificaciones" EmptyDataText="No se encontraron modificaciones" ShowHeader="false" Width="100%" AutoGenerateColumns="false">
                <RowStyle CssClass="GridRow" Font-Size="10px"></RowStyle>
                <AlternatingRowStyle CssClass="GridAltRow" Font-Size="10px"></AlternatingRowStyle>
                <Columns>
                    <asp:BoundField DataField="nombre" ItemStyle-Width="100%" />
                    <asp:BoundField DataField="fecha" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
                </Columns>
            </asp:GridView>
            <asp:SqlDataSource ID="SModificaciones" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT CONCAT(usuarios.nombre,' (', IF(digitacion.tipo=1,'I',IF(digitacion.tipo=2,'R','E')) ,')') AS nombre,digitacion.fecha FROM digitacion LEFT JOIN usuarios ON (usuarios.id=digitacion.digitadori) WHERE digitacion.ods=@ods ORDER BY fecha DESC">
                    <SelectParameters>
                        <asp:Parameter Name="ods" />
                    </SelectParameters>
            </asp:SqlDataSource>
        </td>
    </tr>
    </asp:PlaceHolder>
    <asp:PlaceHolder runat="server" ID="PImpresiones">
    <tr>
        <td class="GridHeader">Impresiones</td>
    </tr>
    <tr>
        <td>
            <asp:GridView ID="GImpresiones" runat="server" DataSourceID="SImpresiones" EmptyDataText="No se encontraron impresiones" ShowHeader="false" Width="100%" AutoGenerateColumns="false">
                <RowStyle CssClass="GridRow" Font-Size="10px"></RowStyle>
                <AlternatingRowStyle CssClass="GridAltRow" Font-Size="10px"></AlternatingRowStyle>
                <Columns>
                    <asp:BoundField DataField="nombre" ItemStyle-Width="100%" />
                    <asp:BoundField DataField="fecha" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
                </Columns>
            </asp:GridView>
            <asp:SqlDataSource ID="SImpresiones" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT usuarios.nombre,impresion.fecha FROM impresion LEFT JOIN usuarios ON (usuarios.id=impresion.usuario) WHERE impresion.ods=@ods ORDER BY fecha DESC">
                    <SelectParameters>
                        <asp:Parameter Name="ods" />
                    </SelectParameters>
            </asp:SqlDataSource>
        </td>
    </tr>
    </asp:PlaceHolder>
    <asp:PlaceHolder runat="server" ID="PCorrecciones">
    <tr>
        <td class="GridHeader">Correcciones</td>
    </tr>
    <tr>
        <td>
            <asp:GridView ID="GCorrecciones" runat="server" DataSourceID="SCorrecciones" EmptyDataText="No se encontraron correcciones" ShowHeader="false" Width="100%" AutoGenerateColumns="false">
                <RowStyle CssClass="GridRow" Font-Size="10px"></RowStyle>
                <AlternatingRowStyle CssClass="GridAltRow" Font-Size="10px"></AlternatingRowStyle>
                <Columns>
                    <asp:BoundField DataField="nombre" ItemStyle-Width="100%" />
                    <asp:BoundField DataField="fecha" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
                </Columns>
            </asp:GridView>
            <asp:SqlDataSource ID="SCorrecciones" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT CONCAT(usuarios.nombre, ' (',tipo.nombre, ')') AS nombre,correccion.fecha FROM correccion LEFT JOIN usuarios ON (usuarios.id=correccion.digitador) LEFT JOIN shared AS tipo ON (tipo.id=correccion.tipo) WHERE correccion.ods=@ods ORDER BY fecha DESC;">
                    <SelectParameters>
                        <asp:Parameter Name="ods" />
                    </SelectParameters>
            </asp:SqlDataSource>
        </td>
    </tr>
    </asp:PlaceHolder>
</table>