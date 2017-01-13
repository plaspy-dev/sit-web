<%@ Page Title="Busquedas" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="imei.aspx.cs" Inherits="fabricante_imei" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <asp:Panel ID="P1" runat="server" DefaultButton="Buscar">
    <table border="0">
      <tr>
        <td>IMEI</td>
        <td>MIN</td>
        <td>Documento</td>
      </tr>
        <tr>
            <td><asp:TextBox ID="TIMEI" runat="server"></asp:TextBox></td>
            <td><asp:TextBox runat="server" ID="TMIN"></asp:TextBox></td>
            <td><asp:TextBox runat="server" ID="TDocumento"></asp:TextBox></td>
            <td><asp:Button ID="Buscar" CssClass="btn btn-submit" runat="server" onclick="Buscar_Click" Text="Buscar" /></td>
            <td><asp:Label ID="LMensaje" runat="server" ForeColor="Red"></asp:Label></td>
        </tr>
    </table>
    </asp:Panel>
        <asp:GridView ID="GResultados" runat="server" AutoGenerateColumns="False" DataSourceID="SResultados"
            CellPadding="4" ForeColor="#333333" ShowHeader="true" Visible="false" EmptyDataText="No se encontraron resultados">
            <FooterStyle CssClass="GridFooter"></FooterStyle>
            <PagerStyle CssClass="GridPager"></PagerStyle>
            <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
            <HeaderStyle CssClass="GridHeader"></HeaderStyle>
            <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
            <Columns>
                <asp:HyperLinkField HeaderText="ODS" Target="_blank" DataTextField="ODS" DataNavigateUrlFields="ODS" ItemStyle-HorizontalAlign="Right" DataNavigateUrlFormatString="~/Fabricante/ODS?ods={0}"/>
                <asp:HyperLinkField HeaderText="MIN" Target="_blank" DataTextField="MIN" DataNavigateUrlFields="ODS" DataNavigateUrlFormatString="~/Fabricante/ODS?ods={0}"/>
                <asp:HyperLinkField HeaderText="Fecha de Ingreso" Target="_blank" DataTextField="Ingreso" ItemStyle-HorizontalAlign="Right" DataNavigateUrlFields="ODS" DataNavigateUrlFormatString="~/Fabricante/ODS?ods={0}"/>
                <asp:BoundField DataField="Nombredeusuario" HeaderText="Nombre de usuario" SortExpression="Nombredeusuario" />
                <asp:BoundField DataField="Marca" HeaderText="Marca" SortExpression="Marca" />
                <asp:BoundField DataField="Modelo" HeaderText="Modelo" SortExpression="Modelo" />
                <asp:BoundField DataField="Fechadecompra" HeaderText="Fecha de compra" SortExpression="Fechadecompra" DataFormatString="{0:d}" ItemStyle-HorizontalAlign="Right" />
                <asp:BoundField DataField="IMEIingreso" HeaderText="IMEI ingreso" SortExpression="IMEIingreso" />
                <asp:BoundField DataField="falla" HeaderText="Falla (Reportada por usuario)" SortExpression="falla" />
                <asp:BoundField DataField="sintomas" HeaderText="Falla Encontrada por el Técnico" SortExpression="sintomas" />
                <asp:BoundField DataField="Observacionesrs" HeaderText="Observaciones reparación (CENTRO DE PRUEBA SIT)" SortExpression="Observacionesrs" />
                <asp:BoundField DataField="Observacionesrc" HeaderText="Observaciones reparación (Cliente)" SortExpression="Observacionesrc" />
                <asp:BoundField DataField="NuevoIMEI" HeaderText="Nuevo IMEI" SortExpression="NuevoIMEI" />
                <asp:BoundField DataField="reparacion" HeaderText="Reparación" SortExpression="reparacion" DataFormatString="{0:d}" ItemStyle-HorizontalAlign="Right" />
                <asp:BoundField DataField="entrega" HeaderText="Entrega" SortExpression="entrega" DataFormatString="{0:d}" ItemStyle-HorizontalAlign="Right" />
            </Columns>
        </asp:GridView>
        <asp:SqlDataSource ID="SResultados" runat="server" 
            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
            SelectCommand="SELECT 
                telefono.numero AS 'MIN',ods.numero AS ODS,DATE_FORMAT(fechas.ingreso,'%d/%m/%Y') AS Ingreso 

                ,clienteods.nombre AS 'Nombredeusuario'
                ,marca.nombre AS 'Marca'
                ,modelo.nombre AS 'Modelo'
                ,telefono.compra AS 'Fechadecompra'
                ,SUBSTRING_INDEX(telefono.esn,'IMEI:',-1) AS 'IMEIingreso'
                ,GetProblemas(descripcion.problema) AS 'falla'
                ,ods.observacionFinal AS 'Observacionesrs'
                ,ods.observacionUsuario AS 'Observacionesrc'
                ,LEFT(TRIM(SUBSTRING_INDEX(IF( LOCATE('IMEI', descripcion.PropiedadesEx)=0, '', descripcion.PropiedadesEx),'IMEI:', -1)), 15) AS 'NuevoIMEI'
                ,fechas.reparacion AS 'reparacion'
                ,DATE_FORMAT(fechas.salidafinal, '%d/%m/%Y') AS 'entrega'
                ,(SELECT GROUP_CONCAT(DISTINCT shared.descripcion) FROM partes LEFT JOIN shared ON (shared.id=partes.csintoma) WHERE partes.ods=ods.numero) AS sintomas
            
                FROM telefono 
                LEFT JOIN clienteods ON (clienteods.ods=telefono.id)
                LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo)
                LEFT JOIN ods ON (telefono.id=ods.numero) 
                LEFT JOIN descripcion ON (descripcion.id=ods.numero) 
                LEFT JOIN fechas ON (fechas.id=ods.numero) 
                LEFT JOIN shared AS marca ON (marca.id=modelo.parametro1)
                WHERE 
                (@imei='-1' OR telefono.esn=CONCAT('IMEI:',@imei)) 
                AND (@min='-1' OR telefono.numero=@min)
                AND (@documento='-1' OR telefono.id IN (SELECT clienteods.ods FROM clienteods WHERE clienteods.documento=@documento))
                AND ('@marca'=0 OR modelo.parametro1 IN (@marca))
                ORDER BY fechas.ingreso ASC">
            <SelectParameters>
                <asp:ControlParameter ControlID="TIMEI" Name="imei" PropertyName="Text" DefaultValue="-1" />
                <asp:ControlParameter ControlID="TMIN" Name="min" PropertyName="Text" DefaultValue="-1" />
                <asp:ControlParameter ControlID="TDocumento" Name="documento" PropertyName="Text" DefaultValue="-1" />
            </SelectParameters>
        </asp:SqlDataSource>
</asp:Content>

