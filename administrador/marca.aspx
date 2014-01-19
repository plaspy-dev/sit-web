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
</style>
<script type="text/javascript">
    $(function() {
    $("#tmarcas").tabs();
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<table>
    <tr>
        <td valign="top">
            <asp:ListBox ID="LMarcas" runat="server" DataSourceID="SMarcas" 
                DataTextField="nombre" DataValueField="id" Height="450px" AutoPostBack="true" 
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
                    <li><a href="#tcodigos">Códigos de reparación</a></li>
                    <li><a href="#testadosf">Estados finales</a></li>
                    <li><a href="#tubicacion">Ubicaciones</a></li>
                    <li><a href="#trepuestos">Repuestos obligatorios</a></li>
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
	ID="RequiredFieldValidator4" runat="server" Display="Dynamic" SetFocusOnError="true" ValidationGroup="marca">*</asp:RequiredFieldValidator></td>
                                    <td><asp:TextBox runat="server" ID="TNombre"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>IMEI</td>
                                    <td><asp:TextBox runat="server" ID="TIMEI"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Probar</td>
                                    <td><asp:TextBox runat="server" ID="TProbarIMEI"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Estado final</td>
                                    <td><asp:TextBox runat="server" ID="TEstadoFinal"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Probar</td>
                                    <td><asp:TextBox runat="server" ID="TProbarEstadoFinal"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Propiedades</td>
                                    <td><asp:TextBox runat="server" ID="TPropiedades"></asp:TextBox></td>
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
                <div id="tmodelo">
                    <asp:UpdatePanel runat="server" ID="o" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td>Nombre<asp:RequiredFieldValidator ControlToValidate="TModelo" ValidationGroup="modelo" ErrorMessage="Por favor ingrese un nombre." 
	ID="RequiredFieldValidator1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:TextBox runat="server" ID="TModelo"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Referencia comercial</td>
                                    <td><asp:TextBox runat="server" ID="TReferencia"></asp:TextBox></td>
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
                                DataKeyNames="id" AllowSorting="true" 
                                onselectedindexchanged="GModelos_SelectedIndexChanged">
                                <RowStyle CssClass="GridRow"></RowStyle>
                                <FooterStyle CssClass="GridFooter"></FooterStyle>
                                <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:CommandField ButtonType="Image" ShowSelectButton="True" SelectImageUrl="~/img/edit.gif" />
                                    <asp:CommandField ButtonType="Image" DeleteImageUrl="~/img/eliminar.gif" ShowDeleteButton="True" />
                                    <asp:BoundField HeaderText="Modelo" DataField="nombre" SortExpression="nombre" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Referencia comercial" DataField="descripcion" SortExpression="descripcion" ItemStyle-Wrap="false" />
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
                                    SelectCommand="SELECT id, nombre,descripcion 
                                        ,CAST(extra AS UNSIGNED) AS valor
                                        ,szReservado='-2' AS oculto
                                        FROM shared WHERE nReservado=13 AND parametro1=@marca AND szReservado!=-1 ORDER BY nombre">
                                    <SelectParameters>
                                        <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <div id="tsintoma">
                    <asp:UpdatePanel runat="server" ID="s" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td>Sintoma<asp:RequiredFieldValidator ControlToValidate="TSintoma" ErrorMessage="Por favor ingrese un sintoma." ValidationGroup="sintoma"
	    ID="RequiredFieldValidator2" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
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
                                <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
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
                <div id="tcodigos">
                    <asp:UpdatePanel runat="server" ID="c" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td>Código<asp:RequiredFieldValidator ControlToValidate="TCodigo" ErrorMessage="Por favor ingrese un código." ValidationGroup="codigo"
	        ID="RequiredFieldValidator3" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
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
                                    <td>Estado final</td>
                                    <td><asp:DropDownList ID="DCEstadoF" runat="server" DataSourceID="SEstado" CssClass="anchomaxcombo" AppendDataBoundItems="true"
                                            DataTextField="nombre" DataValueField="id">
                                            <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:SqlDataSource ID="SEstado" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT nombre,id,descripcion,parametro1,szReservado,extra FROM shared WHERE 
                                                    nReservado=14  
                                                    AND (szReservado NOT LIKE -1 OR szReservado IS NULL) 
                                                    ORDER BY nombre">
                                        </asp:SqlDataSource></td>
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
                                DataKeyNames="id" AllowSorting="true" 
                                onselectedindexchanged="GCodigos_SelectedIndexChanged">
                                <RowStyle CssClass="GridRow"></RowStyle>
                                <FooterStyle CssClass="GridFooter"></FooterStyle>
                                <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:CommandField ButtonType="Image" ShowSelectButton="True" SelectImageUrl="~/img/edit.gif" />
                                    <asp:CommandField ButtonType="Image" DeleteImageUrl="~/img/eliminar.gif" ShowDeleteButton="True" />
                                    <asp:BoundField HeaderText="Código" DataField="nombre" SortExpression="nombre" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Descripción" DataField="descripcion" SortExpression="descripcion" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Nivel de reparación" DataField="nivel" SortExpression="nivel" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
                                    <asp:BoundField HeaderText="Código de servicio" DataField="extra" SortExpression="extra" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Estado final" DataField="estadof" SortExpression="estadof" ItemStyle-Wrap="false" />
                                </Columns>
                            </asp:GridView>
                                <asp:SqlDataSource ID="SCodigos" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id"
                                    SelectCommand="SELECT shared.id
                                        ,SUBSTRING_INDEX(shared.descripcion, '?', 1) AS descripcion
                                        ,IF(LOCATE('?',shared.descripcion)=0, '', SUBSTRING_INDEX(shared.descripcion, '?', -1)) AS nivel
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
                <div id="testadosf">
                    <asp:UpdatePanel runat="server" ID="e" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td>Estado final<asp:RequiredFieldValidator ControlToValidate="DEEstadoF" ErrorMessage="Por favor seleccione un estado."  ValidationGroup="estado"
	ID="RequiredFieldValidator5" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:DropDownList ID="DEEstadoF" runat="server" DataSourceID="SEstado" CssClass="anchomaxcombo" AppendDataBoundItems="true"
                                            DataTextField="nombre" DataValueField="id">
                                            <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                                        </asp:DropDownList></td>
                                </tr>
                                <tr>
                                    <td>Parametros</td>
                                    <td><asp:TextBox runat="server" ID="TEParametros"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Probar</td>
                                    <td><asp:TextBox runat="server" ID="TEPruebaParametros"></asp:TextBox></td>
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
                                <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:CommandField ButtonType="Image" ShowSelectButton="True" SelectImageUrl="~/img/edit.gif" />
                                    <asp:CommandField ButtonType="Image" DeleteImageUrl="~/img/eliminar.gif" ShowDeleteButton="True" />
                                    <asp:BoundField HeaderText="Estado final" DataField="nombre" SortExpression="nombre" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Parametros" DataField="descripcion" SortExpression="descripcion" ItemStyle-Wrap="false" />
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
                <div id="tubicacion">
                    <asp:UpdatePanel runat="server" ID="u" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td></td>
                                    <td></td>
                                </tr>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <div id="trepuestos">
                    <asp:UpdatePanel runat="server" ID="r" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td></td>
                                    <td></td>
                                </tr>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <div id="tcolores">
                    <asp:UpdatePanel runat="server" ID="l" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td></td>
                                    <td></td>
                                </tr>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <div id="timeis">
                    <asp:UpdatePanel runat="server" ID="i" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td></td>
                                    <td></td>
                                </tr>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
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