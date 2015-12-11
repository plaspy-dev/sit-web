<%@ Page Title="Busquedas" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="busquedas.aspx.cs" Inherits="busquedas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <table style="border-collapse: collapse;">
    <tr class="GridRow">
        <td></td>
        <td>
            <asp:CheckBox ID="CBusquedaCompleta" runat="server" Text="Buscar en el histórico" />
            <asp:Literal runat="server" ID="LCampos" Visible="false"></asp:Literal>
            <asp:Label runat="server" ID="LT" Visible="false"></asp:Label>
        </td>
        <td></td>
    </tr>
    <tr class="GridAltRow">
        <td>IMEI</td>
        <td><asp:TextBox runat="server" ID="TIMEI"></asp:TextBox></td>
        <td><asp:Button runat="server" ID="BBuscar" Text="Buscar" ValidationGroup="imei" 
                onclick="BBuscar_Click" /></td>
    </tr>
    <tr class="GridRow">
        <td>Número de documento</td>
        <td><asp:TextBox runat="server" ID="TDocumento"></asp:TextBox></td>
        <td><asp:Button runat="server" ID="BDocumento" Text="Buscar" 
                ValidationGroup="documento" onclick="BDocumento_Click" /></td>
    </tr>
    <tr class="GridAltRow">
        <td>MIN</td>
        <td><asp:TextBox runat="server" ID="TMIN"></asp:TextBox></td>
        <td><asp:Button runat="server" ID="BMIN" Text="Buscar" ValidationGroup="min" 
                onclick="BMIN_Click" /></td>
    </tr>
    <asp:PlaceHolder runat="server" ID="PRepuestos" Visible="false">
    <tr class="GridRow">
        <td>Teléfonos</td>
        <td nowrap="nowrap">
                <asp:DropDownList ID="DMarcas2" runat="server" DataSourceID="SMarcas" ToolTip="Marca"  
                        DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Todas)" Value="0"></asp:ListItem>
                </asp:DropDownList>
        </td>
        <td><asp:Button runat="server" ID="BTelefonos" Text="Buscar" CausesValidation="false" onclick="BTelefonos_Click" /></td>
    </tr>
    <tr class="GridAltRow">
        <td>Repuestos</td>
        <td nowrap="nowrap"><asp:TextBox runat="server" ID="TRepuestos"></asp:TextBox>
            <asp:DropDownList ID="DMarcas" runat="server" DataSourceID="SMarcas" ToolTip="Marca" 
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                <asp:ListItem Text="(Todas)" Value="0"></asp:ListItem>
            </asp:DropDownList>
            <asp:SqlDataSource ID="SMarcas" runat="server"
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=6 AND (szReservado!='-1' OR szReservado IS NULL) ORDER BY nombre">
            </asp:SqlDataSource>
        <asp:DropDownList ID="DModelos" runat="server" DataSourceID="SModelos" ToolTip="Modelo" 
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
            <asp:SqlDataSource ID="SModelos" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=13 AND szReservado NOT IN ('-1','-2') ORDER BY nombre">
            </asp:SqlDataSource>
        </td>
        <td><asp:Button runat="server" ID="BRepuestos" Text="Buscar" 
                CausesValidation="false" onclick="BRepuestos_Click" /></td>
    </tr>
    </asp:PlaceHolder>
    <asp:PlaceHolder runat="server" ID="PNombre">
    <tr class="GridRow">
        <td>Nombre de usuario</td>
        <td><asp:TextBox runat="server" ID="TNombre"></asp:TextBox></td>
        <td><asp:Button runat="server" ID="BNombre" Text="Buscar" ValidationGroup="nombre" 
                onclick="BNombre_Click" /></td>
    </tr>
    </asp:PlaceHolder>
    <tr>
        <td colspan="3">
        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                ErrorMessage="Por favor ingrese un IMEI." ControlToValidate="TIMEI" 
                Display="Dynamic" SetFocusOnError="True" ValidationGroup="imei"></asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator Display="Dynamic" SetFocusOnError="true" 
                ValidationGroup="imei" ID="RegularExpressionValidator1" 
            runat="server" ErrorMessage="Por favor ingrese mínimo 10 dígitos" 
                ControlToValidate="TIMEI" ValidationExpression="\d{10}.*"></asp:RegularExpressionValidator>
        
        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                ErrorMessage="Por favor ingrese un numero de documento." ControlToValidate="TDocumento" 
                Display="Dynamic" SetFocusOnError="True" ValidationGroup="documento"></asp:RequiredFieldValidator>                
        <asp:RegularExpressionValidator Display="Dynamic" SetFocusOnError="true" 
                ValidationGroup="documento" ID="RegularExpressionValidator2" 
                runat="server" ErrorMessage="Por favor ingrese mínimo 5 dígitos" 
                ControlToValidate="TDocumento" ValidationExpression="\d{5}.*"></asp:RegularExpressionValidator>
                
        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" 
                ErrorMessage="Por favor ingrese un MIN." ControlToValidate="TMIN" 
                Display="Dynamic" SetFocusOnError="True" ValidationGroup="min"></asp:RequiredFieldValidator>
        <asp:RegularExpressionValidator Display="Dynamic" SetFocusOnError="true" 
                ValidationGroup="min" ID="RegularExpressionValidator3" 
            runat="server" ErrorMessage="Por favor ingrese mínimo 6 dígitos" 
                ControlToValidate="TMIN" ValidationExpression="\d{6}.*"></asp:RegularExpressionValidator>
                
        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" 
                ErrorMessage="Por favor ingrese un nombre." ControlToValidate="TNombre" 
                Display="Dynamic" SetFocusOnError="True" ValidationGroup="nombre"></asp:RequiredFieldValidator>
        </td>
    </tr>
