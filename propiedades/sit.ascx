<%@ Control Language="C#" AutoEventWireup="true" CodeFile="sit.ascx.cs" Inherits="propiedades_sit" %>
<asp:UpdatePanel runat="server" ID="UM" UpdateMode="Conditional">
    <ContentTemplate>
            <asp:Image runat="server" ID="IL" ImageUrl="~/img/ajax-loader.gif" />
            <asp:Button runat="server" ID="BUpdate" Text="U" OnClick="BUpdate_Clicked" CssClass="hide" CausesValidation="false" />
            <asp:DetailsView ID="DResumen" runat="server" DataSourceID="SResumen" AutoGenerateRows="false" Width="100%" Visible="false">
                <RowStyle CssClass="GridRow" Wrap="false" Font-Size="11px"></RowStyle>
                <AlternatingRowStyle CssClass="GridAltRow" Wrap="false" Font-Size="11px"></AlternatingRowStyle>
                <Fields>
                    <asp:BoundField HeaderText="ODS" DataField="ODS" />
                    <asp:BoundField HeaderText="CAC" DataField="CAC" />
                    <asp:BoundField HeaderText="Usuario" DataField="Usuario" />
                    <asp:BoundField HeaderText="Modelo" DataField="Modelo" />
                    <asp:BoundField HeaderText="IMEI" DataField="IMEI" />
                    <asp:BoundField HeaderText="Digitador Ingreso" DataField="dingreso" />
                    <asp:BoundField HeaderText="Digitador reparación" DataField="dreparacion" />
                    <asp:BoundField HeaderText="Digitador envío" DataField="denvio" />
                    <asp:BoundField HeaderText="Fecha digitación" DataField="fdigitacion" />
                    <asp:BoundField HeaderText="Última modificación" DataField="lastAccess" />
                    <asp:BoundField HeaderText="Claim" DataField="claim" />
                </Fields>
            </asp:DetailsView>
            <asp:SqlDataSource ID="SResumen" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT ods.numero AS ODS,cac.nombre AS CAC,clienteods.nombre AS Usuario,telefonomodelo.nombre AS Modelo,telefono.esn AS IMEI,digitador.nombre AS dingreso
                            ,digitadorrep.nombre AS dreparacion,digitadorenvio.nombre AS denvio,fechas.digitacion AS fdigitacion,fechas.lastAccess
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
                <asp:PlaceHolder runat="server" ID="PModificaciones" Visible="false">
                <tr>
                    <td class="GridHeader">Modificaciones</td>
                </tr>
                <tr>
                    <td>
                        <asp:GridView ID="GModificaciones" runat="server" DataSourceID="SModificaciones" EmptyDataText="No se encontraron modificaciones" ShowHeader="false" Width="100%" AutoGenerateColumns="false" OnRowCreated="GModificaciones_RowCreated">
                            <RowStyle CssClass="GridRow" Font-Size="10px"></RowStyle>
                            <AlternatingRowStyle CssClass="GridAltRow" Font-Size="10px"></AlternatingRowStyle>
                            <Columns>
                                <asp:TemplateField ItemStyle-Wrap="false" ItemStyle-Width="100%">
                                    <ItemTemplate>
                                        <asp:HyperLink runat="server" ID="H" Text='<%# Eval("nombre") %>' Target="_blank" 
                                            NavigateUrl='<%# Eval("url")==DBNull.Value ? null : string.Format("~/ODS/{0}?ods={1}&modid={2}", Eval("url"), Eval("ods"), Eval("id")) %>'></asp:HyperLink>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="fecha" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
                            </Columns>
                        </asp:GridView>
                        <asp:SqlDataSource ID="SModificaciones" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                            SelectCommand="SELECT CONCAT(usuarios.nombre,' (', IF(digitacion.tipo=1,'I',IF(digitacion.tipo=2,'R','E')) ,')') AS nombre
                                ,digitacion.fecha
                                ,digitacion.ods
                                ,digitacion.id
                                ,CASE WHEN contenido IS NULL THEN NULL WHEN tipo=1 THEN 'Ingreso' WHEN tipo=2 THEN 'Reparacion' WHEN tipo=3 THEN 'Envio' END AS url 
                                FROM digitacion
                                LEFT JOIN usuarios ON (usuarios.id=digitacion.digitadori) 
                                WHERE digitacion.ods=@ods 
                                ORDER BY fecha DESC">
                                <SelectParameters>
                                    <asp:Parameter Name="ods" />
                                </SelectParameters>
                        </asp:SqlDataSource>
                    </td>
                </tr>
                </asp:PlaceHolder>
                <asp:PlaceHolder runat="server" ID="PImpresiones" Visible="false">
                <tr>
                    <td class="GridHeader">Impresiones</td>
                </tr>
                <tr>
                    <td>
                        <asp:GridView ID="GImpresiones" runat="server" DataSourceID="SImpresiones" EmptyDataText="No se encontraron impresiones" ShowHeader="false" Width="100%" AutoGenerateColumns="false">
                            <RowStyle CssClass="GridRow" Font-Size="10px"></RowStyle>
                            <AlternatingRowStyle CssClass="GridAltRow" Font-Size="10px"></AlternatingRowStyle>
                            <Columns>
                                <asp:BoundField DataField="nombre" ItemStyle-Wrap="false" ItemStyle-Width="100%" />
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
                <asp:PlaceHolder runat="server" ID="PCorrecciones" Visible="false">
                <tr>
                    <td class="GridHeader">Correcciones</td>
                </tr>
                <tr>
                    <td>
                        <asp:GridView ID="GCorrecciones" runat="server" DataSourceID="SCorrecciones" EmptyDataText="No se encontraron correcciones" ShowHeader="false" Width="100%" AutoGenerateColumns="false">
                            <RowStyle CssClass="GridRow" Font-Size="10px"></RowStyle>
                            <AlternatingRowStyle CssClass="GridAltRow" Font-Size="10px"></AlternatingRowStyle>
                            <Columns>
                                <asp:BoundField DataField="nombre" ItemStyle-Wrap="false" ItemStyle-Width="100%" />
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
                <asp:PlaceHolder runat="server" ID="PActualizaciones" Visible="false">
                    <tr>
                        <td class="GridHeader">Actualizaciones</td>
                    </tr>
                    <tr>
                        <td>
                            <asp:GridView ID="GActualizaciones" runat="server" DataSourceID="SActualizaciones" EmptyDataText="No se encontraron actualizaciones" ShowHeader="false" Width="100%" AutoGenerateColumns="false" OnRowDataBound="GActualizaciones_RowDataBound">
                                <RowStyle CssClass="GridRow" Font-Size="10px"></RowStyle>
                                <AlternatingRowStyle CssClass="GridAltRow" Font-Size="10px"></AlternatingRowStyle>
                                <Columns>
                                    <asp:TemplateField ItemStyle-Wrap="false" ItemStyle-Width="100%">
                                        <ItemTemplate>
                                            <asp:HyperLink runat="server" Target="_blank" ID="H" NavigateUrl='<%# Eval("id", "~/WebServices/Resultado/{0}") %>'></asp:HyperLink>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="fecha" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
                                </Columns>
                            </asp:GridView>
                            <asp:SqlDataSource ID="SActualizaciones" runat="server" 
                                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                SelectCommand="SELECT 
                                                id,tipo,creacion AS fecha,nResultado
                                                FROM webservices_bus
                                                WHERE ods=@ods ORDER BY fecha DESC;">
                                    <SelectParameters>
                                        <asp:Parameter Name="ods" />
                                    </SelectParameters>
                            </asp:SqlDataSource>
                        </td>
                    </tr>
                </asp:PlaceHolder>
            </table>
    </ContentTemplate>
</asp:UpdatePanel>