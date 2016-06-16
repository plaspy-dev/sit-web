<%@ Page Title="Control calidad" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="calidad.aspx.cs" Inherits="sit_calidad" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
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
            <td class="px">Técnico</td>
            <td class="nw"><asp:Label runat="server" ID="LTecnico" Font-Bold="true"></asp:Label></td>
        </tr>
        <tr>
            <td>Estado</td>
            <td class="nw"><asp:Label runat="server" Font-Bold="true" ID="LEstado"></asp:Label></td>
            <td colspan="2" class="nw"><asp:Label runat="server" ID="LEstadoF" Font-Bold="true"></asp:Label></td>
        </tr>
        <tr>
            <td colspan="5" class="tdHeader"><div>Calidad</div></td>
        </tr>
        <tr>
            <td colspan="5">
                <asp:GridView ID="GResultados" runat="server" Width="100%" AutoGenerateColumns="False" DataSourceID="SResultados" EmptyDataText="" DataKeyNames="id" OnSelectedIndexChanged="GResultados_SelectedIndexChanged">
                    <RowStyle CssClass="GridRow"></RowStyle>
                    <FooterStyle CssClass="GridFooter"></FooterStyle>
                    <PagerStyle CssClass="GridPager"></PagerStyle>
                    <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                    <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                    <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                    <Columns>
		                <asp:CommandField ButtonType="Image" ShowSelectButton="True" SelectImageUrl="~/img/edit.gif" />
                        <asp:CommandField ButtonType="Image" DeleteImageUrl="~/img/eliminar.gif" ShowDeleteButton="True" />
                        <asp:BoundField DataField="fecha" HeaderText="Fecha" SortExpression="fecha" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="resultado" HeaderText="Resultado" SortExpression="resultado" ItemStyle-Wrap="false" />                        
                        <asp:BoundField DataField="usuario" HeaderText="Usuario" SortExpression="usuario" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="observaciones" HeaderText="Comentarios" SortExpression="observaciones" ItemStyle-Width="100%" />
                    </Columns>
                </asp:GridView>
                <asp:SqlDataSource ID="SResultados" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    DeleteCommand="DELETE FROM calidad WHERE id=@id"
                    SelectCommand="SELECT 
                        calidad.id,calidad.fecha,calidad.observaciones,usuarios.nombre AS usuario
                        ,shared.nombre AS resultado
                        FROM calidad
                        LEFT JOIN shared ON (shared.id=calidad.resultado)
                        LEFT JOIN usuarios ON (usuarios.id=calidad.usuario)
                        WHERE calidad.ods=@ods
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
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=53 AND szReservado IS NULL ORDER BY nombre">
                </asp:SqlDataSource></td>
            <td></td>
            <td></td>
        </tr>
        <tr>
            <td>Comentarios</td>
            <td colspan="3"><asp:TextBox runat="server" ID="TComentarios" TextMode="MultiLine" Width="100%"></asp:TextBox></td>
        </tr>
        <tr>
            <td colspan="4">&nbsp;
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

