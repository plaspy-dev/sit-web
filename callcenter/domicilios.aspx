<%@ Page Title="Domicilios" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="domicilios.aspx.cs" Inherits="callcenter_domicilios" %>
<%@ Register src="domicilio.ascx" tagname="domicilio" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<link rel="Stylesheet" type="text/css" href="<%=SITVersion.JSPath("fullcalendar/fullcalendar.css")%>" />
<link rel="Stylesheet" type="text/css" href="<%=SITVersion.JSPath("fullcalendar/fullcalendar.print.css")%>" media="print" />
<script type="text/javascript" src="<%=SITVersion.JSPath("fullcalendar/fullcalendar.min.js")%>"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<asp:Panel runat="server" ID="PBuscar" DefaultButton="BBuscar">
<table>
        <tr>
            <td>Desde</td>
            <td>Hasta</td>
            <td>Estado</td>
            <td>Ciudad</td>
            <td>CAC</td>
            <td>Mensajero</td>
            <td></td>
        </tr>
        <tr>
            <td>
                <asp:TextBox ID="TDesde" runat="server" CssClass="fechahora"></asp:TextBox>
                <asp:RequiredFieldValidator ControlToValidate="TDesde" ErrorMessage="Por favor ingrese una fecha desde." ID="RequiredFieldValidator4" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ControlToValidate="TDesde" ErrorMessage="Por favor ingrese una fecha valida" Display="Dynamic" SetFocusOnError="true" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((19|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((19|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((19|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)))) (0[0-9]|1\d|2[0-3]):([0-5]\d)$" runat="server" >*</asp:RegularExpressionValidator>
            </td>
            <td>
                <asp:TextBox ID="THasta" runat="server" CssClass="fechahora"></asp:TextBox>
                <asp:RequiredFieldValidator ControlToValidate="THasta" ErrorMessage="Por favor ingrese una fecha hasta." ID="RequiredFieldValidator1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" ControlToValidate="THasta" ErrorMessage="Por favor ingrese una fecha valida" Display="Dynamic" SetFocusOnError="true" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((19|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((19|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((19|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)))) (0[0-9]|1\d|2[0-3]):([0-5]\d)$" runat="server" >*</asp:RegularExpressionValidator>
            </td>
            <td>
                <asp:DropDownList runat="server" ID="DEstado">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                    <asp:ListItem Text="Entregado" Value="1"></asp:ListItem>
                    <asp:ListItem Text="Sin entregar" Value="2"></asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                <asp:DropDownList ID="DCiudad" runat="server" DataSourceID="SCiudad" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Todas)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SCiudad" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT ciudad.id,ciudad.nombre FROM shared 
                        LEFT JOIN shared AS ciudad ON (ciudad.nReservado=1 AND ciudad.nombre=shared.descripcion)
                        WHERE shared.nReservado=5 
                        AND shared.szReservado IS NOT NULL AND shared.szReservado!='-1'
                        GROUP BY ciudad.id
                        ORDER BY ciudad.nombre;">
                </asp:SqlDataSource>
            </td>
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
            <td>
                <asp:DropDownList ID="DMensajero" runat="server" DataSourceID="SMensajero" AppendDataBoundItems="true"
                    DataTextField="nombre" DataValueField="id">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SMensajero" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=10002 AND szReservado IS NULL ORDER BY nombre">
                </asp:SqlDataSource>
            </td>
            <td>
                <asp:Button ID="BBuscar" runat="server" Text="Buscar" onclick="BBuscar_Click" />
            </td>
        </tr>
</table>
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
    <asp:GridView ID="GResultados" runat="server" DataSourceID="SResultados" Visible="false"
        AutoGenerateColumns="False" EmptyDataText="No se encontraron ODS" 
        AllowPaging="true" PageSize="50"
        AllowSorting="True" DataKeyNames="id" 
        onrowcommand="GResultados_RowCommand">
        <RowStyle CssClass="GridRow"></RowStyle>
        <FooterStyle CssClass="GridFooter"></FooterStyle>
        <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
        <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
        <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
        <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
        <Columns>
            <asp:HyperLinkField DataNavigateUrlFormatString="~/callcenter/contacto.aspx?ods={0}" DataNavigateUrlFields="numero" DataTextField="numero" HeaderText="ODS" ItemStyle-HorizontalAlign="Right" Target="_blank" />
            <asp:TemplateField HeaderText="Domicilio" SortExpression="fecha" ItemStyle-HorizontalAlign="Right" ItemStyle-Wrap="false">
                <ItemTemplate>
                    <asp:LinkButton runat="server" CommandName="domicilio" CommandArgument='<%# Eval("id") %>' Text='<%# Eval("fecha") %>'></asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField HeaderText="Contactado por" DataField="nombre" SortExpression="nombre" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Persona contactada" DataField="contato" SortExpression="contato" />
            <asp:BoundField HeaderText="Observaciones" DataField="observaciones" SortExpression="observaciones" />
            <asp:BoundField HeaderText="CAC" DataField="cac" SortExpression="cac" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Ciudad" DataField="ciudad" SortExpression="ciudad" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Barrio" DataField="barrio" SortExpression="barrio" />
            <asp:BoundField HeaderText="Dirección" DataField="direccion" SortExpression="direccion" />
            <asp:BoundField HeaderText="Referencia" DataField="referencia" SortExpression="referencia" />
            <asp:BoundField HeaderText="Transferencia" DataField="transferencia" SortExpression="transferencia" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Observaciones domicilio" DataField="obs" SortExpression="obs" />
            <asp:BoundField HeaderText="Mensajero" DataField="mensajero" SortExpression="mensajero" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Entrega" DataField="salidaFinal" SortExpression="salidaFinal" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Contactos realizados" DataField="total" SortExpression="total" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
        </Columns>
    </asp:GridView>
    <div style="text-align: right;">
        <asp:Label ID="LTotal" runat="server" Text=""></asp:Label>
    </div>
    <uc1:domicilio ID="UCDomicilio" runat="server" />
    </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SResultados" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT seguimiento_telefonico.id,seguimiento_telefonico.ods AS numero
                        ,seguimiento_domicilio.fecha
                        ,contactadopor.nombre
                        ,seguimiento_domicilio.contato
                        ,seguimiento_telefonico.observaciones
                        ,cac.nombre AS cac
                        ,ciudad.nombre AS ciudad
                        ,mensajero.nombre AS mensajero
                        ,fechas.salidaFinal
                        ,COUNT(s.id) AS total
                        ,seguimiento_domicilio.barrio
                        ,seguimiento_domicilio.direccion
                        ,seguimiento_domicilio.observaciones AS obs
                        ,seguimiento_domicilio.referencia
                        ,transferencia.nombre AS transferencia
                        FROM seguimiento_domicilio
                        LEFT JOIN seguimiento_telefonico ON (seguimiento_domicilio.seguimiento=seguimiento_telefonico.id)
                        LEFT JOIN usuarios AS contactadopor ON (contactadopor.id=seguimiento_telefonico.contactadopor)
                        LEFT JOIN empleados ON (empleados.id=seguimiento_telefonico.ods)
                        LEFT JOIN fechas ON (fechas.id=seguimiento_telefonico.ods)
                        LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)
                        LEFT JOIN shared AS ciudad ON (ciudad.id=seguimiento_domicilio.ciudad)
                        LEFT JOIN shared AS transferencia ON (transferencia.id=seguimiento_domicilio.transferencia)
                        LEFT JOIN seguimiento_telefonico AS s ON (s.ods=seguimiento_telefonico.ods)
                        LEFT JOIN shared AS mensajero ON (seguimiento_domicilio.mensajero=mensajero.id)
                        WHERE 
                        seguimiento_domicilio.fecha BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y %H:%i') AND STR_TO_DATE(@hasta, '%d/%m/%Y %H:%i')
                        AND (@mensajero=0 OR @mensajero=seguimiento_domicilio.mensajero)
                        AND (@ciudad=0 OR @ciudad=seguimiento_domicilio.ciudad)
                        AND (@cac=0 OR @cac=empleados.sucursal)
                        AND (@estado=0 OR (@estado=1 AND fechas.salidaFinal IS NOT NULL) OR (@estado=2 AND fechas.salidafinal IS NULL))
                        GROUP BY seguimiento_domicilio.seguimiento
                        ORDER BY fecha;">
                 <SelectParameters>
                    <asp:ControlParameter ControlID="TDesde" Name="desde" PropertyName="Text" />
                    <asp:ControlParameter ControlID="THasta" Name="hasta" PropertyName="Text" />
                    <asp:ControlParameter ControlID="DCAC" Name="cac" PropertyName="SelectedValue" />
                    <asp:ControlParameter ControlID="DCiudad" Name="ciudad" PropertyName="SelectedValue" />
                    <asp:ControlParameter ControlID="DMensajero" Name="mensajero" PropertyName="SelectedValue" />
                    <asp:ControlParameter ControlID="DEstado" Name="estado" PropertyName="SelectedValue" />
                 </SelectParameters>
    </asp:SqlDataSource>
</asp:Panel>
</asp:Content>

