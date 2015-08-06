<%@ Page Title="Correcciones" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="correcciones.aspx.cs" Inherits="sit_correcciones" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <table>
        <tr>
            <td>Desde</td>
            <td>Hasta</td>
            <td>Digitador</td>
            <td>Estado</td>
            <td></td>
        </tr>
        <tr>
            <td><asp:TextBox runat="server" ID="TDesde" CssClass="fechahora"></asp:TextBox></td>
            <td><asp:TextBox runat="server" ID="THasta" CssClass="fechahora"></asp:TextBox></td>
            <td><asp:DropDownList ID="DDigitador" runat="server" DataSourceID="SDigitador" CssClass="amc"
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SDigitador" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT nombre,id FROM usuarios WHERE (grupo=2 OR grupo=3) AND estado IS NULL ORDER BY nombre;">
                </asp:SqlDataSource></td>
            <td><asp:DropDownList runat="server" ID="DEstado">
                    <asp:ListItem Text="(Todos)" Value="-1"></asp:ListItem>    
                    <asp:ListItem Text="(Ninguno)" Value="0"></asp:ListItem>
                    <asp:ListItem Text="Aceptada" Value="1"></asp:ListItem>
                    <asp:ListItem Text="Rechazada" Value="2"></asp:ListItem>
                </asp:DropDownList></td>
            <td>
                <asp:Button runat="server" ID="BActualizar" Text="Actualizar" OnClick="BActualizar_Click" />
            </td>
        </tr>
    </table>
    <asp:GridView ID="GResultados" runat="server" AutoGenerateColumns="False" DataSourceID="SResultados" EmptyDataText="No se encontraron correcciones" Width="100%">
                <RowStyle CssClass="GridRow"></RowStyle>
                <FooterStyle CssClass="GridFooter"></FooterStyle>
                <PagerStyle CssClass="GridPager"></PagerStyle>
                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                <Columns>
                    <asp:TemplateField HeaderText="Fecha" SortExpression="creacion" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:HyperLink runat="server" ID="F" NavigateUrl='<%# string.Format("~/ODS/{0}?ods={1}&corId={2}", Eval("seccionId").ToString()=="3" ? "Envio" : (Eval("seccionId").ToString()=="2" ? "Reparacion" : "Ingreso"), Eval("ods"), Eval("id")) %>' Text='<%# Eval("creacion") %>'></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="ODS" SortExpression="ods" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:HyperLink runat="server" ID="O" NavigateUrl='<%# string.Format("~/ODS/{0}?ods={1}&corId={2}", Eval("seccionId").ToString()=="3" ? "Envio" : (Eval("seccionId").ToString()=="2" ? "Reparacion" : "Ingreso"), Eval("ods"), Eval("id")) %>' Text='<%# Eval("ods") %>'></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Digitador" DataField="usuario" SortExpression="usuario" ItemStyle-Wrap="false" />
                    <asp:BoundField HeaderText="Comentarios" DataField="comentarios" SortExpression="comentarios" ItemStyle-Width="50%" />
                    <asp:BoundField HeaderText="Estado" DataField="estado" SortExpression="estado" ItemStyle-Wrap="false" />
                    <asp:BoundField HeaderText="Respuesta" DataField="respuesta" SortExpression="respuesta" ItemStyle-Width="50%" />
                    <asp:BoundField HeaderText="Fecha Respuesta" DataField="modificacion" SortExpression="modificacion" ItemStyle-Wrap="false" />
                </Columns>
            </asp:GridView>
                <asp:SqlDataSource ID="SResultados" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT 
                        solicitud_correccion.id,solicitud_correccion.ods,usuarios.nombre AS usuario
                        ,CASE solicitud_correccion.seccion WHEN 3 THEN 'Envío' WHEN 2 THEN 'Reparación' ELSE 'Ingreso' END AS seccion
                        ,solicitud_correccion.comentarios,solicitud_correccion.respuesta,solicitud_correccion.creacion
                        ,CASE solicitud_correccion.estado WHEN 1 THEN 'Aceptada' WHEN 2 THEN 'Rechazada' END AS estado
                        ,solicitud_correccion.seccion AS seccionId
                        ,solicitud_correccion.modificacion
                        FROM solicitud_correccion
                        LEFT JOIN usuarios ON (usuarios.id=solicitud_correccion.usuario)
                        WHERE solicitud_correccion.creacion BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y %H:%i') AND STR_TO_DATE(@hasta, '%d/%m/%Y %H:%i')
                        AND (@digitador=0 OR @digitador=solicitud_correccion.usuario)
                        AND (@estado=-1
                                OR (@estado=0 AND solicitud_correccion.estado IS NULL)
                                OR (@estado>0 AND solicitud_correccion.estado=@estado)
                        )
                        ORDER BY solicitud_correccion.id
                    ">
                    <SelectParameters>
                        <asp:ControlParameter ControlID="TDesde" Name="desde" PropertyName="Text" />
                        <asp:ControlParameter ControlID="THasta" Name="hasta" PropertyName="Text" />
                        <asp:ControlParameter ControlID="DDigitador" Name="digitador" PropertyName="SelectedValue" />
                        <asp:ControlParameter ControlID="DEstado" Name="estado" PropertyName="SelectedValue" />
                    </SelectParameters>
                </asp:SqlDataSource>
</asp:Content>

