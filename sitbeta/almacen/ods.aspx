<%@ Page Title="ODS" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="ods.aspx.cs" Inherits="almacen_ods" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
    .deleted {
        color: #ccc;
    }
    .devolucion {
        background-color: yellow !important;
    }
    .minwidth {
        font-size: 10px;
        max-width: 35px;
        text-overflow: clip;
        overflow: hidden;
    }
    .d
    {
        max-width: 400px;
        white-space: nowrap;
        overflow: hidden;
        text-overflow: ellipsis;
    }
    </style>
    <script type="text/javascript">
        $(function () {
            $("#<%= TODS.ClientID %>").keydown(function (event) {
                if (event.which == 13) {
                    // $("#<%= BBuscar.ClientID %>").click();
                    eval($("#<%= BBuscar.ClientID %>").attr("href"));
                    event.preventDefault();
                }
            });
            var $grid=$("#<%= GRepuestos.ClientID %>");
            var $tcheck = $("#<%= TCheck.ClientID %>");
            <% if(!CUsuario.GetInstance().CanAdmin()) { %>
            $grid.find("input:checkbox:enabled").click(function () { return false; });
            <% } %>

            $tcheck.keydown(function (event) {
                    if (event.which == 13) {
                    $("#bCheck").click();
                    event.preventDefault();
                }
            });
            
            $("#bCheck").click(function () {
                var value = $tcheck.val();
                if (value) {
                    var $td = $grid.find("td:Equals(" + value + ")");
                    if ($td.length == 0) {
                        alert("No se encontro el repuesto " + value);
                        $tcheck.val("");
                    } else {
                        $tcheck.val("");
                        var $entregado = $td.parent().find(".ce :input:enabled:not(:checked)");
                        if ($entregado.length==0) {
                            var $legalizado = $td.parent().find(".cl :input:enabled");
                            $legalizado.prop("checked", !$legalizado.prop("checked"));
                        } else {
                            $entregado.prop("checked", !$entregado.prop("checked"));
                        }
                    }
                }
                setTimeout(function () {
                    $tcheck.focus();
                }, 100);
                return false;
            });
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <table>
        <tr>
            <td class="px">ODS</td>
            <td class="nw px"><asp:TextBox runat="server" ID="TODS" CssClass="entero"></asp:TextBox>
                <asp:LinkButton runat="server" ID="BBuscar" CssClass="btn btn-xs btn-default" OnClick="BBuscar_Click" ValidationGroup="ods"><i class="fa fa-search"></i></asp:LinkButton>
            </td>
            <td class="px nw"><asp:Label runat="server" ID="LODS" ForeColor="Red"></asp:Label></td>
            <td class="px"></td>
            <td></td>
        </tr>
        <asp:PlaceHolder runat="server" ID="PD" Visible="false">
        <tr>
            <td>Repuesto</td>
            <td class="nw"><asp:TextBox runat="server" CssClass="likenumero" ID="TCheck" ClientIDMode="Static"></asp:TextBox>
                <a href="#" id="bCheck" class="btn btn-default btn-xs"><i class="fa fa-check"></i></a>
            </td>
        </tr>
        <tr>
            <td>Teléfono</td>
            <td class="nw"><asp:Label runat="server" ID="LTelefono" Font-Bold="true"></asp:Label></td>
            <td>Técnico</td>
            <td class="nw"><asp:Label runat="server" ID="LTecnico" Font-Bold="true"></asp:Label></td>
        </tr>
        <tr>
            <td>Estado</td>
            <td class="nw"><asp:Label runat="server" Font-Bold="true" ID="LEstado"></asp:Label></td>
            <td class="nw"><asp:Label runat="server" ID="LTicketN" Text="Samsung Ticket"></asp:Label></td>
            <td class="r"><asp:Label Font-Bold="true" runat="server" ID="LTicket"></asp:Label></td>
        </tr>
        <tr>
            <td colspan="5" class="tdHeader"><div>Repuestos solicitados</div></td>
        </tr>
        <tr>
            <td colspan="5">
                <asp:GridView ID="GRepuestos" runat="server" CssClass="GridView" AutoGenerateColumns="False" DataSourceID="SRepuestos"
                    EmptyDataText="No se encontraron repuestos" DataKeyNames="id,repuesto,entrega,removido,motivodevolucion,entregadopor,solicitante,legalizado,solicitud_devolucion,unoe,r" OnRowCreated="GRepuestos_RowCreated"
                    OnRowDeleting="GRepuestos_RowDeleting">
                    <PagerStyle CssClass="GridPager"></PagerStyle>
                    <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate><div class="minwidth" title="Entregado">Entregado</div></HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox runat="server" ID="C" 
                                    CssClass="ce"
                                    Checked='<%# Eval("entrega")!=DBNull.Value %>' 
                                    Enabled='<%# ((Eval("entrega")==DBNull.Value && ViewState["estadof"]== null) || (CUsuario.GetInstance().CanUpdate() && Eval("enabled").ToString()=="1") || CUsuario.GetInstance().CanAdmin()) && Eval("removido").ToString()=="0000-00-00 00:00:00" %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <HeaderTemplate><div class="minwidth" title="Legalizado">Legalizado</div></HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox runat="server" ID="L" 
                                    CssClass="cl"
                                    Checked='<%# Eval("legalizado")!=DBNull.Value %>'
                                    Enabled='<%# CUsuario.GetInstance().CanAdmin() || (CUsuario.GetInstance().CanUpdate() && Eval("enabled").ToString()=="1") || (Eval("legalizado")==DBNull.Value && Eval("enabled").ToString()=="1") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField ItemStyle-HorizontalAlign="Right">
                            <HeaderTemplate><div class="minwidth" title="Disponibles">Disponibles</div></HeaderTemplate>
                            <ItemTemplate>
                                <%# GetDisponibleItem(Eval("repuesto")) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField ItemStyle-CssClass="px">
	                        <ItemTemplate><asp:LinkButton runat="server" ID="E" CssClass="btn btn-danger btn-xs" CausesValidation="False" CommandName="Delete" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton></ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="nombre" HeaderText="Código" SortExpression="nombre" />
                        <asp:BoundField DataField="codigo" HeaderText="Referencia" SortExpression="codigo" ItemStyle-Wrap="false" />
                        <asp:TemplateField HeaderText="Descripción" SortExpression="descripcion" ItemStyle-Width="100%">
                            <ItemTemplate>
                                <div class="d"><%# Eval("descripcion").ToString().Split(';')[0] %></div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="tecnico" HeaderText="Técnico" SortExpression="tecnico" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="fecha" HeaderText="Solicitud" SortExpression="fecha" ItemStyle-Wrap="false"/>
                        <asp:TemplateField HeaderText="Devolución" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <asp:DropDownList ID="D" runat="server" DataSourceID="SDevolucion" CssClass="anchomaxcombo" 
                                    Enabled='<%# CUsuario.GetInstance().CanUpdate() && Eval("entrega")!=DBNull.Value && Eval("enabled").ToString()=="1" %>' 
                                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" SelectedValue='<%# Eval("motivodevolucion") %>'>
                                    <asp:ListItem Text="(Ninguna)" Value=""></asp:ListItem>
                                </asp:DropDownList>
                                <asp:SqlDataSource ID="SDevolucion" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=49 AND szReservado IS NULL ORDER BY nombre">
                                </asp:SqlDataSource>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                <asp:SqlDataSource ID="SRepuestos" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT solicitud_items.repuesto,solicitud_items.fecha,items.nombre,items.descripcion,items.codigo,tecnico.nombre AS tecnico
                        ,solicitud_items.entrega
                        ,solicitud_items.entregadopor
                        ,solicitud_items.legalizado
                        ,CAST(solicitud_items.removido AS CHAR) AS removido
                        ,motivodevolucion
                        ,solicitud_items.solicitante
                        ,solicitud_items.solicitud_devolucion
                        ,solicitud_items.id
                        ,IF(solicitud_items.unoe IS NULL, NULL, 1) unoe
                        ,IF(@cacuser=0 OR @cacuser=entregadou.descripcion, 1, 0) AS enabled
                        ,FLOOR((RAND() * 2147483647)) r
                        FROM solicitud_items 
                        LEFT JOIN items ON (items.id=solicitud_items.repuesto)
                        LEFT JOIN usuarios AS tecnico ON (tecnico.id=solicitud_items.solicitante)
                        LEFT JOIN usuarios AS entregadou ON (entregadou.id=solicitud_items.entregadopor)
                        WHERE 
                        solicitud_items.ods=@ods
                        ORDER BY fecha">
                    <SelectParameters>
                        <asp:ControlParameter ControlID="TODS" PropertyName="Text" Name="ods" />
                        <asp:Parameter Name="cacuser" DefaultValue="-1" />
                    </SelectParameters>
                </asp:SqlDataSource>
            </td>
        </tr>
            <tr>
                <td colspan="4">
                    <asp:ValidationSummary runat="server" ID="V" />
                    <asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="4" style="text-align:right">
                    <asp:Button runat="server" ID="BAceptar" OnClientClick="return true;" Text="Aceptar" OnClick="BAceptar_Click" />&nbsp;
                    <asp:Button runat="server" ID="BCancelar" Text="Cancelar" OnClick="BCancelar_Click" CausesValidation="false" />
                </td>
            </tr>
        </asp:PlaceHolder>
    </table>
</asp:Content>

