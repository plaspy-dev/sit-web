<%@ Page Title="Samsung" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="samsung.aspx.cs" Inherits="claims_samsung" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<asp:Panel runat="server" ID="PBuscar" DefaultButton="BBuscar">
    <table>
        <tr>
            <td>CAC</td>
            <td><asp:Label runat="server" ID="LEstado">Estado final</asp:Label></td>
            <td></td>
        </tr>
        <tr>
            <td>
               <asp:DropDownList ID="DCAC" runat="server" DataSourceID="SCAC" AppendDataBoundItems="true"
                    DataTextField="nombre" DataValueField="id">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SCAC" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=5 AND szReservado IS NOT NULL AND szReservado!=-1 AND (extra IS NULL OR extra!=-1) ORDER BY nombre">
                </asp:SqlDataSource> 
            </td>
            <td><asp:DropDownList ID="DEstado" runat="server" DataSourceID="SEstado" AppendDataBoundItems="true"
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
                <asp:Button ID="BBuscar" runat="server" Text="Actualizar" onclick="BBuscar_Click" />
            </td>
        </tr>
    </table>

    <asp:GridView ID="GResultados" runat="server" DataSourceID="SResultados" 
        AutoGenerateColumns="False" EmptyDataText="No se encontraron ODS" AllowPaging="true"
        PageSize="50" DataKeyNames="numero">
        <RowStyle CssClass="GridRow"></RowStyle>
        <FooterStyle CssClass="GridFooter"></FooterStyle>
        <PagerStyle CssClass="GridPager"></PagerStyle>
        <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
        <HeaderStyle CssClass="GridHeader"></HeaderStyle>
        <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
        <Columns>
            <asp:HyperLinkField DataNavigateUrlFormatString="~/Claims/Resultado?ods={0}" DataNavigateUrlFields="numero" DataTextField="numero" HeaderText="ODS" ItemStyle-HorizontalAlign="Right" />
            <asp:BoundField HeaderText="Ingreso" DataField="ingreso" SortExpression="ingreso" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
            <asp:BoundField HeaderText="CAC" DataField="cac" SortExpression="cac" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Estado final" DataField="estadofinal" SortExpression="estadofinal" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Estado intermedio" DataField="estadointermedio" SortExpression="estadointermedio" ItemStyle-Wrap="false" />
        </Columns>
    </asp:GridView>
    <div style="text-align: right;">
        <asp:Label ID="LTotal" runat="server" Text=""></asp:Label>
    </div>
    <asp:SqlDataSource ID="SResultados" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT 
                    ods.numero
                    ,fechas.ingreso
                    ,cac.nombre AS cac
                    ,EstadoIntermedio.nombre AS estadointermedio
                    ,estadofinal.nombre AS estadofinal
                    FROM ods
                    LEFT JOIN fechas ON (fechas.id=ods.numero)            
                    LEFT JOIN claim_cobro ON (claim_cobro.ods=ods.numero)
                    LEFT JOIN empleados ON (empleados.id=fechas.id)
					LEFT JOIN descripcion ON (descripcion.id=fechas.id)
					LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)
                    LEFT JOIN shared AS estadofinal ON (estadofinal.id=SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1))
                    LEFT JOIN shared AS EstadoIntermedio ON (EstadoIntermedio.id=descripcion.estado)
                    WHERE 
                    ods.samsungTicket IS NOT NULL 
                    AND fechas.reparacion IS NOT NULL
                    AND claim_cobro.ods IS NULL
                    AND (@cac=0 OR @cac=empleados.sucursal)
                    AND (@estado=0 OR EstadoIntermedio.id=@estado OR estadofinal.id=@estado)
                    ORDER BY ingreso 
                    ">
                 <SelectParameters>
                    <asp:ControlParameter ControlID="DCAC" Name="cac" PropertyName="SelectedValue" />
                    <asp:ControlParameter ControlID="DEstado" Name="estado" PropertyName="SelectedValue" />
                 </SelectParameters>
    </asp:SqlDataSource>
</asp:Panel>
</asp:Content>