</table>
<div class="tabs">&nbsp;</div>
<div style="text-align: right"><asp:Label runat="server" ID="LResultados"></asp:Label></div>
<asp:GridView ID="GIMEI" runat="server" AutoGenerateColumns="False" DataSourceID="SIMEI" EmptyDataText="No se encontraron resultados" DataKeyNames="ods" Visible="false" AllowSorting="true">
    <RowStyle CssClass="GridRow"></RowStyle>
    <FooterStyle CssClass="GridFooter"></FooterStyle>
    <PagerStyle CssClass="GridPager"></PagerStyle>
    <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
    <HeaderStyle CssClass="GridHeader"></HeaderStyle>
    <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
    <Columns>
        <asp:HyperLinkField HeaderText="ODS" DataTextField="ods" SortExpression="ods" DataNavigateUrlFields="ods" DataNavigateUrlFormatString="~/ODS/Ingreso?ods={0}" Target="_blank" ItemStyle-HorizontalAlign="Right" />
        <asp:BoundField DataField="ingreso" HeaderText="Ingreso" SortExpression="ingreso" ItemStyle-Wrap="false" />
        <asp:BoundField DataField="Propiedades" HeaderText="IMEI Ingreso" SortExpression="Propiedades" ItemStyle-Wrap="false" />
        <asp:BoundField DataField="efinal" HeaderText="Estado final" SortExpression="efinal" ItemStyle-Wrap="false" />
        <asp:BoundField DataField="parametros" HeaderText="Parámetros estado final" SortExpression="parametros" ItemStyle-Wrap="false" />
    </Columns>
