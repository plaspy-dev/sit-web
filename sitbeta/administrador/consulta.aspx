<%@ Page Title="Consultas" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="consulta.aspx.cs" Inherits="administrador_consulta" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<%: Styles.Render("~/css/jms") %>
<%: Scripts.Render("~/js/jms") %>
<script type="text/javascript">
    $(function () {
        $("body").attr("onkeydown", "");
        $("#<%=LUsuarios.ClientID %>,#<%= LGrupos.ClientID %>").multiselect({
            noneSelectedText: "(Ninguno)",
            checkAllText: "Todos",
            uncheckAllText: "Ninguno",
            selectedText: "# seleccionados"
        }).multiselectfilter({ label: "Filtro", placeholder: "Buscar" });
        
        $("#<%= LParametros.ClientID %>").multiselect({
            noneSelectedText: "(Ninguno)",
            checkAllText: "Todos",
            uncheckAllText: "Ninguno",
            selectedText: "# seleccionados"
        });
        
        $("#<%= LMarcas.ClientID %>").multiselect({
            noneSelectedText: "(Ninguna)",
            checkAllText: "Todas",
            uncheckAllText: "Ninguna",
            selectedText: "# seleccionadas"
        });
        $("#<%= LEstados.ClientID %>").multiselect({
            noneSelectedText: "(Ninguno)",
            checkAllText: "Todos",
            uncheckAllText: "Ninguno",
            selectedText: "# seleccionados"
        });
        $("#accordion").accordion({
            autoHeight: false,
            navigation: true,
            collapsible: true,
            active: false
        });
    });
    $inicio(function () {
        $("#bBrowse").click(function () {
            $("#dCampos").dialog({
                modal: false,
                autoOpen: true,
                width: 500,
                position: { my: "left center", at: "left bottom" },
                closeOnEscape: true
            });
            return false;
        });
        var $tablerows = $("#tvariable tr");
        $("#ivariable").keyup(function () {
            if ($(this).val()) {
                $tablerows.hide();
                var data = this.value.split(" ");
                var _rows = $();//an empty jQuery collection
                $.each(data, function(i, v) {
                    _rows= _rows.add($tablerows.filter(":contains('" + v + "')"));
                });
                _rows= _rows.add($(this).parent().parent());
                _rows= _rows.show();
            } else {
                $tablerows.show();
            }
        });
    });
    function st(elemento) {
        $("#<%= TValor.ClientID %>").val(
            $("#<%= TValor.ClientID %>").val() + $(elemento).text());
        return false;
    }
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <table>
        <tr>
            <td style="height: 1px;"><asp:DropDownList runat="server" ID="DTipo" AutoPostBack="true" OnSelectedIndexChanged="DTipo_SelectedIndexChanged" Width="100%">
                </asp:DropDownList></td>
            <td rowspan="2" valign="top">
                <table style="border-collapse: collapse">
                    <tr>
                        <td colspan="5" class="GridHeader"><asp:Label runat="server" ID="LTitulo"></asp:Label></td>
                    </tr>
                    <tr>
                        <td class="px">Nombre<asp:RequiredFieldValidator ControlToValidate="TNombre" ErrorMessage="Por favor ingrese un nombre." 
	ID="R1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                        <td colspan="3"><asp:TextBox runat="server" ID="TNombre" Width="100%"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td valign="top">Consulta<asp:RequiredFieldValidator ControlToValidate="TQuery" ErrorMessage="Por favor ingrese una consulta." 
	ID="R5" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                        <td colspan="3"><asp:TextBox runat="server" ID="TQuery" Rows="10" Width="100%" TextMode="MultiLine" e="1"></asp:TextBox></td>
                    </tr>
                    <asp:PlaceHolder runat="server" ID="PConsulta">
                    <tr>
                        <td>Usuarios</td>
                        <td class="px">
                            <asp:ListBox ID="LUsuarios" runat="server" DataSourceID="SUsuarios" DataTextField="nombre" 
                                DataValueField="id" AppendDataBoundItems="true" CssClass="amc" SelectionMode="Multiple" Height="20px" EnableViewState="false">
                            </asp:ListBox>
                            <asp:SqlDataSource ID="SUsuarios" runat="server" 
                                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                SelectCommand="SELECT id, nombre FROM usuarios WHERE usuarios.estado IS NULL OR usuarios.estado!=-1 ORDER BY nombre" >
                            </asp:SqlDataSource>
                        </td>
                        <td class="px">Grupos</td>
                        <td>
                            <asp:ListBox ID="LGrupos" runat="server" DataSourceID="SGrupos" DataTextField="nombre" DataValueField="id" 
                                AppendDataBoundItems="true" CssClass="amc" SelectionMode="Multiple" Height="20px">
                                <asp:ListItem Text="Administrador" Value="0"></asp:ListItem>
                            </asp:ListBox>
                            <asp:SqlDataSource ID="SGrupos" runat="server" 
                                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                SelectCommand="SELECT id, nombre FROM grupocc ORDER BY nombre" >
                            </asp:SqlDataSource>
                        </td>
                    </tr>
                    <tr>
                        <td>Parametros</td>
                        <td><asp:ListBox runat="server" ID="LParametros" CssClass="amc" SelectionMode="Multiple" Height="20px"></asp:ListBox></td>
                    </tr>
                    </asp:PlaceHolder>
                    <asp:PlaceHolder runat="server" ID="PClaims">
                    <tr>
                        <td>Marcas</td>
                        <td class="px"><asp:ListBox runat="server" ID="LMarcas" DataSourceID="SMarcas" CssClass="amc" SelectionMode="Multiple" Height="20px"
                                DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true"></asp:ListBox>
                                <asp:SqlDataSource ID="SMarcas" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    SelectCommand="SELECT id AS id, nombre FROM shared WHERE nReservado=6 AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre">
                                </asp:SqlDataSource></td>
                        <asp:PlaceHolder runat="server" ID="PEstado">
                        <td class="nw px">Estado Final</td>
                        <td class="px"><asp:ListBox runat="server" ID="LEstados" DataSourceID="SEstados" CssClass="amc" SelectionMode="Multiple" Height="20px"
                                DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true"></asp:ListBox>
                                <asp:SqlDataSource ID="SEstados" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    SelectCommand="SELECT id AS id, nombre FROM shared WHERE nReservado=14 AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre">
                                </asp:SqlDataSource></td>
                        </asp:PlaceHolder>
                    </tr>
                    </asp:PlaceHolder>
                    <tr>
                        <td colspan="5">
                            <asp:UpdatePanel runat="server" ID="U" UpdateMode="Conditional">
                            <ContentTemplate>
                                <table style="border-collapse: collapse;">
                                    <tr>
                                        <td colspan="2" class="GridHeader"><asp:RadioButton runat="server" ID="RCampo" Checked="true" Text="Campos" AutoPostBack="true" OnCheckedChanged="RCampo_CheckedChanged" /></td>
                                        <td colspan="4" class="GridHeader"><asp:RadioButton runat="server" ID="RExtra" Text="Atributos" AutoPostBack="true" OnCheckedChanged="RExtra_CheckedChanged" /></td>
                                    </tr>
                                    <asp:PlaceHolder runat="server" ID="PColumnas">
                                    <tr>
                                        <td colspan="6" class="tdl tdr">
                                            <asp:GridView ID="GColumnas" runat="server" AutoGenerateColumns="False" EmptyDataText="No se encontraron columnas" 
                                                Width="100%" OnSelectedIndexChanged="GColumnas_SelectedIndexChanged" OnRowDeleting="GColumnas_RowDeleting">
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
                                                <asp:TemplateField HeaderText="#" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Titulo" DataField="Titulo" ItemStyle-Wrap="false" />
                                                <asp:BoundField HeaderText="Valor" DataField="Valor" ItemStyle-Width="100%" />
                                                <asp:BoundField HeaderText="Tipo" DataField="Tipo" />
                                            </Columns>
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="6" class="tdl tdr">&nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td class="tdl px" valign="top">Titulo<asp:RequiredFieldValidator ControlToValidate="TTitulo" ErrorMessage="Por favor ingrese un titulo de la columna." 
	                ID="R2" runat="server" Display="Dynamic" ValidationGroup="add" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                        <td class="px" valign="top"><asp:TextBox runat="server" ID="TTitulo"></asp:TextBox></td>
                                        <td class="px" valign="top" rowspan="2">Valor</td>
                                        <td rowspan="2" colspan="2" valign="top"><asp:TextBox runat="server" Height="45" ID="TValor" Width="100%" TextMode="MultiLine" e="1"></asp:TextBox></td>
                                        <td class="tdr px" valign="top" rowspan="2"><input type="button" id="bBrowse" value="..." /></td>
                                    </tr>
                                    <tr>
                                        <td class="tdl">CssClass</td>
                                        <td><asp:TextBox runat="server" ID="TCssClass"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="tdl">Posición</td>
                                        <td valign="top"><asp:TextBox runat="server" ID="TNumero" CssClass="entero"></asp:TextBox></td>
                                        <td valign="top">Tipo</td>
                                        <td valign="top"><asp:DropDownList runat="server" ID="DTipoA"></asp:DropDownList></td>
                                        <td><asp:CheckBox runat="server" Checked="true" ID="CEncode" Text="HTMLEncode" /><br />
                                            <asp:CheckBox runat="server" ID="CVisible" Checked="true" Text="Visible" /><br />
                                            <asp:CheckBox runat="server" ID="CVisiblePrint" Checked="false" Text="Visible solo en impresión" /></td>
                                        <td class="tdr"></td>
                                    </tr>
                                    </asp:PlaceHolder>
                                    <asp:PlaceHolder runat="server" ID="PExtra" Visible="false">
                                    <tr>
                                        <td colspan="6" class="tdl tdr">
                                            <asp:GridView ID="GExtra" runat="server" AutoGenerateColumns="False" EmptyDataText="No se encontraron columnas" 
                                                Width="100%" OnRowDeleting="GExtra_RowDeleting" OnSelectedIndexChanged="GExtra_SelectedIndexChanged" DataKeyNames="Key">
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
                                                    <asp:BoundField HeaderText="Titulo" DataField="Key" ItemStyle-Wrap="false" />
                                                    <asp:BoundField HeaderText="Valor" DataField="Value" ItemStyle-Width="100%" />
                                                </Columns>
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="6" class="tdl tdr">&nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td class="tdl px" valign="top">Titulo<asp:RequiredFieldValidator ControlToValidate="TETitulo" ErrorMessage="Por favor ingrese un titulo del atributo." 
	                ID="R3" runat="server" Display="Dynamic" ValidationGroup="add" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                        <td class="px" valign="top"><asp:TextBox runat="server" ID="TETitulo"></asp:TextBox></td>
                                        <td class="px" valign="top">Valor</td>
                                        <td colspan="2"><asp:TextBox runat="server" ID="TEValor" Width="100%" TextMode="MultiLine" e="1"></asp:TextBox></td>
                                        <td class="tdr px"></td>
                                    </tr>
                                    </asp:PlaceHolder>
                                    <tr>
                                        <td colspan="6" class="tdl tdb tdr" style="text-align: right;">
                                            <asp:Button runat="server" ID="BAgregar" Text="Agregar" OnClick="BAgregar_Click" ValidationGroup="add" /> <asp:Button runat="server" ID="BCancelarE" 
                                                Text="Cancelar" OnClick="BCancelarE_Click" CausesValidation="false" />
                                        </td>
                                    </tr>
                                </table>
                             </ContentTemplate>
                             </asp:UpdatePanel>   
                        </td>
                    </tr>
                    <tr>
                        <td colspan="5">
                            <div id="accordion">
                                <h3><a href="#">Archivo<asp:RequiredFieldValidator ControlToValidate="FUpload" ErrorMessage="Por favor seleccione un archivo." 
	                                    ID="R4" ValidationGroup="file" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></a></h3>
                                <div class="hidet">
                                    <asp:FileUpload runat="server" ID="FUpload" />
                                    <asp:Button runat="server" ID="BUpload" Text="Subir" ValidationGroup="file" OnClick="BUpload_Click" />
                                    <asp:Button runat="server" ID="BDescargar" CausesValidation="false" Visible="false" Text="Descargar" OnClick="BDescargar_Click"></asp:Button>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="5">
                            <asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label>
                            <asp:ValidationSummary runat="server" ValidationGroup="add" ID="Va" />
                            <asp:ValidationSummary runat="server" ID="V" />
                        </td>
                    </tr>
                    <tr>
                        <td>&nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Button runat="server" ID="BDelete" Visible="false" Text="Eliminar" CausesValidation="false" OnClick="BDelete_Click" OnClientClick="return confirm('¿Esta seguro de eliminar la consulta esta acción no se puede deshacer?');" />
                        </td>
                        <td colspan="4" style="text-align:right">
                            <asp:Button runat="server" ID="BAceptar" Text="Aceptar" OnClick="BAceptar_Click" /> <asp:Button runat="server" ID="BCancelar" 
                                Text="Cancelar" CausesValidation="false" OnClick="BCancelar_Click" />
                        </td>
                    </tr>
                </table>
                <div id="dCampos" title="Campos" class="hidet">
                    <div style="overflow-y: scroll; height: 400px;">
                        <asp:Repeater runat="server" ID="R">
                            <HeaderTemplate><table id="tvariable" class="tgrid" style="width:100%">
                                <tr>
                                    <td>Filtro</td>
                                    <td><input type="text" id="ivariable" style="float:right" /></td>
                                </tr>
                                </HeaderTemplate>
                            <FooterTemplate></table></FooterTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td class="px nw"><a href="javascript:void(0)" onclick="st(this)"><%# Eval("Nombre") %></a></td>
                                    <td style="width: 100%"><%# Eval("Descripcion")%></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </td>
        </tr>
        <tr>
            <td valign="top">
                <asp:ListBox AutoPostBack="true" runat="server" ID="LPlanilla" DataTextField="Nombre" 
                    DataValueField="Id" OnSelectedIndexChanged="LPlanilla_SelectedIndexChanged"
                    CssClass="amc" Height="450">
                </asp:ListBox>
            </td>
        </tr>
    </table>
</asp:Content>