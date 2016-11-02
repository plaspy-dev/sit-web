<%@ Page Title="Repuestos" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="repuestos.aspx.cs" Inherits="administrador_repuestos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<%: Styles.Render("~/css/jms") %>
<%: Scripts.Render("~/js/jms") %>
<style type="text/css">
.d
{
    width: 400px;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
}
</style>
<script type="text/javascript">
    $inicio(function() {
        $("#<%= LRepuestos.ClientID %>,#<%= LModelos.ClientID %>").multiselect({
            noneSelectedText: "(Ninguno)",
            checkAllText: "Todos",
            uncheckAllText: "Ninguno",
            selectedText: "# seleccionados"
        });

        $("#<%= TNombre.ClientID %>").autocomplete({
            source: function(request, response) {
                $.ajax({
                    url: "../webservices/servicios.asmx/GetRepuestos",
                    data: "{ 'm': '<%= TrModelos.SelectedValue %>', 'q': '" + request.term + "' }",
                    dataType: "json",
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    dataFilter: function(data) { return data; },
                    success: function(data) {
                        response($.map(data.d, function(item) {
                            return {
                                value: item.value, label: item.item
                            }
                        }))
                    },
                    error: function(XMLHttpRequest, textStatus, errorThrown) {
                        alert(textStatus);
                    }
                });
            },
            minLength: 3,
            select: function(event, ui) {
                $.goURL("m=<%= TrModelos.SelectedValue %>&it=" + ui.item.value);
                return false;
            }
        });
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <table>
        <tr>
            <td valign="top">
                <asp:TreeView ID="TrModelos" runat="server" ImageSet="Arrows" 
                    OnTreeNodePopulate="PopulateNode">
                    <ParentNodeStyle Font-Bold="False" />
                    <HoverNodeStyle Font-Underline="True" ForeColor="#5555DD" />
                    <SelectedNodeStyle Font-Underline="True" ForeColor="#5555DD" HorizontalPadding="0px" VerticalPadding="0px" />
                    <NodeStyle/>
                </asp:TreeView>
            </td>
            <asp:PlaceHolder runat="server" ID="PRepuesto" Visible="false">
            <td valign="top">
                <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                <table>
                    <tr>
                        <td>Nombre<asp:RequiredFieldValidator ControlToValidate="TNombre" ErrorMessage="Por favor ingrese un nombre." 
	ID="R4" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                        <td><asp:TextBox runat="server" ID="TNombre"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Descripción<asp:RequiredFieldValidator ControlToValidate="TDescripcion" ErrorMessage="Por favor ingrese una descripción." 
	ID="R1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                        <td><asp:TextBox runat="server" ID="TDescripcion"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Código</td>
                        <td><asp:TextBox runat="server" ID="TCodigo"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Ubicación</td>
                        <td><asp:TextBox runat="server" ID="TUbicacion"></asp:TextBox></td>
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
                                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=46 AND szReservado IS NULL ORDER BY nombre">
                            </asp:SqlDataSource></td>
                    </tr>
                    <tr>
                        <td>Valor<asp:RegularExpressionValidator ControlToValidate="TValor" ValidationExpression="^\$[+-]?[0-9]{1,3}(?:,?[0-9]{3})*(?:\.[0-9]{2})?$" ID="RDecimal" runat="server" 
	                                    ErrorMessage="Por favor ingrese un numero decimal." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator></td>
                        <td><asp:TextBox runat="server" ID="TValor" CssClass="dinero"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Id UNOE</td>
                        <td>
                            <asp:TextBox runat="server" CssClass="entero" ID="TIdUNOE"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>Modelos</td>
                        <td>
                        <asp:ListBox ID="LModelos" runat="server" DataSourceID="SModelos" CssClass="amc" SelectionMode="Multiple" Height="20px"
                            DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true"></asp:ListBox>
                            <asp:SqlDataSource ID="SModelos" runat="server" 
                                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=13 AND parametro1=@marca AND (szReservado IS NULL OR szReservado NOT IN ('-1','-2')) ORDER BY nombre">
                                <SelectParameters>
                                    <asp:Parameter Name="marca" />
                                </SelectParameters>
                            </asp:SqlDataSource></td>
                    </tr>
                    <tr>
                        <td>Repuestos compatibles</td>
                        <td>
                            <asp:ListBox ID="LRepuestos" runat="server" DataSourceID="SRepuestoC" CssClass="amc" SelectionMode="Multiple" Height="20px"
                                DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true"></asp:ListBox>
                                <asp:SqlDataSource ID="SRepuestoC" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    SelectCommand="SELECT id, nombre
                                            FROM items 
                                            WHERE 
                                            szReservado!=-1
                                            AND nReservado=@marca
                                            ORDER BY nombre">
                                    <SelectParameters>
                                        <asp:Parameter Name="marca" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <div style="max-height: 200px; overflow: auto;">
                                <asp:GridView ID="GCodigoCCT" runat="server" AutoGenerateColumns="False" DataSourceID="SCodigoCCT" DataKeyNames="id" Visible="true">
                                    <RowStyle CssClass="GridRow"></RowStyle>
                                    <FooterStyle CssClass="GridFooter"></FooterStyle>
                                    <PagerStyle CssClass="GridPager"></PagerStyle>
                                    <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                    <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                    <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                    <Columns>
                                        <asp:BoundField DataField="modelo" HeaderText="Modelo" SortExpression="modelo" ItemStyle-Wrap="false" />
                                        <asp:TemplateField HeaderText="Código CCT">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="C" Text='<%# Eval("codigo").ToString() %>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <asp:SqlDataSource ID="SCodigoCCT" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    SelectCommand="SELECT id, nombre AS modelo, codigocct.codigo
                                            FROM shared 
                                            LEFT JOIN codigocct ON (codigocct.item=@item AND codigocct.modelo=shared.id)
                                            WHERE FIND_IN_SET(id,@modelos) 
                                            ORDER BY modelo">
                                    <SelectParameters>
                                        <asp:Parameter Name="item" />
                                        <asp:Parameter Name="modelos" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td><asp:CheckBox runat="server" ID="CInventario" Text="Inventario" Checked="true" /></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td><asp:CheckBox runat="server" ID="COculto" Text="Oculto" /></td>
                    </tr>
                    <tr>
                        <td colspan="2"><asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label><asp:ValidationSummary runat="server" /></td>
                    </tr>
                    <tr>
                        <td colspan="2" align="right">
                            <asp:Button runat="server" ID="BAceptar" Text="Aceptar" 
                                onclick="BAceptar_Click" />&nbsp;<asp:Button runat="server" ID="BCancelar" Text="Cancelar" 
                                CausesValidation="false" onclick="BCancelar_Click" />
                        </td>
                    </tr>
                </table>
                <asp:GridView ID="GRepuestos" runat="server" AutoGenerateColumns="False" 
                    DataSourceID="SRepuestos" EmptyDataText="No se encontraron repuestos" Width="100%"
                    AllowSorting="true" DataKeyNames="id" AllowPaging="true" PageSize="50"
                    onselectedindexchanged="GRepuestos_SelectedIndexChanged" Visible="true">
                    <RowStyle CssClass="GridRow"></RowStyle>
                    <FooterStyle CssClass="GridFooter"></FooterStyle>
                    <PagerStyle CssClass="GridPager"></PagerStyle>
                    <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                    <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                    <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                    <Columns>
		                <asp:TemplateField ItemStyle-CssClass="px">
	                        <ItemTemplate><asp:LinkButton runat="server" ID="S" CssClass="btn btn-success btn-xs" CausesValidation="False" CommandName="Select" ToolTip="Editar"><i class="fa fa-edit"></i></asp:LinkButton></ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField ItemStyle-CssClass="px">
	                        <ItemTemplate><asp:LinkButton runat="server" ID="D" CssClass="btn btn-danger btn-xs" CausesValidation="False" CommandName="Delete" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton></ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="nombre" HeaderText="Nombre" SortExpression="nombre" ItemStyle-Wrap="false" >
<ItemStyle Wrap="False"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField DataField="codigo" HeaderText="Código" SortExpression="codigo" 
                            ItemStyle-Wrap="false" >
<ItemStyle Wrap="False"></ItemStyle>
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="Descripción" SortExpression="descripcion" ItemStyle-Width="100%">
                            <ItemTemplate>
                                <div class="d"><%# Eval("descripcion") %></div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="grupo" HeaderText="Grupo" SortExpression="grupo" ItemStyle-Wrap="false" >
<ItemStyle Wrap="False"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField DataField="ubicacion" HeaderText="Ubicación" SortExpression="ubicacion" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="valor" HeaderText="Valor" SortExpression="valor" 
                            DataFormatString="{0:C0}" ItemStyle-HorizontalAlign="Right" 
                            ItemStyle-Wrap="false" >
<ItemStyle HorizontalAlign="Right" Wrap="False"></ItemStyle>
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="Oculto" SortExpression="costo" ItemStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <asp:CheckBox runat="server" ID="C" Enabled="false" Checked='<%# Eval("costo").ToString()=="1" %>' />
                            </ItemTemplate>
<ItemStyle HorizontalAlign="Right"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Inventario" SortExpression="omitirinventario" ItemStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <asp:CheckBox runat="server" ID="I" Enabled="false" Checked='<%# Eval("omitirinventario").ToString()!="1" %>' />
                            </ItemTemplate>
<ItemStyle HorizontalAlign="Right"></ItemStyle>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                    <asp:SqlDataSource ID="SRepuestos" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        DeleteCommand="UPDATE items SET szReservado='-1' WHERE id=@id;"
                        SelectCommand="SELECT items.id, items.nombre 
                                ,items.codigo,items.descripcion,items.valor,items.ubicacion,items.costo
                                ,grupo.nombre AS grupo,items.omitirinventario
                                FROM items 
                                LEFT JOIN shared AS grupo ON (grupo.id=items.grupo)
                                WHERE 
                                items.szReservado!=-1
                                AND (items.nReservado=@marca OR FIND_IN_SET(@marca,items.szReservado)!=0)
                                ORDER BY nombre">
                        <SelectParameters>
                            <asp:ControlParameter ControlID="TrModelos" Name="marca" PropertyName="SelectedValue" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            </asp:PlaceHolder>
        </tr>
    </table>
</asp:Content>