</asp:GridView>
    <asp:SqlDataSource ID="SIMEI" runat="server" 
        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
        SelectCommand="(SELECT
                    telefono.esn AS Propiedades
                    ,efinal.nombre AS efinal
                    ,SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', -1) AS 'parametros'
                    ,telefono.id AS ods
						  ,fechas.ingreso 
                    FROM telefono
                    LEFT JOIN descripcion ON (descripcion.id=telefono.id)
                    LEFT JOIN fechas ON (fechas.id=telefono.id)
                    LEFT JOIN shared AS efinal ON (efinal.id=SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1))
                    WHERE
							(LENGTH(@imei)=15 AND telefono.esn=CONCAT('IMEI:', @imei)) 
						  OR (LENGTH(@imei)!=15 AND telefono.esn LIKE CONCAT('IMEI:%',@imei,'%')) 
                        ) UNION (
                        SELECT
                                            telefono.esn AS Propiedades
                                            ,efinal.nombre AS efinal
                                            ,SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', -1) AS 'parametros'
                                            ,telefono.id AS ods
						                          ,fechas.ingreso 
                                            FROM extension_garantia
                                            LEFT JOIN descripcion ON (descripcion.id=extension_garantia.ods)
                                            LEFT JOIN telefono ON (telefono.id=descripcion.id)
                                            LEFT JOIN fechas ON (fechas.id=telefono.id)
                                            LEFT JOIN shared AS efinal ON (efinal.id=SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1))
                                            WHERE
						                          ((LENGTH(@imei)=15 AND imei=@imei) 
						                          OR (LENGTH(@imei)!=15 AND imei LIKE CONCAT('%',@imei,'%')))
                        )">
          <SelectParameters>
            <asp:ControlParameter ControlID="TIMEI" PropertyName="Text" Name="imei" />
          </SelectParameters>
    </asp:SqlDataSource>
    
    <asp:GridView ID="GDocumento" runat="server" AutoGenerateColumns="False" DataSourceID="SDocumento" EmptyDataText="No se encontraron resultados" DataKeyNames="ods" Visible="false" AllowSorting="true">
    <RowStyle CssClass="GridRow"></RowStyle>
    <FooterStyle CssClass="GridFooter"></FooterStyle>
    <PagerStyle CssClass="GridPager"></PagerStyle>
    <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
    <HeaderStyle CssClass="GridHeader"></HeaderStyle>
    <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
    <Columns>
        <asp:HyperLinkField HeaderText="ODS" DataTextField="ods" SortExpression="ods" DataNavigateUrlFields="ods" DataNavigateUrlFormatString="~/ODS/Ingreso?ods={0}" Target="_blank" ItemStyle-HorizontalAlign="Right" />
        <asp:BoundField DataField="ingreso" HeaderText="Ingreso" SortExpression="ingreso" ItemStyle-Wrap="false" />
        <asp:BoundField DataField="documento" HeaderText="Documento" SortExpression="documento" ItemStyle-HorizontalAlign="Right" ItemStyle-Wrap="false"/>
        <asp:BoundField DataField="nombre" HeaderText="Nombres" SortExpression="nombre" ItemStyle-Wrap="false" />
    </Columns>
</asp:GridView>
    <asp:SqlDataSource ID="SDocumento" runat="server" 
        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
        SelectCommand="SELECT clienteods.documento,clienteods.nombre,clienteods.ods AS ods,fechas.ingreso
                FROM clienteods
                LEFT JOIN fechas ON (fechas.id=clienteods.ods)
                WHERE clienteods.documento LIKE CONCAT('%',@documento,'%')
                ORDER BY fechas.ingreso">
          <SelectParameters>
            <asp:ControlParameter ControlID="TDocumento" PropertyName="Text" Name="documento" />
          </SelectParameters>
    </asp:SqlDataSource>
    
    <asp:GridView ID="GMIN" runat="server" AutoGenerateColumns="False" DataSourceID="SMIN" EmptyDataText="No se encontraron resultados" DataKeyNames="ods" Visible="false" AllowSorting="true">
    <RowStyle CssClass="GridRow"></RowStyle>
    <FooterStyle CssClass="GridFooter"></FooterStyle>
    <PagerStyle CssClass="GridPager"></PagerStyle>
    <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
    <HeaderStyle CssClass="GridHeader"></HeaderStyle>
    <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
    <Columns>
        <asp:HyperLinkField HeaderText="ODS" DataTextField="ods" SortExpression="ods" DataNavigateUrlFields="ods" DataNavigateUrlFormatString="~/ODS/Ingreso?ods={0}" Target="_blank" ItemStyle-HorizontalAlign="Right" />
        <asp:BoundField DataField="MIN" HeaderText="MIN" SortExpression="MIN" ItemStyle-HorizontalAlign="Right"/>
        <asp:BoundField DataField="Nombredeusuario" HeaderText="Nombre de usuario" SortExpression="Nombredeusuario" />
        <asp:BoundField DataField="Marca" HeaderText="Marca" SortExpression="Marca" />
        <asp:BoundField DataField="Modelo" HeaderText="Modelo" SortExpression="Modelo" />
        <asp:BoundField DataField="Fechadecompra" HeaderText="Fecha de compra" SortExpression="Fechadecompra" DataFormatString="{0:d}" />
        <asp:BoundField DataField="IMEIingreso" HeaderText="IMEI ingreso" SortExpression="IMEIingreso" />
        <asp:BoundField DataField="ingreso" HeaderText="Ingreso" SortExpression="ingreso" DataFormatString="{0:d}" />
        <asp:BoundField DataField="falla" HeaderText="Falla (Reportada por usuario)" SortExpression="falla" />
        <asp:BoundField DataField="sintomas" HeaderText="Falla Encontrada por el Técnico" SortExpression="sintomas" />
        <asp:BoundField DataField="Observacionesrs" HeaderText="Observaciones reparación (CENTRO DE PRUEBA SIT)" SortExpression="Observacionesrs" />
        <asp:BoundField DataField="Observacionesrc" HeaderText="Observaciones reparación (Cliente)" SortExpression="Observacionesrc" />
        <asp:BoundField DataField="NuevoIMEI" HeaderText="Nuevo IMEI" SortExpression="NuevoIMEI" />
        <asp:BoundField DataField="reparacion" HeaderText="Reparación" SortExpression="reparacion" DataFormatString="{0:d}" />
        <asp:BoundField DataField="entrega" HeaderText="Entrega" SortExpression="entrega" DataFormatString="{0:d}" />
    </Columns>
