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
                    $("#<%= BBuscar.ClientID %>").click();
                    event.preventDefault();
                }
            });
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <table style="width: 100%">
        <tr>
            <td class="px">ODS</td>
            <td class="nw px"><asp:TextBox runat="server" ID="TODS" CssClass="entero"></asp:TextBox>
                <asp:ImageButton runat="server" ID="BBuscar" ImageUrl="~/img/buscar.gif" OnClick="BBuscar_Click" ValidationGroup="ods" />
            </td>
            <td class="px nw"><asp:Label runat="server" ID="LODS" ForeColor="Red"></asp:Label></td>
            <td class="px"></td>
            <td></td>
        </tr>
        <asp:PlaceHolder runat="server" ID="PD" Visible="false">
        <tr>
            <td>Teléfono</td>
            <td class="nw"><asp:Label runat="server" ID="LTelefono" Font-Bold="true"></asp:Label></td>
            <td>Técnico</td>
            <td class="nw"><asp:Label runat="server" ID="LTecnico" Font-Bold="true"></asp:Label></td>
        </tr>
        <tr>
            <td>Estado</td>
            <td class="nw"><asp:Label runat="server" ID="LEstado"></asp:Label></td>
        </tr>
        <tr>
            <td colspan="5" class="tdHeader"><div>Repuestos solicitados</div></td>
        </tr>
        <tr>
            <td colspan="5">
                <asp:GridView ID="GRepuestos" runat="server" CssClass="GridView" AutoGenerateColumns="False" DataSourceID="SRepuestos" 
                    EmptyDataText="No se encontraron repuestos" DataKeyNames="repuesto,entrega,removido,motivodevolucion,entregadopor,solicitante,legalizado,solicitud_devolucion" OnRowCreated="GRepuestos_RowCreated"
                    OnRowDeleting="GRepuestos_RowDeleting">
                    <PagerStyle CssClass="GridPager"></PagerStyle>
                    <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate><div class="minwidth" title="Entregado">Entregado</div></HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox runat="server" ID="C" 
                                    Checked='<%# Eval("entrega")!=DBNull.Value %>' 
                                    Enabled='<%# ((Eval("entrega")==DBNull.Value && ViewState["estadof"]== null) || CUsuario.GetInstance().CanUpdate()) && Eval("removido").ToString()=="0000-00-00 00:00:00" %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <HeaderTemplate><div class="minwidth" title="Legalizado">Legalizado</div></HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox runat="server" ID="L" 
                                    Checked='<%# Eval("legalizado")!=DBNull.Value %>'
                                    Eanbled='<%# CUsuario.GetInstance().CanUpdate() || Eval("legalizado")==DBNull.Value %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:CommandField ButtonType="Image" DeleteImageUrl="~/img/eliminar.gif" ShowDeleteButton="True" />
                        <asp:BoundField DataField="nombre" HeaderText="Código" SortExpression="nombre" />
                        <asp:BoundField DataField="codigo" HeaderText="Referencia" SortExpression="codigo" ItemStyle-Wrap="false" />
                        <asp:TemplateField HeaderText="Descripción" SortExpression="descripcion" ItemStyle-Width="100%">
                            <ItemTemplate>
                                <div class="d"><%# Eval("descripcion") %></div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="tecnico" HeaderText="Técnico" SortExpression="tecnico" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="fecha" HeaderText="Solicitud" SortExpression="fecha" ItemStyle-Wrap="false"/>
                        <asp:TemplateField HeaderText="Devolución" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <asp:UpdatePanel runat="server" ID="U" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="D" runat="server" DataSourceID="SDevolucion" CssClass="anchomaxcombo" OnSelectedIndexChanged="D_SelectedIndexChanged" 
                                            Enabled='<%# CUsuario.GetInstance().CanUpdate() && Eval("entrega")!=DBNull.Value %>' AutoPostBack="true"
                                            DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" SelectedValue='<%# Eval("motivodevolucion") %>'>
                                            <asp:ListItem Text="(Ninguna)" Value=""></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:SqlDataSource ID="SDevolucion" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=49 AND szReservado IS NULL ORDER BY nombre">
                                        </asp:SqlDataSource>
                                        <asp:CheckBox runat="server" ID="A" Text="Cambio" Checked="false" Visible='<%# CUsuario.GetInstance().CanUpdate() && Eval("entrega")!=DBNull.Value %>' Enabled="false" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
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
                        FROM solicitud_items 
                        LEFT JOIN items ON (items.id=solicitud_items.repuesto)
                        LEFT JOIN usuarios AS tecnico ON (tecnico.id=solicitud_items.solicitante)
                        WHERE 
                        solicitud_items.ods=@ods
                        ORDER BY fecha">
                    <SelectParameters>
                        <asp:ControlParameter ControlID="TODS" PropertyName="Text" Name="ods" />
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
                    <asp:Button runat="server" ID="BAceptar" Text="Aceptar" OnClick="BAceptar_Click" />&nbsp;
                    <asp:Button runat="server" ID="BCancelar" Text="Cancelar" OnClick="BCancelar_Click" CausesValidation="false" />
                </td>
            </tr>
        </asp:PlaceHolder>
    </table>
</asp:Content>

