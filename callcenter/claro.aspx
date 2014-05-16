<%@ Page Title="Claro" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="claro.aspx.cs" Inherits="callcenter_claro" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<asp:Panel runat="server" ID="PBuscar" DefaultButton="BBuscar">
    <table>
        <tr>
            <td>Desde</td>
            <td>Hasta</td>
            <td>Resultado</td>
            <td>Ciudad</td>
            <td>CAC</td>
            <td>Contactado por</td>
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
                <asp:DropDownList ID="DResultado" runat="server" DataSourceID="SResultado" AppendDataBoundItems="true" CssClass="anchomaxcombo"
                    DataTextField="nombre" DataValueField="id">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SResultado" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=10001 AND szReservado IS NULL ORDER BY nombre">
                </asp:SqlDataSource> 
            </td>
            <td>
                <asp:DropDownList ID="DCiudad" runat="server" DataSourceID="SCiudad" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" CssClass="anchomaxcombo">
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
               <asp:DropDownList ID="DCAC" runat="server" DataSourceID="SCAC" AppendDataBoundItems="true" CssClass="anchomaxcombo"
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
                <asp:DropDownList ID="DUsuario" runat="server" DataSourceID="SUsuario" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" CssClass="anchomaxcombo">
                    <asp:ListItem Text="(Todas)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SUsuario" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT usuarios.id AS id,usuarios.nombre AS nombre FROM usuarios WHERE usuarios.grupo IN (4121,4124) AND (usuarios.estado IS NULL OR usuarios.estado!=-1) ORDER BY usuarios.nombre;">
                </asp:SqlDataSource>
            </td>
            <td>
                <asp:DropDownList ID="DMensajero" runat="server" DataSourceID="SMensajero" AppendDataBoundItems="true" CssClass="anchomaxcombo"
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
        AllowSorting="True" DataKeyNames="id" >
        <RowStyle CssClass="GridRow"></RowStyle>
        <FooterStyle CssClass="GridFooter"></FooterStyle>
        <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
        <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
        <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
        <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
        <Columns>
            <asp:BoundField HeaderText="Fecha" DataField="fecha" SortExpression="fecha" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:d}" />
            <asp:HyperLinkField DataNavigateUrlFormatString="~/callcenter/contacto.aspx?ods={0}" DataNavigateUrlFields="numero" DataTextField="numero" HeaderText="ODS" ItemStyle-HorizontalAlign="Right" Target="_blank" />
            <asp:BoundField HeaderText="MIN" DataField="min" SortExpression="min" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="IMEI" DataField="imei" SortExpression="imei" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Nuevo IMEI" DataField="nuevoimei" SortExpression="nuevoimei" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Estatus" DataField="" SortExpression="" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Motivo" DataField="" SortExpression="" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="CAV" DataField="cac" SortExpression="cac" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Domicilio" DataField="domicilio" SortExpression="domicilio" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Entregado a domicilio" DataField="" SortExpression="" ItemStyle-Wrap="false" />
        </Columns>
    </asp:GridView>
    <div style="text-align: right;">
        <asp:Label ID="LTotal" runat="server" Text=""></asp:Label>
    </div>
    </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SResultados" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT seguimiento_telefonico.id
                        ,seguimiento_telefonico.ods AS numero
                        ,seguimiento_telefonico.fecha
                        ,telefono.numero AS min
                        ,REPLACE(telefono.esn,'IMEI:','') AS imei
                        ,IF(INSTR(descripcion.PropiedadesEx,'IMEI')=0, '' ,LEFT(TRIM(SUBSTRING_INDEX(descripcion.PropiedadesEx,'IMEI:', -1)),15)) AS nuevoimei
                        ,cac.nombre AS cac
                        ,IF(seguimiento_domicilio.seguimiento IS NULL, 'No', 'Si') AS domicilio
                        FROM seguimiento_telefonico
                        LEFT JOIN seguimiento_domicilio ON (seguimiento_domicilio.seguimiento=seguimiento_telefonico.id)
                        LEFT JOIN usuarios AS contactadopor ON (contactadopor.id=seguimiento_telefonico.contactadopor)
                        LEFT JOIN empleados ON (empleados.id=seguimiento_telefonico.ods)
                        LEFT JOIN descripcion ON (descripcion.id=seguimiento_telefonico.ods)
                        LEFT JOIN telefono ON (telefono.id=seguimiento_telefonico.ods)
                        LEFT JOIN ods ON (ods.numero=seguimiento_telefonico.ods)
                        LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)
                        LEFT JOIN shared AS mensajero ON (seguimiento_domicilio.mensajero=mensajero.id)
                        WHERE 
                        seguimiento_telefonico.fecha BETWEEN STR_TO_DATE(@desde, '%d/%m/%Y %H:%i') AND STR_TO_DATE(@hasta, '%d/%m/%Y %H:%i')
                        AND (@resultado=0 OR @resultado=seguimiento_telefonico.estado)
                        AND (@usuario=0 OR @usuario=seguimiento_telefonico.contactadopor)
                        AND (@mensajero=0 OR @mensajero=seguimiento_domicilio.mensajero)
                        AND (@ciudad=0 OR @ciudad=ods.ciudad)
                        AND (@cac=0 OR @cac=empleados.sucursal)
                        ORDER BY fecha">
                 <SelectParameters>
                    <asp:ControlParameter ControlID="TDesde" Name="desde" PropertyName="Text" />
                    <asp:ControlParameter ControlID="THasta" Name="hasta" PropertyName="Text" />
                    <asp:ControlParameter ControlID="DCAC" Name="cac" PropertyName="SelectedValue" />
                    <asp:ControlParameter ControlID="DCiudad" Name="ciudad" PropertyName="SelectedValue" />
                    <asp:ControlParameter ControlID="DMensajero" Name="mensajero" PropertyName="SelectedValue" />
                    <asp:ControlParameter ControlID="DUsuario" Name="usuario" PropertyName="SelectedValue" />
                    <asp:ControlParameter ControlID="DResultado" Name="resultado" PropertyName="SelectedValue" />
                 </SelectParameters>
    </asp:SqlDataSource>
</asp:Panel>
</asp:Content>

