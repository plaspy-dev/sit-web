<%@ Page Title="Usuarios" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="usuario.aspx.cs" Inherits="administrador_usuario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<%: Styles.Render("~/css/jms") %>
<%: Scripts.Render("~/js/jms") %>
<script type="text/javascript">
    $(function() {
        $("#<%=LEstadosCall.ClientID %>,#<%= LCACs.ClientID %>").multiselect({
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
        $("#<%= CTodosLosDias.ClientID %>").change(function() {
            $("#tdia").toggle(!$(this).is(':checked'));
        }).change();
        $("#aCopiar").click(function() {
            var hasta = $(this).parent().prev().children();
            var desde = $(hasta).parent().prev().children();
            $(".desde").val(desde.val());
            $(".hasta").val(hasta.val());
            return false;
        });

        $("#<%= TNombres.ClientID %>").autocomplete({
            source: function(request, response) {
                $.ajax({
                    url: "../webservices/servicios.asmx/GetUsuarios",
                    data: "{ 'q': '" + request.term + "', g:null }",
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
                $.goURL("uid=" + ui.item.value);
                return false;
            }
        });
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <table style="border-collapse: collapse">
        <tr>
            <td>
                Nombres<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                    ControlToValidate="TNombres" Display="Dynamic" 
                    ErrorMessage="Por favor ingrese un nombre." SetFocusOnError="True">*</asp:RequiredFieldValidator>
            </td>
            <td>
                <asp:TextBox ID="TNombres" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>
                Usuario<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                    ControlToValidate="TUsuario" Display="Dynamic" 
                    ErrorMessage="Por favor ingrese un usuario." SetFocusOnError="True">*</asp:RequiredFieldValidator></td>
            <td>
                <asp:TextBox ID="TUsuario" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>Documento<asp:RequiredFieldValidator ControlToValidate="TDocumento" ErrorMessage="Por favor ingrese un documento."
	ID="RequiredFieldValidator4" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
            <td><asp:TextBox runat="server" ID="TDocumento"></asp:TextBox></td>
        </tr>
        <tr>
            <td>
                Grupo<asp:RequiredFieldValidator ControlToValidate="DGrupos" ErrorMessage="Por favor seleccione un grupo." InitialValue="-1"
	ID="RequiredFieldValidator5" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
            <td>
                <asp:DropDownList ID="DGrupos" runat="server" DataSourceID="SGrupos" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" CssClass="amc">
                    <asp:ListItem Text="(Ninguno)" Value="-1"></asp:ListItem>
                    <asp:ListItem Text="Administrador" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SGrupos" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM grupocc ORDER BY nombre" >
            </asp:SqlDataSource>
            </td>
        </tr>
        <tr>
            <td>CAC Principal<asp:RequiredFieldValidator ControlToValidate="DCAC" ErrorMessage="Por favor seleccione un CAC."  InitialValue="0"
	ID="RequiredFieldValidator3" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
            <td><asp:DropDownList ID="DCAC" runat="server" DataSourceID="SCAC" CssClass="amc"
                DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                <asp:ListItem Text="(Ninguno)" Value="0"></asp:ListItem>
            </asp:DropDownList>
            <asp:SqlDataSource ID="SCAC" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=5 AND (szReservado!=-1 OR szReservado IS NULL) AND (extra IS NULL OR extra!=-1) ORDER BY nombre">
            </asp:SqlDataSource></td>
        </tr>
        <tr>
            <td class="nw">Almacén Zona Franca</td>
            <td>
                <asp:DropDownList ID="DLaboratorio" runat="server" DataSourceID="SLaboratorio" CssClass="anchomaxcombo" 
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SLaboratorio" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=66 AND szReservado IS NULL ORDER BY nombre">
                </asp:SqlDataSource>
            </td>
        </tr>
        <tr>
            <td>CACs Adicionales</td>
            <td><asp:ListBox ID="LCACs" runat="server" DataSourceID="SCAC" CssClass="amc" SelectionMode="Multiple" Height="20px"
                DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true"></asp:ListBox></td>
        </tr>
        <tr>
            <td>Estados Call Center</td>
            <td>
            <asp:ListBox runat="server" ID="LEstadosCall" DataSourceID="SEstadosCall" CssClass="amc" SelectionMode="Multiple" Height="20px"
                DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true"></asp:ListBox>
                <asp:SqlDataSource ID="SEstadosCall" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id AS id, nombre FROM shared WHERE nReservado IN (14,25) AND (szReservado IS NULL OR szReservado!=-1) AND id IN (@estados) ORDER BY nombre">
                </asp:SqlDataSource></td>
        </tr>
        <tr>
            <td>Marcas (Solo fabricantes)</td>
            <td><asp:ListBox runat="server" ID="LMarcas" DataSourceID="SMarcas" CssClass="amc" SelectionMode="Multiple" Height="20px"
                DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true"></asp:ListBox>
                <asp:SqlDataSource ID="SMarcas" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id AS id, nombre FROM shared WHERE nReservado=6 AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre">
                </asp:SqlDataSource></td>
        </tr>
        <tr>
            <td>Expira<asp:RequiredFieldValidator ControlToValidate="TExpira" ErrorMessage="Por favor ingrese una fecha de expiración de la cuenta." 
	ID="RequiredFieldValidator6" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
            <td><asp:TextBox runat="server" ID="TExpira" CssClass="fecha"></asp:TextBox></td>
        </tr>
        <tr>
            <td></td>
            <td class="nowrap"><asp:CheckBox runat="server" ID="CExpira" Text="La contraseña expira cada " Checked="true" /><asp:TextBox runat="server" ID="TDiasExpiracion" CssClass="entero" Width="20px" Text="30"></asp:TextBox> días</td>
        </tr>
        <tr>
            <td></td>
            <td><asp:CheckBox runat="server" ID="CCambiar" Text="El usuario debe cambiar la contraseña en el proximo inicio de sesión" Checked="true" /></td>
        </tr>
        <tr>
            <td></td>
            <td><asp:CheckBox runat="server" ID="CArchivo" Text="Consultar archivo" /></td>
        </tr>
        <tr>
            <td></td>
            <td><asp:CheckBox runat="server" ID="CEquipo" Text="Permitir registrar un nuevo equipo."/></td>
        </tr>
        <tr>
            <td></td>
            <td>
                <asp:GridView ID="GEquipos" runat="server" AutoGenerateColumns="False" 
                    onrowdeleting="GEquipos_RowDeleting" DataKeyNames="autId">
                <RowStyle CssClass="GridRow"></RowStyle>
                <FooterStyle CssClass="GridFooter"></FooterStyle>
                <PagerStyle CssClass="GridPager"></PagerStyle>
                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                <Columns>
                    <asp:TemplateField ItemStyle-CssClass="px">
	                    <ItemTemplate><asp:LinkButton runat="server" ID="D" CssClass="btn btn-danger btn-xs" CausesValidation="False" CommandName="Delete" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton></ItemTemplate>
                    </asp:TemplateField>
		            <asp:BoundField DataField="OSFull" HeaderText="Sistema operativo" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
		            <asp:BoundField DataField="BrowserFull" HeaderText="Navegador" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
		            <asp:BoundField DataField="IP" HeaderText="IP" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
		            <asp:BoundField DataField="Fecha" HeaderText="Último acceso" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
                </Columns>
                </asp:GridView>
            </td>
        </tr>
        <tr>
            <td>
                Contraseña<asp:RequiredFieldValidator ID="RContrasena" runat="server" 
                    ControlToValidate="TContrasena" Display="Dynamic" 
                    ErrorMessage="Por favor ingrese una contraseña." SetFocusOnError="True">*</asp:RequiredFieldValidator></td>
            <td>
                <asp:TextBox ID="TContrasena" TextMode="Password" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>
                Confirmar contraseña<asp:CompareValidator ID="CompareValidator1" runat="server" 
                    ControlToCompare="TContrasena" ControlToValidate="TConfirmar" Display="Dynamic" 
                    ErrorMessage="Las contraseñas no coinciden." SetFocusOnError="True">*</asp:CompareValidator></td>
            <td>
                <asp:TextBox ID="TConfirmar" TextMode="Password" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td></td>
            <td><asp:CheckBox runat="server" ID="CEscritorio" Text="Bloquear usuario de escritorio" Visible="false" /></td>
        </tr>
        <asp:PlaceHolder runat="server" ID="PVersion" Visible="false">
        <tr>
            <td>Versión</td>
            <td><asp:DropDownList runat="server" ID="DVersion">
                <asp:ListItem Text="Final" Value=""></asp:ListItem>
                <asp:ListItem Text="Beta" Value="1"></asp:ListItem>
                <asp:ListItem Text="Ambas" Value="2"></asp:ListItem>
            </asp:DropDownList></td>
        </tr>
        </asp:PlaceHolder>
        <tr>
            <td><asp:HyperLink runat="server" ID="HFirma" Text="Firma"></asp:HyperLink>
                <asp:RegularExpressionValidator ID="RFirma" ControlToValidate="FFirma" ErrorMessage="Por favor ingrese un archivo de imagen con extensión .jpg" 
		            Display="Dynamic" SetFocusOnError="true" ValidationExpression=".*\.(jpe?g|JPE?G)$" runat="server" >*</asp:RegularExpressionValidator>
            </td>
            <td><asp:FileUpload runat="server" ID="FFirma" /></td>
        </tr>
        <tr>
            <td></td>
            <td class="GridHeader">Acceso</td>
        </tr>
        <tr>
            <td></td>
            <td class="tdl tdr tdb">
                <asp:CheckBox runat="server" ID="CTodosLosDias" Checked="true" Text="Todos los días y a toda hora" />
                <asp:Repeater runat="server" ID="RHorario">
                    <HeaderTemplate>
                        <table id="tdia" class="hidet" width="100%">
                            <tr>
                                <td colspan="4"><hr /></td>
                            </tr>
                            <tr class="GridHeader">
                                <td width=1>Día</td>
                                <td width=1>Desde</td>
                                <td width=1>Hasta</td>
                                <td ></td>
                            </tr>
                    </HeaderTemplate>
                    <FooterTemplate>
                        </table>
                    </FooterTemplate>
                    <ItemTemplate>
                        <tr class="GridRow">
                            <td class="nowrap"><asp:CheckBox runat="server" ID="CDia" Text='<%# Eval("NombreDia") %>' Checked='<%# Eval("Activo") %>' />
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ValidationExpression="^(0[0-9]|1\d|2[0-3]):([0-5]\d)$" ControlToValidate="TDesde" ErrorMessage="Por favor un horario desde." Display="Dynamic" SetFocusOnError="true" runat="server">*</asp:RegularExpressionValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" ValidationExpression="^(0[0-9]|1\d|2[0-3]):([0-5]\d)$" ControlToValidate="THasta" ErrorMessage="Por favor un horario hasta." Display="Dynamic" SetFocusOnError="true" runat="server">*</asp:RegularExpressionValidator>
                            </td>
                            <td><asp:TextBox runat="server" ID="TDesde" CssClass="hora desde" Text='<%# Eval("Desde") %>'></asp:TextBox></td>
                            <td><asp:TextBox runat="server" ID="THasta" CssClass="hora hasta" Text='<%# Eval("Hasta") %>'></asp:TextBox></td>
                            <td><%# Eval("Dia").ToString()=="0" ? "<a href='#' id='aCopiar'>Copiar</a>" : "" %></td>
                        </tr>
                    </ItemTemplate>
                    <AlternatingItemTemplate>
                        <tr class="GridAltRow">
                            <td class="nowrap"><asp:CheckBox runat="server" ID="CDia" Text='<%# Eval("NombreDia") %>' Checked='<%# Eval("Activo") %>' />
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" ValidationExpression="^(0[0-9]|1\d|2[0-3]):([0-5]\d)$" ControlToValidate="TDesde" ErrorMessage="Por favor un horario desde." Display="Dynamic" SetFocusOnError="true" runat="server">*</asp:RegularExpressionValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator4" ValidationExpression="^(0[0-9]|1\d|2[0-3]):([0-5]\d)$" ControlToValidate="THasta" ErrorMessage="Por favor un horario hasta." Display="Dynamic" SetFocusOnError="true" runat="server">*</asp:RegularExpressionValidator>
                            </td>
                            <td><asp:TextBox runat="server" ID="TDesde" CssClass="hora desde" Text='<%# Eval("Desde") %>'></asp:TextBox></td>
                            <td><asp:TextBox runat="server" ID="THasta" CssClass="hora hasta" Text='<%# Eval("Hasta") %>'></asp:TextBox></td>
                            <td></td>
                        </tr>
                    </AlternatingItemTemplate>
                </asp:Repeater>
            </td>
        </tr>
        <tr>
            <td colspan="2"><asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label><asp:ValidationSummary runat="server" /></td>
        </tr>
        <tr>
            <td>
            </td>
            <td align="right" nowrap="nowrap">
                <asp:Button ID="BFiltrar" runat="server" Text="Filtrar" OnClick="BFiltrar_Click" CausesValidation="false" />
                <asp:Button ID="BAceptar" runat="server" Text="Aceptar" onclick="BAceptar_Click" />
                <asp:Button ID="BCancelar" runat="server" Text="Cancelar" CausesValidation="false" onclick="BCancelar_Click" />
            </td>
        </tr>
    </table>
    <asp:GridView ID="GUsuarios" runat="server" DataSourceID="SUsuarios" 
        DataKeyNames="id" AutoGenerateColumns="false" 
        onselectedindexchanged="GUsuarios_SelectedIndexChanged" AllowPaging="true" PageSize="50"
        onrowdatabound="GUsuarios_RowDataBound"
        AllowSorting="True" >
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
                    <asp:BoundField DataField="nombre" HeaderText="Nombres" SortExpression="nombre" ItemStyle-Wrap="false" ItemStyle-Width="100%" />
                    <asp:BoundField DataField="usuario" HeaderText="Usuario" SortExpression="usuario" />
                    <asp:BoundField DataField="cac" HeaderText="CAC" SortExpression="cac" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="grupo" HeaderText="Grupo" SortExpression="grupo" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="ingreso" HeaderText="Último acceso" SortExpression="ingreso" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
                    <asp:BoundField DataField="ucambio" HeaderText="Cambio contraseña" SortExpression="ucambio" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
                    <asp:BoundField DataField="vigencia" HeaderText="Expira" SortExpression="vigencia" ItemStyle-Wrap="false" DataFormatString="{0:d}" ItemStyle-HorizontalAlign="Right" />
                    <asp:BoundField DataField="version" HeaderText="Versión" SortExpression="version" />
        </Columns>
    </asp:GridView>
    <asp:SqlDataSource ID="SUsuarios" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT usuarios.id AS id,usuarios.nombre AS nombre,usuarios.login AS usuario,IFNULL(grupocc.nombre,'Administrador') AS grupo,usuarios.acceso AS ingreso 
                        ,cac.nombre AS cac,usuarios.ucambio,usuarios.vigencia,usuarios.fcreacion
                        ,CASE usuarios.version WHEN 1 THEN 'Beta' WHEN 2 THEN 'Ambas' ELSE 'Final' END AS version
                        FROM usuarios 
                        LEFT JOIN grupocc ON (usuarios.grupo=grupocc.id) 
                        LEFT JOIN shared AS cac ON (cac.id=usuarios.descripcion)
                        WHERE (usuarios.estado IS NULL OR usuarios.estado!=-1)
                        AND (
                            (@cac=0 OR @cac=usuarios.descripcion OR @cac=cac.id)
                            AND (@grupo=-1 OR @grupo=usuarios.grupo)
                        )
                        ORDER BY usuarios.nombre" 
                 DeleteCommand="UPDATE usuarios SET estado=-1 WHERE id=@id">
                 <SelectParameters>
                    <asp:ControlParameter ControlID="DGrupos" PropertyName="SelectedValue" Name="grupo" />
                    <asp:ControlParameter ControlID="DCAC" PropertyName="SelectedValue" Name="cac" />
                 </SelectParameters>
    </asp:SqlDataSource>
</asp:Content>

