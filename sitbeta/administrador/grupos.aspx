<%@ Page Title="Grupos" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="grupos.aspx.cs" Inherits="administrador_grupos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script type="text/javascript">    
    function total(elemento, rep) {
        c = ['_a', '_e', '_d', '_i', '_m', '_l'];
        for (e in c) {
            if ($("#" + elemento.id.replace(rep, c[e])).is(":checked") == false) {
                $("#" + elemento.id.replace(rep, '_t')).attr('checked', false);
                return;
            }
        }
        $("#" + elemento.id.replace(rep, '_t')).attr('checked', true);
    }
    $(document).ready(function() {

        $("#accordion").accordion({
            collapsible: true,
            heightStyle: "content"
        });

        for (j = 1; j < 100; j++) {
            nombre = "#ctl00_c_R_ctl";
            if (j < 10)
                nombre += "0";
            nombre += j;
            nombre += "_P_ctl";
            if ($(nombre + "02_t").length == 0)
                break;

            for (i = 2; ; i++) {
                temp = nombre;
                if (i < 10)
                    temp += "0";
                temp += i;
                if ($(temp + "_t").length == 0)
                    break;
                $(temp + "_t").change(function() { // todos
                    c = ['_a', '_e', '_d', '_i', '_m', '_l'];
                    for (e in c)
                        $("#" + this.id.replace("_t", c[e])).attr('checked', $(this).is(":checked"));
                });
                $(temp + '_a').change(function() { total(this, '_a'); });
                $(temp + '_e').change(function() { total(this, '_e'); });
                $(temp + '_d').change(function() { total(this, '_d'); });
                $(temp + '_i').change(function() { total(this, '_i'); });
                $(temp + '_m').change(function() { total(this, '_m'); });
                $(temp + '_l').change(function() { total(this, '_l'); });
            }
        }
    });
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <table>
        <tr>
            <td valign="top">
                <asp:ListBox ID="LGrupos" runat="server" AutoPostBack="True"  AppendDataBoundItems="true"
                    DataSourceID="SGrupos" DataTextField="nombre" DataValueField="id" 
                    onselectedindexchanged="LGrupos_SelectedIndexChanged" Height="400px">
                <asp:ListItem Text="Administrador" Value="0"></asp:ListItem>
                </asp:ListBox>
                <asp:SqlDataSource ID="SGrupos" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT grupocc.id, CONCAT(grupocc.nombre, ' (',COUNT(usuarios.id), ')') AS nombre
                                    FROM grupocc 
                                    LEFT JOIN usuarios ON (usuarios.grupo=grupocc.id)
                                    WHERE (usuarios.estado IS NULL OR usuarios.estado!=-1)
                                    GROUP BY grupocc.id
                                    ORDER BY nombre" >
                </asp:SqlDataSource>
            </td>
            <td>
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <table>
                    <tr>
                        <td>
                            Nombre
                        </td>
                        <td>
                            <asp:TextBox ID="TNombre" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                                ControlToValidate="TNombre" Display="Dynamic" 
                                ErrorMessage="Por favor ingrese un nombre."></asp:RequiredFieldValidator>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Descripción</td>
                        <td>
                            <asp:TextBox ID="TDescripcion" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:CheckBoxList runat="server" ID="CPermisos" DataTextField="titulo" DataValueField="lectura">
                            </asp:CheckBoxList>
                        </td>
                    </tr>
                    </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div id="accordion">
                            <asp:Repeater ID="R" runat="server" DataMember="parent" 
                                onitemcreated="R_ItemCreated">
                                <ItemTemplate>
                                    <h3><a href="#"><%# Eval("parent") %></a></h3>
                                    <div class="hidet">
                                    <asp:GridView ID="P" runat="server" AutoGenerateColumns="false" DataKeyNames="pagina">
                                        <RowStyle CssClass="GridRow"></RowStyle>
                                        <FooterStyle CssClass="GridFooter"></FooterStyle>
                                        <PagerStyle CssClass="GridPager"></PagerStyle>
                                        <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                        <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                        <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                        <Columns>
                                            <asp:TemplateField HeaderText="Todos">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="t" runat="server" Checked='<%# Bind("todos") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Página" ItemStyle-Wrap="false">
                                                <ItemTemplate>
                                                    <%# Eval("titulo") %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Administrador">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="a" runat="server" Checked='<%# Bind("administrador") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Eliminar">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="e" runat="server" Checked='<%# Bind("eliminar") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Editar">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="d" runat="server" Checked='<%# Bind("edicion") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Insertar">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="i" runat="server" Checked='<%# Bind("insercion") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Imprimir">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="m" runat="server" Checked='<%# Bind("imprimir") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Leer">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="l" runat="server" Checked='<%# Bind("lectura") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                            <asp:Repeater ID="REspeciales" runat="server" DataMember="parent" onitemcreated="RE_ItemCreated">
                                <ItemTemplate>
                                    <h3><a href="#"><%# Eval("parent") %></a></h3>
                                    <div class="hidet">
                                        <asp:GridView ID="P" runat="server" AutoGenerateColumns="false" DataKeyNames="pagina" Width="100%" ShowHeader="false">
                                            <RowStyle CssClass="GridRow"></RowStyle>
                                            <FooterStyle CssClass="GridFooter"></FooterStyle>
                                            <PagerStyle CssClass="GridPager"></PagerStyle>
                                            <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                            <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                            <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                            <Columns>
                                                <asp:TemplateField HeaderText="Todos" ItemStyle-Wrap="false">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="t" runat="server" Checked='<%# Bind("lectura") %>' Text='<%# Bind("titulo") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Button ID="BEliminar" runat="server" CausesValidation="False" onclick="BEliminar_Click" Text="Eliminar" style="float:left" />
                            <asp:Button ID="BAceptar" runat="server" onclick="BAceptar_Click" Text="Aceptar" />
                            <asp:Button ID="BCancelar" runat="server" CausesValidation="False" onclick="BCancelar_Click" Text="Cancelar" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        </table>
</asp:Content>

