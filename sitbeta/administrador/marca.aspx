<%@ Page Title="Marcas" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="marca.aspx.cs" Inherits="administrador_marca" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<style type="text/css">
    #tmarcas 
    {
    }
    #tmarcas>ul 
    {
        font-size: 11px;
        min-width: 880px;
     }
     .chklist 
     {
         max-height: 500px;
         max-width: 500px;
         overflow: auto;
     }
</style>
<script type="text/javascript">
    $(function() {
        $("#tmarcas").tabs();
        CheckBoxList.init("#<%= CCodigos.ClientID %>");
        CheckBoxList.init("#<%= CRepuestos.ClientID %>");
        CheckBoxList.init("#<%= CEstadosFinales.ClientID %>");
    });
    $inicio(function() {
        $("#<%= TIMEI2.ClientID %>,#<%= TProbarIMEI2.ClientID %>").change(function() {
            var patt = new RegExp("^" + $("#<%= TIMEI2.ClientID %>").val().split("*").join(".*") + "$", "gi");
            $("#resultado").text(patt.exec($("#<%= TProbarIMEI2.ClientID %>").val())==null ? "No valido" : "Valido");
        }).change();
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<table>
    <tr>
        <td valign="top">
            <asp:ListBox ID="LMarcas" runat="server" DataSourceID="SMarcas" 
                DataTextField="nombre" DataValueField="id" Height="320px" AutoPostBack="true" 
                onselectedindexchanged="LMarcas_SelectedIndexChanged">
            </asp:ListBox>
            <asp:SqlDataSource ID="SMarcas" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=6 AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre">
            </asp:SqlDataSource>
        </td>
        <td valign="top">
            <div id="tmarcas">
                <asp:PlaceHolder runat="server" ID="PTab" Visible="false">
                <ul>
                    <li><a href="#tmarca">Marca</a></li>    
                    <li><a href="#tmodelo">Modelos</a></li>
                    <li><a href="#tsintoma">Sintomas</a></li>
                    <li><a href="#tfallas">Código de falla</a></li>
                    <li><a href="#tcodigos">Códigos de reparación</a></li>
                    <li><a href="#testadosf">Estados finales</a></li>
                    <li><a href="#trepuestos">Repuestos obligatorios</a></li>
                    <li><a href="#trepuestos2">Repuestos obligatorios EF</a></li>
                    <li><a href="#tcolores">Colores</a></li>
                    <li><a href="#timeis">IMEIs</a></li>
                </ul>
                </asp:PlaceHolder>
                <div id="tmarca">
                    <asp:UpdatePanel runat="server" ID="m" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td width=1>Nombre<asp:RequiredFieldValidator ControlToValidate="TNombre" ErrorMessage="Por favor ingrese un nombre." 
	ID="R4" runat="server" Display="Dynamic" SetFocusOnError="true" ValidationGroup="marca">*</asp:RequiredFieldValidator></td>
                                    <td><asp:TextBox runat="server" ID="TNombre"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>IMEI</td>
                                    <td><asp:TextBox runat="server" ID="TIMEI" AutoPostBack="true"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Probar</td>
                                    <td><asp:TextBox runat="server" ID="TProbarIMEI"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Estado final</td>
                                    <td><asp:TextBox runat="server" ID="TEstadoFinal" AutoPostBack="true"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Probar</td>
                                    <td><asp:TextBox runat="server" ID="TProbarEstadoFinal"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Propiedades</td>
                                    <td><asp:TextBox runat="server" ID="TPropiedades" AutoPostBack="true"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Probar</td>
                                    <td><asp:TextBox runat="server" ID="TProbarPropiedades"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td><asp:CheckBox runat="server" ID="CFactura" Text="Factura obligatoria" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2"><asp:ValidationSummary runat="server" ValidationGroup="marca" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="right"><asp:Button runat="server" ID="BAceptar" 
                                            Text="Aceptar" ValidationGroup="marca" onclick="BAceptar_Click" /> 
                                        <asp:Button runat="server" ID="BCancelar" CausesValidation="false" 
                                            Text="Cancelar" onclick="BCancelar_Click" /></td>
                                </tr>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <asp:PlaceHolder runat="server" ID="PTabsContenido" Visible="false">
                <div class="hide" id="tmodelo">
                    <asp:UpdatePanel runat="server" ID="o" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td>Nombre<asp:RequiredFieldValidator ControlToValidate="TModelo" ValidationGroup="modelo" ErrorMessage="Por favor ingrese un nombre." 
	ID="RModelo" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:TextBox runat="server" ID="TModelo"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Referencia comercial</td>
                                    <td><asp:TextBox runat="server" ID="TReferencia"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Referencia prestamo</td>
                                    <td><asp:TextBox runat="server" ID="TRPrestamo"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Referencia Fabricante</td>
                                    <td><asp:TextBox runat="server" ID="TReferencia2"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Grupo</td>
                                    <td><asp:DropDownList ID="DGrupo" runat="server" DataSourceID="SGrupo" CssClass="anchomaxcombo" 
                                            DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                                            <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:SqlDataSource ID="SGrupo" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=45 AND szReservado IS NULL ORDER BY nombre">
                                        </asp:SqlDataSource></td>
                                </tr>
                                <tr>
                                    <td>Valor<asp:RegularExpressionValidator ControlToValidate="TValor" ValidationExpression="^\$[+-]?[0-9]{1,3}(?:,?[0-9]{3})*(?:\.[0-9]{2})?$" ID="RDecimal" runat="server" 
	                                    ErrorMessage="Por favor ingrese un numero decimal." ValidationGroup="modelo" Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator></td>
                                    <td><asp:TextBox runat="server" ID="TValor" CssClass="dinero"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td><asp:CheckBox runat="server" ID="COculto" Text="Oculto" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2"><asp:ValidationSummary runat="server" ValidationGroup="modelo" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="right"><asp:Button runat="server" ID="BAceptarM" 
                                            Text="Aceptar" ValidationGroup="modelo" onclick="BAceptarM_Click" /> 
                                        <asp:Button runat="server" ID="BCancelarM" CausesValidation="false" 
                                            Text="Cancelar" onclick="BCancelarM_Click" /></td>
                                </tr>
                            </table>
                            <asp:GridView ID="GModelos" runat="server" AutoGenerateColumns="False" 
                                DataSourceID="SModelos" EmptyDataText="No se encontraron modelos" 
                                DataKeyNames="id" AllowSorting="true" Width="100%"
                                onselectedindexchanged="GModelos_SelectedIndexChanged">
                                <RowStyle CssClass="GridRow"></RowStyle>
                                <FooterStyle CssClass="GridFooter"></FooterStyle>
                                <PagerStyle CssClass="GridPager"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:CommandField ButtonType="Image" ShowSelectButton="True" SelectImageUrl="~/img/edit.gif" />
                                    <asp:CommandField ButtonType="Image" DeleteImageUrl="~/img/eliminar.gif" ShowDeleteButton="True" />
                                    <asp:BoundField HeaderText="Modelo" DataField="nombre" SortExpression="nombre" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Referencia comercial" DataField="descripcion" SortExpression="descripcion" ItemStyle-Wrap="false" ItemStyle-Width="100%" />
                                    <asp:BoundField HeaderText="Referencia prestamo" DataField="prestamo" SortExpression="prestamo" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Referencia fabricante" DataField="szParametro2" SortExpression="szParametro2" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Grupo" DataField="grupo" SortExpression="grupo" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Valor" DataField="valor" SortExpression="valor" DataFormatString="{0:C0}" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
                                    <asp:TemplateField HeaderText="Oculto" SortExpression="oculto">
                                        <ItemTemplate>
                                            <asp:CheckBox runat="server" ID="C" Checked='<%# Eval("oculto").ToString()=="1" %>' Enabled="false" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                                <asp:SqlDataSource ID="SModelos" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id"
                                    SelectCommand="SELECT shared.id, shared.nombre,shared.descripcion 
                                        ,CAST(shared.extra AS UNSIGNED) AS valor
                                        ,shared.szReservado='-2' AS oculto
                                        ,shared.szParametro1 AS prestamo
                                        ,shared.szParametro2
                                        ,grupo.nombre AS grupo
                                        FROM shared 
                                        LEFT JOIN shared AS grupo ON (grupo.id=shared.parametro2)
                                        WHERE shared.nReservado=13 AND shared.parametro1=@marca AND shared.szReservado!=-1 ORDER BY nombre">
                                    <SelectParameters>
                                        <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <div class="hide" id="tsintoma">
                    <asp:UpdatePanel runat="server" ID="s" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table style="border-collapse: collapse;">
                                <tr>
                                    <td>Sintoma<asp:RequiredFieldValidator ControlToValidate="TSintoma" ErrorMessage="Por favor ingrese un sintoma." ValidationGroup="sintoma"
	    ID="R2" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:TextBox runat="server" ID="TSintoma"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Descripcion</td>
                                    <td><asp:TextBox runat="server" ID="TDescripcion"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Descripcion 2</td>
                                    <td><asp:TextBox runat="server" ID="TDescripcion2"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td colspan="2" class="GridHeader">Códigos de reparación</td>
                                </tr>
                                <tr>
                                    <td colspan="2" class="tda">
                                        <div class="chklist">
                                            <asp:CheckBoxList runat="server" ID="CCodigos" DataSourceID="SCodigos" DataTextField="completo" DataValueField="id">
                                            </asp:CheckBoxList>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" class="GridHeader">Códigos de falla</td>
                                </tr>
                                <tr>
                                    <td colspan="2" class="tda">
                                        <div class="chklist">
                                            <asp:CheckBoxList runat="server" ID="CFallas" DataSourceID="SFalla" DataTextField="completo" DataValueField="id">
                                            </asp:CheckBoxList>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2"><asp:ValidationSummary runat="server" ValidationGroup="sintoma" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="right"><asp:Button runat="server" ID="BAceptarS" Text="Aceptar" ValidationGroup="sintoma" onclick="BAceptarS_Click" /> 
                                        <asp:Button runat="server" ID="BCancelarS" CausesValidation="false" 
                                            Text="Cancelar" onclick="BCancelarS_Click" /></td>
                                </tr>
                            </table>
                            <asp:GridView ID="GSintomas" runat="server" AutoGenerateColumns="False" 
                                DataSourceID="SSintomas" EmptyDataText="No se encontraron sintomas" 
                                DataKeyNames="id" AllowSorting="true" 
                                onselectedindexchanged="GSintomas_SelectedIndexChanged">
                                <RowStyle CssClass="GridRow"></RowStyle>
                                <FooterStyle CssClass="GridFooter"></FooterStyle>
                                <PagerStyle CssClass="GridPager"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:CommandField ButtonType="Image" ShowSelectButton="True" SelectImageUrl="~/img/edit.gif" />
                                    <asp:CommandField ButtonType="Image" DeleteImageUrl="~/img/eliminar.gif" ShowDeleteButton="True" />
                                    <asp:BoundField HeaderText="Sintoma" DataField="nombre" SortExpression="nombre" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Descripción" DataField="descripcion" SortExpression="descripcion" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Descripción 2" DataField="extra" SortExpression="extra" ItemStyle-Wrap="false" />
                                </Columns>
                            </asp:GridView>
                                <asp:SqlDataSource ID="SSintomas" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id"
                                    SelectCommand="SELECT id, nombre,descripcion 
                                        ,extra
                                        FROM shared WHERE nReservado=7 AND szReservado=@marca AND (szReservado!=-1 OR szReservado IS NULL) ORDER BY nombre">
                                    <SelectParameters>
                                        <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                
                <div class="hide" id="tfallas">
                    <asp:UpdatePanel runat="server" ID="UF" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td>Código falla<asp:RequiredFieldValidator ControlToValidate="TFalla" ValidationGroup="falla" ErrorMessage="Por favor ingrese un código de falla." 
	                                    ID="R13" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:TextBox runat="server" ID="TFalla"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Descripción</td>
                                    <td><asp:TextBox runat="server" ID="TDFalla"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td colspan="2"><asp:ValidationSummary ID="V5" runat="server" ValidationGroup="falla" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="right"><asp:Button runat="server" ID="BAceptarF" 
                                            Text="Aceptar" ValidationGroup="falla" onclick="BAceptarF_Click" /> 
                                        <asp:Button runat="server" ID="BCancelarF" CausesValidation="false" 
                                            Text="Cancelar" onclick="BCancelarF_Click" /></td>
                                </tr>
                            </table>
                            <asp:GridView ID="GFalla" runat="server" AutoGenerateColumns="False" 
                                DataSourceID="SFalla" EmptyDataText="No se encontraron códigos de falla" 
                                DataKeyNames="id" AllowSorting="true" Width="100%"
                                onselectedindexchanged="GFalla_SelectedIndexChanged">
                                <RowStyle CssClass="GridRow"></RowStyle>
                                <FooterStyle CssClass="GridFooter"></FooterStyle>
                                <PagerStyle CssClass="GridPager"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:CommandField ButtonType="Image" ShowSelectButton="True" SelectImageUrl="~/img/edit.gif" />
                                    <asp:CommandField ButtonType="Image" DeleteImageUrl="~/img/eliminar.gif" ShowDeleteButton="True" />
                                    <asp:BoundField HeaderText="Código" DataField="nombre" SortExpression="nombre" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Descripción" DataField="descripcion" SortExpression="descripcion" ItemStyle-Wrap="false" ItemStyle-Width="100%" />
                                </Columns>
                            </asp:GridView>
                                <asp:SqlDataSource ID="SFalla" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id"
                                    SelectCommand="SELECT id, nombre,descripcion
                                        ,CONCAT(shared.nombre, ' - ', shared.descripcion) AS completo
                                        FROM shared WHERE nReservado=39 AND parametro1=@marca AND (szReservado!=-1 OR szReservado IS NULL) ORDER BY nombre">
                                    <SelectParameters>
                                        <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                
                <div class="hide" id="tcodigos">
                    <asp:UpdatePanel runat="server" ID="c" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table style="border-collapse: collapse;">
                                <tr>
                                    <td>Código<asp:RequiredFieldValidator ControlToValidate="TCodigo" ErrorMessage="Por favor ingrese un código." ValidationGroup="codigo"
	        ID="R3" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:TextBox runat="server" ID="TCodigo"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Descripción</td>
                                    <td><asp:TextBox runat="server" ID="TCDescripcion"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Código de servicio</td>
                                    <td><asp:TextBox runat="server" ID="TCCodigo"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Nivel</td>
                                    <td><asp:TextBox runat="server" ID="TCNivel" CssClass="entero"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td colspan="2" class="GridHeader">Estados finales</td>
                                </tr>
                                <tr>
                                    <td colspan="2" class="tda">
                                        <asp:CheckBoxList runat="server" ID="CEstadosFinales" DataSourceID="SEstado" DataTextField="nombre" DataValueField="id">
                                        </asp:CheckBoxList>
                                        <asp:SqlDataSource ID="SEstado" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT nombre,id FROM shared WHERE 
                                                    nReservado=14  
                                                    AND (szReservado NOT LIKE -1 OR szReservado IS NULL) 
                                                    ORDER BY nombre">
                                        </asp:SqlDataSource>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" class="GridHeader">Repuestos</td>
                                </tr>
                                <tr>
                                    <td colspan="2" class="tda">
                                        <div class="chklist">
                                            <asp:CheckBoxList runat="server" ID="CRepuestos" DataSourceID="STRepuestos" DataTextField="nombre" DataValueField="id">
                                            </asp:CheckBoxList>
                                        </div>
                                        <asp:SqlDataSource ID="STRepuestos" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT id,CONCAT(nombre, ' - ', descripcion) AS nombre 
                                                            FROM items 
                                                            WHERE (costo IS NULL OR costo!=1) 
                                                            AND nReservado=@marca 
                                                            AND (szReservado IS NULL OR szReservado!=-1)
                                                            ORDER BY nombre">
                                            <SelectParameters>
                                                <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                            </SelectParameters>
                                        </asp:SqlDataSource>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2"><asp:ValidationSummary runat="server" ValidationGroup="codigo" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="right"><asp:Button runat="server" ID="BAceptarC" Text="Aceptar" ValidationGroup="codigo" onclick="BAceptarC_Click" /> 
                                        <asp:Button runat="server" ID="BCancelarC" CausesValidation="false" Text="Cancelar" onclick="BCancelarC_Click" /></td>
                                </tr>
                            </table>
                            <asp:GridView ID="GCodigos" runat="server" AutoGenerateColumns="False" 
                                DataSourceID="SCodigos" EmptyDataText="No se encontraron codigos" 
                                DataKeyNames="id" AllowSorting="true" Width="100%"
                                onselectedindexchanged="GCodigos_SelectedIndexChanged">
                                <RowStyle CssClass="GridRow"></RowStyle>
                                <FooterStyle CssClass="GridFooter"></FooterStyle>
                                <PagerStyle CssClass="GridPager"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:CommandField ButtonType="Image" ShowSelectButton="True" SelectImageUrl="~/img/edit.gif" />
                                    <asp:CommandField ButtonType="Image" DeleteImageUrl="~/img/eliminar.gif" ShowDeleteButton="True" />
                                    <asp:BoundField HeaderText="Código" DataField="nombre" SortExpression="nombre" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Descripción" DataField="descripcion" SortExpression="descripcion" ItemStyle-Wrap="false" ItemStyle-Width="100%" />
                                    <asp:BoundField HeaderText="Nivel de reparación" DataField="nivel" SortExpression="nivel" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
                                    <asp:BoundField HeaderText="Código de servicio" DataField="extra" SortExpression="extra" ItemStyle-Wrap="false" />
                                </Columns>
                            </asp:GridView>
                                <asp:SqlDataSource ID="SCodigos" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id"
                                    SelectCommand="SELECT shared.id
                                        ,SUBSTRING_INDEX(shared.descripcion, '?', 1) AS descripcion
                                        ,IF(LOCATE('?',shared.descripcion)=0, '', SUBSTRING_INDEX(shared.descripcion, '?', -1)) AS nivel
                                        ,CONCAT(shared.nombre, ' - ',SUBSTRING_INDEX(shared.descripcion, '?', 1)) AS completo
                                        ,shared.nombre
                                        ,shared.extra
                                        ,estadof.nombre AS estadof
                                        FROM shared 
                                        LEFT JOIN shared AS estadof ON (estadof.id=shared.parametro2)
                                        WHERE shared.nReservado=8 AND shared.szReservado=@marca AND (shared.szReservado!=-1 OR shared.szReservado IS NULL) ORDER BY nombre">
                                    <SelectParameters>
                                        <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <div class="hide" id="testadosf">
                    <asp:UpdatePanel runat="server" ID="e" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td>Estado final<asp:RequiredFieldValidator ControlToValidate="DEEstadoF" ErrorMessage="Por favor seleccione un estado."  ValidationGroup="estado"
	ID="R5" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:DropDownList ID="DEEstadoF" runat="server" DataSourceID="SEstado" CssClass="amc" AppendDataBoundItems="true"
                                            DataTextField="nombre" DataValueField="id">
                                            <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                                        </asp:DropDownList></td>
                                </tr>
                                <tr>
                                    <td>Parametros</td>
                                    <td><asp:TextBox runat="server" ID="TEParametros" AutoPostBack="true"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Probar</td>
                                    <td><asp:TextBox runat="server" ID="TEPruebaParametros"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Fotos obligatorias<asp:RegularExpressionValidator ControlToValidate="TFotos" ValidationGroup="estado" ValidationExpression="^[0-9]+$" ID="REntero" runat="server" 
	                                    ErrorMessage="Por favor ingrese un numero entero." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator></td>
                                    <td><asp:TextBox runat="server" ID="TFotos" CssClass="entero"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td><asp:CheckBox runat="server" ID="CEFactura" Text="Requiere factura" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2"><asp:ValidationSummary runat="server" ValidationGroup="estado" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="right"><asp:Button runat="server" ID="BAceptarE" Text="Aceptar" ValidationGroup="estado" onclick="BAceptarE_Click" /> 
                                        <asp:Button runat="server" ID="BCancelarE" CausesValidation="false" Text="Cancelar" onclick="BCancelarE_Click" /></td>
                                </tr>
                            </table>
                            <asp:GridView ID="GEstados" runat="server" AutoGenerateColumns="False" 
                                DataSourceID="SEstados" EmptyDataText="No se encontraron codigos" 
                                DataKeyNames="id" AllowSorting="true" 
                                onselectedindexchanged="GEstados_SelectedIndexChanged">
                                <RowStyle CssClass="GridRow"></RowStyle>
                                <FooterStyle CssClass="GridFooter"></FooterStyle>
                                <PagerStyle CssClass="GridPager"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:CommandField ButtonType="Image" ShowSelectButton="True" SelectImageUrl="~/img/edit.gif" />
                                    <asp:CommandField ButtonType="Image" DeleteImageUrl="~/img/eliminar.gif" ShowDeleteButton="True" />
                                    <asp:BoundField HeaderText="Estado final" DataField="nombre" SortExpression="nombre" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Parametros" DataField="descripcion" SortExpression="descripcion" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Fotos" DataField="fotos" SortExpression="fotos" ItemStyle-HorizontalAlign="Right" />
                                    <asp:TemplateField HeaderText="Requiere factura" SortExpression="oculto">
                                        <ItemTemplate>
                                            <asp:CheckBox runat="server" ID="C" Checked='<%# Eval("factura").ToString()=="1" %>' Enabled="false" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                                <asp:SqlDataSource ID="SEstados" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id"
                                    SelectCommand="SELECT shared.id
                                        ,shared.descripcion
                                        ,shared.parametro2 AS fotos
                                        ,estadof.nombre AS nombre
                                        ,shared.parametro1 AS factura
                                        FROM shared 
                                        LEFT JOIN shared AS estadof ON (estadof.id=shared.nombre)
                                        WHERE shared.nReservado=21 AND shared.szReservado=@marca AND (shared.szReservado!=-1 OR shared.szReservado IS NULL) ORDER BY nombre">
                                    <SelectParameters>
                                        <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <div class="hide" id="trepuestos">
                    <asp:UpdatePanel runat="server" ID="r" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td>Modelo<asp:RequiredFieldValidator ControlToValidate="DModelos" ErrorMessage="Por favor seleccione un modelo." ValidationGroup="repuestos"
	ID="R6" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:DropDownList ID="DModelos" runat="server" DataSourceID="SModelo" CssClass="amc" 
                                            DataTextField="nombre" DataValueField="id" AutoPostBack="true">
                                        </asp:DropDownList>
                                        <asp:SqlDataSource ID="SModelo" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=13 AND parametro1=@marca AND (szReservado IS NULL OR szReservado NOT IN ('-1','-2')) ORDER BY nombre">
                                            <SelectParameters>
                                                <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                            </SelectParameters>
                                        </asp:SqlDataSource></td>
                                </tr>
                                <tr>
                                    <td>Repuesto<asp:RequiredFieldValidator ControlToValidate="DRepuesto" ErrorMessage="Por favor seleccione un modelo."  ValidationGroup="repuestos"
	ID="R7" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:DropDownList ID="DRepuesto" runat="server" DataSourceID="SRepuesto" CssClass="amc" 
                                            DataTextField="nombre" DataValueField="id">
                                        </asp:DropDownList>
                                        <asp:SqlDataSource ID="SRepuesto" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT id,CONCAT(nombre, ' - ', descripcion) AS nombre 
                                                            FROM items 
                                                            WHERE (costo IS NULL OR costo!=1) 
                                                            AND nReservado=@marca 
                                                            AND FIND_IN_SET(@modelo,szReservado)!=0
                                                            ORDER BY nombre">
                                            <SelectParameters>
                                                <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                                <asp:ControlParameter ControlID="DModelos" Name="modelo" PropertyName="SelectedValue" />
                                            </SelectParameters>
                                        </asp:SqlDataSource></td>
                                </tr>
                                <tr>
                                    <td>Obligatorio<asp:RequiredFieldValidator ControlToValidate="DObligatorio" ErrorMessage="Por favor seleccione un repuesto."  ValidationGroup="repuestos"
	ID="R8" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:DropDownList ID="DObligatorio" runat="server" DataSourceID="SRepuesto" CssClass="amc" 
                                            DataTextField="nombre" DataValueField="id">
                                        </asp:DropDownList>
                                        <asp:SqlDataSource ID="SObligatorio" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT id,CONCAT(nombre, ' - ', descripcion) AS nombre 
                                                            FROM items 
                                                            WHERE (costo IS NULL OR costo!=1) 
                                                            AND nReservado=@marca 
                                                            AND FIND_IN_SET(@modelo,szReservado)!=0
                                                            ORDER BY nombre">
                                            <SelectParameters>
                                                <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                                <asp:ControlParameter ControlID="DModelos" Name="modelo" PropertyName="SelectedValue" />
                                            </SelectParameters>
                                        </asp:SqlDataSource></td>
                                </tr>
                                <tr>
                                    <td colspan="2"><asp:ValidationSummary runat="server" ValidationGroup="repuestos" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="right"><asp:Button runat="server" ID="BAceptarR" Text="Aceptar" ValidationGroup="repuestos" onclick="BAceptarR_Click" /> 
                                        <asp:Button runat="server" ID="BCancelarR" CausesValidation="false" Text="Cancelar" onclick="BCancelarR_Click" /></td>
                                </tr>
                            </table>
                            <asp:GridView ID="GRepuestos" runat="server" AutoGenerateColumns="False" 
                                DataSourceID="SRepuestos" EmptyDataText="No se encontraron repuestos" 
                                DataKeyNames="id" AllowSorting="true" 
                                onselectedindexchanged="GRepuestos_SelectedIndexChanged">
                                <RowStyle CssClass="GridRow"></RowStyle>
                                <FooterStyle CssClass="GridFooter"></FooterStyle>
                                <PagerStyle CssClass="GridPager"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:CommandField ButtonType="Image" ShowSelectButton="True" SelectImageUrl="~/img/edit.gif" />
                                    <asp:CommandField ButtonType="Image" DeleteImageUrl="~/img/eliminar.gif" ShowDeleteButton="True" />
                                    <asp:BoundField HeaderText="Modelo" DataField="modelo" SortExpression="modelo" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Repuesto" DataField="repuesto" SortExpression="repuesto" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Obligatorio" DataField="obligatorio" SortExpression="obligatorio" ItemStyle-Wrap="false" />
                                </Columns>
                            </asp:GridView>
                                <asp:SqlDataSource ID="SRepuestos" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id"
                                    SelectCommand="SELECT shared.id
                                        ,modelo.nombre AS modelo
                                        ,repuesto.nombre AS repuesto
                                        ,obligatorio.nombre AS obligatorio
                                        FROM shared 
                                        LEFT JOIN shared AS modelo ON (modelo.id=shared.nombre)
                                        LEFT JOIN items AS repuesto ON (repuesto.id=shared.descripcion)
                                        LEFT JOIN items AS obligatorio ON (obligatorio.id=shared.extra)
                                        WHERE shared.nReservado=29 AND shared.parametro1=@marca AND (shared.szReservado!=-1 OR shared.szReservado IS NULL) ORDER BY modelo">
                                    <SelectParameters>
                                        <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <div class="hide" id="trepuestos2">
                    <asp:UpdatePanel runat="server" ID="U2" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td>Modelo<asp:RequiredFieldValidator ControlToValidate="DModelos2" ErrorMessage="Por favor seleccione un modelo." ValidationGroup="repuestos2"
	ID="R21" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:DropDownList ID="DModelos2" runat="server" DataSourceID="SModelo2" CssClass="amc" 
                                            DataTextField="nombre" DataValueField="id" AutoPostBack="true">
                                        </asp:DropDownList>
                                        <asp:SqlDataSource ID="SModelo2" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=13 AND parametro1=@marca AND (szReservado IS NULL OR szReservado NOT IN ('-1','-2')) ORDER BY nombre">
                                            <SelectParameters>
                                                <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                            </SelectParameters>
                                        </asp:SqlDataSource></td>
                                </tr>
                                <tr>
                                    <td>Estado final<asp:RequiredFieldValidator ControlToValidate="DEstadoF2" ErrorMessage="Por favor seleccione un estado final."  ValidationGroup="repuestos2"
	ID="R22" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:DropDownList ID="DEstadoF2" runat="server" DataSourceID="SEstadoF" CssClass="amc" 
                                            DataTextField="nombre" DataValueField="id">
                                        </asp:DropDownList>
                                        <asp:SqlDataSource ID="SEstadoF" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT id,nombre
                                                            FROM shared 
                                                            WHERE 
                                                            nReservado=14
                                                            AND (szReservado IS NULL OR szReservado!=-1) 
                                                            ORDER BY nombre">
                                        </asp:SqlDataSource></td>
                                </tr>
                                <tr>
                                    <td>Obligatorio<asp:RequiredFieldValidator ControlToValidate="DObligatorio2" ErrorMessage="Por favor seleccione un repuesto."  ValidationGroup="repuestos2"
	ID="R23" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:DropDownList ID="DObligatorio2" runat="server" DataSourceID="SRepuesto3" CssClass="amc" 
                                            DataTextField="nombre" DataValueField="id">
                                        </asp:DropDownList>
                                        <asp:SqlDataSource ID="SRepuesto3" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT id,CONCAT(nombre, ' - ', descripcion) AS nombre 
                                                            FROM items 
                                                            WHERE (costo IS NULL OR costo!=1) 
                                                            AND nReservado=@marca 
                                                            AND FIND_IN_SET(@modelo,szReservado)!=0
                                                            ORDER BY nombre">
                                            <SelectParameters>
                                                <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                                <asp:ControlParameter ControlID="DModelos2" Name="modelo" PropertyName="SelectedValue" />
                                            </SelectParameters>
                                        </asp:SqlDataSource></td>
                                </tr>
                                <tr>
                                    <td colspan="2"><asp:ValidationSummary runat="server" ValidationGroup="repuestos2" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="right"><asp:Button runat="server" ID="BAceptarR2" Text="Aceptar" ValidationGroup="repuestos" onclick="BAceptarR2_Click" /> 
                                        <asp:Button runat="server" ID="BCancelarR2" CausesValidation="false" Text="Cancelar" onclick="BCancelarR2_Click" /></td>
                                </tr>
                            </table>
                            <asp:GridView ID="GRepuestos2" runat="server" AutoGenerateColumns="False" 
                                DataSourceID="SRepuestos2" EmptyDataText="No se encontraron repuestos" 
                                DataKeyNames="id" AllowSorting="true" 
                                onselectedindexchanged="GRepuestos2_SelectedIndexChanged">
                                <RowStyle CssClass="GridRow"></RowStyle>
                                <FooterStyle CssClass="GridFooter"></FooterStyle>
                                <PagerStyle CssClass="GridPager"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:CommandField ButtonType="Image" ShowSelectButton="True" SelectImageUrl="~/img/edit.gif" />
                                    <asp:CommandField ButtonType="Image" DeleteImageUrl="~/img/eliminar.gif" ShowDeleteButton="True" />
                                    <asp:BoundField HeaderText="Modelo" DataField="modelo" SortExpression="modelo" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Estado Final" DataField="estadof" SortExpression="estadof" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Obligatorio" DataField="obligatorio" SortExpression="obligatorio" ItemStyle-Wrap="false" />
                                </Columns>
                            </asp:GridView>
                                <asp:SqlDataSource ID="SRepuestos2" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id"
                                    SelectCommand="SELECT shared.id
                                        ,modelo.nombre AS modelo
                                        ,estadof.nombre AS estadof
                                        ,obligatorio.nombre AS obligatorio
                                        FROM shared 
                                        LEFT JOIN shared AS modelo ON (modelo.id=shared.nombre)
                                        LEFT JOIN shared AS estadof ON (estadof.id=shared.descripcion)
                                        LEFT JOIN items AS obligatorio ON (obligatorio.id=shared.extra)
                                        WHERE shared.nReservado=47 AND shared.parametro1=@marca AND (shared.szReservado!=-1 OR shared.szReservado IS NULL) ORDER BY modelo">
                                    <SelectParameters>
                                        <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <div class="hide" id="tcolores">
                    <asp:UpdatePanel runat="server" ID="l" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td>Modelo<asp:RequiredFieldValidator ControlToValidate="DCModelo" ErrorMessage="Por favor seleccione un modelo." ValidationGroup="colores"
	ID="R9" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:DropDownList ID="DCModelo" runat="server" DataSourceID="SModelo" CssClass="amc" 
                                            DataTextField="nombre" DataValueField="id">
                                        </asp:DropDownList></td>
                                </tr>
                                <tr>
                                    <td>Color<asp:RequiredFieldValidator ControlToValidate="TColor" ErrorMessage="Por favor ingrese un color." ValidationGroup="colores"
	ID="R10" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:TextBox runat="server" ID="TColor"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td colspan="2"><asp:ValidationSummary runat="server" ValidationGroup="colores" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="right"><asp:Button runat="server" ID="BAceptarL" Text="Aceptar" ValidationGroup="colores" onclick="BAceptarL_Click" /> 
                                        <asp:Button runat="server" ID="BCancelarL" CausesValidation="false" Text="Cancelar" onclick="BCancelarL_Click" /></td>
                                </tr>
                            </table>
                            <asp:GridView ID="GColores" runat="server" AutoGenerateColumns="False" 
                                DataSourceID="SColores" EmptyDataText="No se encontraron colores" 
                                DataKeyNames="id" AllowSorting="true" 
                                onselectedindexchanged="GColores_SelectedIndexChanged">
                                <RowStyle CssClass="GridRow"></RowStyle>
                                <FooterStyle CssClass="GridFooter"></FooterStyle>
                                <PagerStyle CssClass="GridPager"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:CommandField ButtonType="Image" ShowSelectButton="True" SelectImageUrl="~/img/edit.gif" />
                                    <asp:CommandField ButtonType="Image" DeleteImageUrl="~/img/eliminar.gif" ShowDeleteButton="True" />
                                    <asp:BoundField HeaderText="Modelo" DataField="modelo" SortExpression="modelo" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Color" DataField="color" SortExpression="color" ItemStyle-Wrap="false" />
                                </Columns>
                            </asp:GridView>
                                <asp:SqlDataSource ID="SColores" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id"
                                    SelectCommand="SELECT shared.id
                                        ,modelo.nombre AS modelo
                                        ,shared.descripcion AS color
                                        FROM shared 
                                        LEFT JOIN shared AS modelo ON (modelo.id=shared.nombre)
                                        WHERE shared.nReservado=30 AND shared.parametro1=@marca AND (shared.szReservado!=-1 OR shared.szReservado IS NULL) ORDER BY modelo">
                                    <SelectParameters>
                                        <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <div class="hide" id="timeis">
                    <asp:UpdatePanel runat="server" ID="i" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td>Modelo<asp:RequiredFieldValidator ControlToValidate="DIModelo" ErrorMessage="Por favor seleccione un modelo." ValidationGroup="imei"
	ID="R11" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:DropDownList ID="DIModelo" runat="server" DataSourceID="SModelo" CssClass="amc" DataTextField="nombre" DataValueField="id">
                                        </asp:DropDownList></td>
                                </tr>
                                <tr>
                                    <td>Patrón IMEI<asp:RequiredFieldValidator ControlToValidate="TIMEI2" ErrorMessage="Por favor ingrese un patrón." ValidationGroup="imei"
	ID="R12" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:TextBox runat="server" ID="TIMEI2"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Probar</td>
                                    <td><asp:TextBox runat="server" ID="TProbarIMEI2"></asp:TextBox></td>
                                    <td id="resultado"></td>
                                </tr>
                                <tr>
                                    <td colspan="2"><asp:ValidationSummary runat="server" ValidationGroup="imei" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="right"><asp:Button runat="server" ID="BAceptarI" Text="Aceptar" ValidationGroup="imei" onclick="BAceptarI_Click" /> 
                                        <asp:Button runat="server" ID="BCancelarI" CausesValidation="false" Text="Cancelar" onclick="BCancelarI_Click" /></td>
                                </tr>
                            </table>
                            <asp:GridView ID="GIMEIs" runat="server" AutoGenerateColumns="False" 
                                DataSourceID="SIMEIs" EmptyDataText="No se encontraron imeis" 
                                DataKeyNames="id" AllowSorting="true" AllowPaging="true" PageSize="50"
                                onselectedindexchanged="GIMEIs_SelectedIndexChanged">
                                <RowStyle CssClass="GridRow"></RowStyle>
                                <FooterStyle CssClass="GridFooter"></FooterStyle>
                                <PagerStyle CssClass="GridPager"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:CommandField ButtonType="Image" ShowSelectButton="True" SelectImageUrl="~/img/edit.gif" />
                                    <asp:CommandField ButtonType="Image" DeleteImageUrl="~/img/eliminar.gif" ShowDeleteButton="True" />
                                    <asp:BoundField HeaderText="Modelo" DataField="modelo" SortExpression="modelo" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Patrón" DataField="patron" SortExpression="patron" ItemStyle-Wrap="false" />
                                </Columns>
                            </asp:GridView>
                                <asp:SqlDataSource ID="SIMEIs" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id"
                                    SelectCommand="SELECT shared.id
                                        ,modelo.nombre AS modelo
                                        ,shared.nombre AS patron
                                        FROM shared 
                                        LEFT JOIN shared AS modelo ON (modelo.id=shared.parametro1)
                                        WHERE shared.nReservado=28 AND modelo.parametro1=@marca AND (shared.szReservado!=-1 OR shared.szReservado IS NULL) ORDER BY modelo">
                                    <SelectParameters>
                                        <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                </asp:PlaceHolder>
            </div>
            <asp:UpdatePanel runat="server" UpdateMode="Always">
                <ContentTemplate>
                    <asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label>
                </ContentTemplate>
            </asp:UpdatePanel>
        </td>
    </tr>
</table>
</asp:Content>