</asp:GridView>
    <asp:SqlDataSource ID="SMIN" runat="server" 
        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
        SelectCommand="SELECT telefono.id AS ods, telefono.numero AS MIN
                    ,clienteods.nombre AS 'Nombredeusuario'
                    ,marca.nombre AS 'Marca'
                    ,modelo.nombre AS 'Modelo'
                    ,telefono.compra AS 'Fechadecompra'
                    ,SUBSTRING_INDEX(telefono.esn,'IMEI:',-1) AS 'IMEIingreso'
                    ,fechas.ingreso AS 'ingreso'
                    ,GetProblemas(descripcion.problema) AS 'falla'
                    ,ods.observacionFinal AS 'Observacionesrs'
                    ,ods.observacionUsuario AS 'Observacionesrc'
                    ,LEFT(TRIM(SUBSTRING_INDEX(IF( LOCATE('IMEI', descripcion.PropiedadesEx)=0, '', descripcion.PropiedadesEx),'IMEI:', -1)), 15) AS 'NuevoIMEI'
                    ,fechas.reparacion AS 'reparacion'
                    ,DATE_FORMAT(fechas.salidafinal, '%d/%m/%Y') AS 'entrega'
                    ,(SELECT GROUP_CONCAT(DISTINCT shared.descripcion) FROM partes LEFT JOIN shared ON (shared.id=partes.csintoma) WHERE partes.ods=ods.numero) AS sintomas
                FROM telefono
                LEFT JOIN ods ON (telefono.id=ods.numero)
                LEFT JOIN fechas ON (fechas.id=ods.numero)
                LEFT JOIN clienteods ON (clienteods.ods=ods.numero)
                LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo)
                LEFT JOIN shared AS marca ON (marca.id=modelo.parametro1)
                LEFT JOIN descripcion ON (descripcion.id=ods.numero)
                WHERE telefono.numero LIKE CONCAT('%',@min,'%')
                ORDER BY fechas.ingreso">
          <SelectParameters>
            <asp:ControlParameter ControlID="TMIN" PropertyName="Text" Name="min" />
          </SelectParameters>
    </asp:SqlDataSource>
    
    <asp:GridView ID="GNombres" runat="server" AutoGenerateColumns="False" DataSourceID="SNombres" EmptyDataText="No se encontraron resultados" DataKeyNames="ods" Visible="false" AllowSorting="true">
    <RowStyle CssClass="GridRow"></RowStyle>
    <FooterStyle CssClass="GridFooter"></FooterStyle>
    <PagerStyle CssClass="GridPager"></PagerStyle>
    <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
    <HeaderStyle CssClass="GridHeader"></HeaderStyle>
    <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
    <Columns>
        <asp:HyperLinkField HeaderText="ODS" DataTextField="ods" SortExpression="ods" DataNavigateUrlFields="ods" DataNavigateUrlFormatString="~/ODS/Ingreso?ods={0}" Target="_blank" ItemStyle-HorizontalAlign="Right" />
        <asp:BoundField DataField="nombre" HeaderText="Nombres" SortExpression="nombre" ItemStyle-Wrap="false" />
    </Columns>
