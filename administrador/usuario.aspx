<%@ Page Title="Usuarios" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="usuario.aspx.cs" Inherits="administrador_usuario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script type="text/javascript">
    $(function() {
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
        $("#<%= BCACs.ClientID %>").click(function() {
            addDialog("#<%= PCACs.ClientID %>", "#dCACs", true);
            $("#<%= BCancelarR.ClientID %>").click(function() {
                $("#dCACs").dialog('close');
                return false;
            });
            return false;
        });
        // los cacs adicionales
        $("#<%= TCACs.ClientID %>").attr('readonly', true);
        $("#<%= BAgregar.ClientID %>").click(function() {
            $("#dCACs").dialog('close');
            var resultado = "";
            $("#dCACs input:checkbox:checked").each(function() {
                if (resultado.length > 0)
                    resultado += ",";
                resultado += $("label[for='"+$(this).attr('id')+"']").text();
            });
            $("#<%= TCACs.ClientID %>").val(resultado);
            return false;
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
            <td>CAC<asp:RequiredFieldValidator ControlToValidate="DCAC" ErrorMessage="Por favor seleccione un CAC."  InitialValue="0"
	ID="RequiredFieldValidator3" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
            <td><asp:DropDownList ID="DCAC" runat="server" DataSourceID="SCAC" CssClass="anchomaxcombo"
                DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                <asp:ListItem Text="(Ninguno)" Value="0"></asp:ListItem>
            </asp:DropDownList>
            <asp:SqlDataSource ID="SCAC" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=5 AND szReservado!=-1 ORDER BY nombre">
            </asp:SqlDataSource></td>
        </tr>
        <tr>
            <td>Adicionales</td>
            <td><asp:TextBox runat="server" ID="TCACs"></asp:TextBox>&nbsp;<asp:Button runat="server" ID="BCACs" Text="..." CausesValidation="false" /></td>
        </tr>
        <tr>
            <td>
                Grupo<asp:RequiredFieldValidator ControlToValidate="DGrupos" ErrorMessage="Por favor seleccione un grupo." InitialValue="-1"
	ID="RequiredFieldValidator5" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
            <td>
                <asp:DropDownList ID="DGrupos" runat="server" DataSourceID="SGrupos" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Ninguno)" Value="-1"></asp:ListItem>
                    <asp:ListItem Text="Administrador" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SGrupos" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM grupocc" >
            </asp:SqlDataSource>
            </td>
        </tr>
        <tr>
            <td>Expira</td>
            <td><asp:TextBox runat="server" ID="TExpira" CssClass="fecha"></asp:TextBox></td>
        </tr>
        <tr>
            <td></td>
            <td nowrap=nowrap><asp:CheckBox runat="server" ID="CExpira" Text="La contraseña expira cada " Checked="true" /><asp:TextBox runat="server" ID="TDiasExpiracion" CssClass="entero" Width="20px" Text="30"></asp:TextBox> días</td>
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
            <td class="GridHeader">Acceso</td>
        </tr>
        <tr>
            <td></td>
            <td class="tdl tdr tdb">
                <asp:CheckBox runat="server" ID="CTodosLosDias" Checked="true" Text="Todos los días y a toda hora" Width />
                <asp:Repeater runat="server" ID="RHorario">
                    <HeaderTemplate>
                        <table id="tdia" class="hide" width="100%">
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
                            <td nowrap=nowrap><asp:CheckBox runat="server" ID="CDia" Text='<%# Eval("NombreDia") %>' Checked='<%# Eval("Activo") %>' />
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
                            <td nowrap=nowrap><asp:CheckBox runat="server" ID="CDia" Text='<%# Eval("NombreDia") %>' Checked='<%# Eval("Activo") %>' />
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
                <asp:Button ID="BAceptar" runat="server" Text="Aceptar" onclick="BAceptar_Click" />
                <asp:Button ID="BCancelar" runat="server" Text="Cancelar" CausesValidation="false" onclick="BCancelar_Click" />
            </td>
        </tr>
    </table>
    <asp:GridView ID="GUsuarios" runat="server" DataSourceID="SUsuarios" 
        DataKeyNames="id" AutoGenerateColumns="false" 
        onselectedindexchanged="GUsuarios_SelectedIndexChanged" 
        AllowSorting="True" >
        <RowStyle CssClass="GridRow"></RowStyle>
        <FooterStyle CssClass="GridFooter"></FooterStyle>
        <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
        <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
        <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
        <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
        <Columns>
                    <asp:CommandField ButtonType="Image" ShowSelectButton="True" SelectImageUrl="~/img/edit.gif" />
                    <asp:CommandField ButtonType="Image" DeleteImageUrl="~/img/eliminar.gif" ShowDeleteButton="True" />
                    <asp:BoundField DataField="nombre" HeaderText="Nombres" SortExpression="nombre" ItemStyle-Wrap="false" ItemStyle-Width="100%" />
                    <asp:BoundField DataField="usuario" HeaderText="Usuario" SortExpression="usuario" />
                    <asp:BoundField DataField="cac" HeaderText="CAC" SortExpression="cac" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="grupo" HeaderText="Grupo" SortExpression="grupo" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="ingreso" HeaderText="Último acceso" SortExpression="ingreso" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="ucambio" HeaderText="Cambio contraseña" SortExpression="ucambio" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="vigencia" HeaderText="Expira" SortExpression="vigencia" ItemStyle-Wrap="false" DataFormatString="{0:d}" />
        </Columns>
    </asp:GridView>
    <asp:SqlDataSource ID="SUsuarios" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT usuarios.id AS id,usuarios.nombre AS nombre,usuarios.login AS usuario,IFNULL(grupocc.nombre,'Administrador') AS grupo,usuarios.acceso AS ingreso 
                        ,cac.nombre AS cac,usuarios.ucambio,usuarios.vigencia,usuarios.fcreacion
                        FROM usuarios 
                        LEFT JOIN grupocc ON (usuarios.grupo=grupocc.id) 
                        LEFT JOIN shared AS cac ON (cac.id=usuarios.descripcion)
                        WHERE usuarios.estado IS NULL OR usuarios.estado!=-1 
                        ORDER BY usuarios.nombre" 
                 DeleteCommand="UPDATE usuarios SET estado=-1 WHERE id=@id">
    </asp:SqlDataSource>
    <asp:Panel runat="server" ID="PCACs">
    <div id="dCACs" title="CACs" class="hide">
        <table>
            <tr>
                <td>
                    <asp:GridView ID="GCACs" runat="server" AutoGenerateColumns="False" DataSourceID="SCAC" DataKeyNames="id"
                            EmptyDataText="No se encontraron CACs" ShowHeader="false" OnRowDataBound="GCACs_RowDataBound">
                        <RowStyle CssClass="GridRow"></RowStyle>
                        <FooterStyle CssClass="GridFooter"></FooterStyle>
                        <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
                        <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                        <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
                        <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                        <Columns>
                            <asp:TemplateField HeaderText="Repuesto" ItemStyle-Wrap="false">
                                <ItemTemplate>
                                    <asp:CheckBox runat="server" ID="CR" Text='<%# Eval("nombre") %>' Checked="false" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <asp:Button runat="server" ID="BAgregar" Text="Agregar" CausesValidation="false" />
                    <asp:Button runat="server" ID="BCancelarR" Text="Cancelar" CausesValidation="false" />
                </td>
            </tr>
        </table>
    </div>
</asp:Panel>
</asp:Content>

