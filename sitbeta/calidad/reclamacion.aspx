<%@ Page Title="Reclamación" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="reclamacion.aspx.cs" Inherits="calidad_reclamacion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<table class="table table-condensed table-hover table-striped" style="width: auto;">
    <tr>
        <td class="px">ODS</td>
        <td class="px nw"><asp:TextBox runat="server" CssClass="entero" AutoPostBack="true" OnTextChanged="TODS_TextChanged" ID="TODS"></asp:TextBox>
            <asp:LinkButton runat="server" ID="LBuscar" CausesValidation="false" CssClass="btn btn-xs btn-default" OnClick="LBuscar_Click"><i class="fa fa-search"></i></asp:LinkButton></td>
        <td colspan="2"><asp:Label runat="server" ID="LODS" ForeColor="Red"></asp:Label></td>
    </tr>
    <asp:PlaceHolder runat="server" ID="PD" Visible="false">
        <tr>
            <td>Teléfono</td>
            <td class="nw"><asp:Label runat="server" ID="LTelefono" Font-Bold="true"></asp:Label></td>
            <td class="px">Técnico</td>
            <td class="nw"><asp:Label runat="server" ID="LTecnico" Font-Bold="true"></asp:Label></td>
        </tr>
        <tr>
            <td>Estado</td>
            <td class="nw"><asp:Label runat="server" Font-Bold="true" ID="LEstado"></asp:Label></td>
            <td colspan="2" class="nw"><asp:Label runat="server" ID="LEstadoF" Font-Bold="true"></asp:Label></td>
        </tr>
        <tr>
            <td>Observaciones</td>
            <td colspan="3" style="max-width: 500px"><asp:Label runat="server" ID="LObs"></asp:Label></td>
        </tr>
        <asp:PlaceHolder runat="server" ID="PH">
        <tr>
            <td colspan="5" class="tdHeader"><div>Reclamaciones</div></td>
        </tr>
        <tr>
            <td colspan="5">
                <asp:GridView ID="GResultados" runat="server" Width="100%" AutoGenerateColumns="False" DataSourceID="SResultados" 
                    EmptyDataText="" DataKeyNames="id" OnSelectedIndexChanged="GResultados_SelectedIndexChanged"
                    CssClass="table table-condensed table-bordered table-hover table-striped">
                    <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                    <Columns>
                        <asp:TemplateField ItemStyle-CssClass="px">
                            <ItemTemplate><asp:LinkButton runat="server" ID="S" CssClass="btn btn-success btn-xs" CausesValidation="False" CommandName="Select" ToolTip="Editar"><i class="fa fa-edit"></i></asp:LinkButton></ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField ItemStyle-CssClass="px">
                            <ItemTemplate><asp:LinkButton runat="server" ID="D" CssClass="btn btn-danger btn-xs" CausesValidation="False" CommandName="Delete" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton></ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="fecha" HeaderText="Fecha" SortExpression="fecha" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="resultado" HeaderText="Resultado" SortExpression="resultado" ItemStyle-Wrap="false" />                        
                        <asp:BoundField DataField="usuario" HeaderText="Usuario" SortExpression="usuario" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="observaciones" HeaderText="Comentarios" SortExpression="observaciones" ItemStyle-Width="100%" />
                    </Columns>
                </asp:GridView>
                <asp:SqlDataSource ID="SResultados" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    DeleteCommand="DELETE FROM revision_reclamacion WHERE id=@id"
                    SelectCommand="SELECT 
                        revision_reclamacion.id,revision_reclamacion.fecha,revision_reclamacion.observaciones,usuarios.nombre AS usuario
                        ,shared.nombre AS resultado
                        FROM revision_reclamacion
                        LEFT JOIN shared ON (shared.id=revision_reclamacion.resultado)
                        LEFT JOIN usuarios ON (usuarios.id=revision_reclamacion.usuario)
                        WHERE revision_reclamacion.ods=@ods
                        ORDER BY fecha DESC">
                    <SelectParameters>
                        <asp:ControlParameter ControlID="TODS" Name="ods" PropertyName="Text" />
                    </SelectParameters>
                </asp:SqlDataSource>
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
        </asp:PlaceHolder>
        <tr>
            <td>Resultado<asp:RequiredFieldValidator ControlToValidate="DResultado" ErrorMessage="Por favor seleccione un resultado." 
	            ID="R1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
            <td><asp:DropDownList ID="DResultado" runat="server" DataSourceID="SResultado" CssClass="anchomaxcombo" 
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SResultado" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=59 AND szReservado IS NULL ORDER BY nombre">
                </asp:SqlDataSource></td>
            <td></td>
            <td></td>
        </tr>
        <tr>
            <td style="vertical-align: top;">Comentarios</td>
            <td colspan="3"><asp:TextBox runat="server" ID="TComentarios" TextMode="MultiLine" Width="100%"></asp:TextBox></td>
        </tr>
    <tr>
        <td colspan="4"><asp:ValidationSummary runat="server" ID="V" /><asp:Label ForeColor="Red" runat="server" ID="LMensaje"></asp:Label></td>
    </tr>
    <tr>
        <td colspan="4" class="r">
            <asp:Button runat="server" ID="BAceptar" CssClass="btn btn-submit" Text="Aceptar" OnClick="BAceptar_Click" />&nbsp;
            <asp:Button runat="server" ID="BCancelar" CssClass="btn btn-default" Text="Cancelar" CausesValidation="false" OnClick="BCancelar_Click" />
        </td>
    </tr>
    </asp:PlaceHolder>
</table>
</asp:Content>