</asp:GridView>
    <asp:SqlDataSource ID="SNombres" runat="server" 
        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
        SelectCommand="SELECT clienteods.ods, clienteods.nombre
                FROM clienteods 
                WHERE clienteods.nombre LIKE CONCAT('%',@nombres,'%') 
                ORDER BY Nombre">
          <SelectParameters>
            <asp:ControlParameter ControlID="TNombre" PropertyName="Text" Name="nombres" />
          </SelectParameters>
    </asp:SqlDataSource>
    
    <asp:GridView ID="GRepuestos" runat="server" AutoGenerateColumns="False" DataSourceID="SRepuestos" EmptyDataText="No se encontraron resultados" Visible="false" AllowSorting="true" AllowPaging="false" PageSize="50" Width="100%">
    <RowStyle CssClass="GridRow"></RowStyle>
    <FooterStyle CssClass="GridFooter"></FooterStyle>
    <PagerStyle CssClass="GridPager"></PagerStyle>
    <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
    <HeaderStyle CssClass="GridHeader"></HeaderStyle>
    <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
    <Columns>
        <asp:BoundField DataField="nombre" SortExpression="nombre" HeaderText="Nombre" />
        <asp:BoundField DataField="grupo" HeaderText="Grupo" SortExpression="grupo" ItemStyle-Wrap="false"/>
        <asp:BoundField DataField="codigo" HeaderText="Código fabricante" SortExpression="codigo"/>
        <asp:BoundField DataField="descripcion" HeaderText="Descripción" SortExpression="descripcion" ItemStyle-Width="100%"/>
        <asp:BoundField DataField="valor" HeaderText="Valor" SortExpression="valor" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:C0}" ItemStyle-Wrap="false"/>
    </Columns>
</asp:GridView>
    <asp:SqlDataSource ID="SRepuestos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
        SelectCommand="SELECT items.nombre,items.codigo,items.descripcion,items.valor,grupo.nombre AS grupo
                FROM items
                LEFT JOIN shared AS grupo ON (grupo.id=items.grupo)
                WHERE
                items.szReservado!=-1
                AND (items.costo IS NULL OR items.costo!=1 )
                AND (@marca=0 OR items.nReservado=@marca)
                AND (@modelo=0 OR items.szReservado LIKE CONCAT('%,',@modelo,',%') OR  items.szReservado LIKE CONCAT(@modelo,',%') OR items.szReservado LIKE CONCAT('%,', @modelo) OR items.szReservado=@modelo)
                AND (@repuesto='-1' OR items.descripcion LIKE CONCAT('%',@repuesto,'%'))
                ORDER BY nombre">
          <SelectParameters>
            <asp:ControlParameter ControlID="TRepuestos" PropertyName="Text" Name="repuesto" DefaultValue="-1" />
              <asp:ControlParameter ControlID="DMarcas" PropertyName="SelectedValue" Name="marca" />
            <asp:ControlParameter ControlID="DModelos" PropertyName="SelectedValue" Name="modelo" />
          </SelectParameters>
    </asp:SqlDataSource>

    <asp:GridView ID="GTelefonos" runat="server" AutoGenerateColumns="False" DataSourceID="STelefonos" EmptyDataText="No se encontraron resultados" Visible="false" AllowSorting="true" AllowPaging="false" PageSize="50" Width="100%">
    <RowStyle CssClass="GridRow"></RowStyle>
    <FooterStyle CssClass="GridFooter"></FooterStyle>
    <PagerStyle CssClass="GridPager"></PagerStyle>
    <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
    <HeaderStyle CssClass="GridHeader"></HeaderStyle>
    <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
    <Columns>
        <asp:BoundField DataField="nombre" SortExpression="nombre" HeaderText="Nombre" ItemStyle-Wrap="false" />
        <asp:BoundField DataField="grupo" HeaderText="Grupo" SortExpression="grupo" ItemStyle-Wrap="false"/>
        <asp:BoundField DataField="descripcion" HeaderText="Descripción" SortExpression="descripcion" ItemStyle-Width="100%"/>
        <asp:BoundField DataField="valor" HeaderText="Valor" SortExpression="valor" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:C0}" ItemStyle-Wrap="false"/>
    </Columns>
</asp:GridView>
    <asp:SqlDataSource ID="STelefonos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
        SelectCommand="SELECT shared.nombre,shared.descripcion,CAST(shared.extra AS SIGNED) AS valor,grupo.nombre AS grupo
                FROM shared
                LEFT JOIN shared AS grupo ON (grupo.id=shared.parametro2)
                WHERE
                shared.nReservado=13
                AND (shared.szReservado IS NULL OR shared.szReservado NOT IN (-2,-1))
                AND (@marca=0 OR shared.parametro1=@marca)
                ORDER BY nombre">
          <SelectParameters>
            <asp:ControlParameter ControlID="DMarcas2" PropertyName="SelectedValue" Name="marca" />
          </SelectParameters>
    </asp:SqlDataSource>
</asp:Content>

