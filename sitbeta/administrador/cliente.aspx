<%@ Page Title="Clientes" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="cliente.aspx.cs" Inherits="administrador_cliente" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script type="text/javascript">
    $(function() {
        $("#<%= TNombre.ClientID %>,#<%= TDocumento.ClientID %>").autocomplete({
            source: function(request, response) {
                $.ajax({
                    url: "../webservices/servicios.asmx/GetClientes",
                    data: "{ 'q': '" + request.term + "' }",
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
                $.goURL("cdoc=" + ui.item.value);
                return false;
            }
        });
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<table>
    <tr>
        <td width="1">Documento<asp:RegularExpressionValidator ID="RDocumento" ControlToValidate="TDocumento" ErrorMessage="Por favor ingrese un documento valido" 
		    Display="Dynamic" SetFocusOnError="true" ValidationExpression="^$" runat="server" >*</asp:RegularExpressionValidator><asp:RequiredFieldValidator ControlToValidate="TDocumento" 
		    ErrorMessage="Por favor ingrese un documento." ID="R1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><asp:RegularExpressionValidator ControlToValidate="TDocumento" ValidationExpression="^[0-9]+$" ID="REDocumento" runat="server" 
	                                    ErrorMessage="Por favor ingrese un numero entero." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator></td>
        <td width="1" align="right"><asp:TextBox runat="server" ID="TDocumento" CssClass="likenumero"></asp:TextBox></td>
        <td>Nombre<asp:RequiredFieldValidator ControlToValidate="TNombre" ErrorMessage="Por favor ingrese un nombre." 
	ID="R2" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td align="right"><asp:TextBox runat="server" ID="TNombre"></asp:TextBox></td>
        <td></td>
    </tr>
    <tr>
        <td>Teléfono<asp:RegularExpressionValidator ID="RTelefono" ControlToValidate="TTelefono" ErrorMessage="Por favor ingrese un teléfono valido" 
		    Display="Dynamic" SetFocusOnError="true" ValidationExpression="^$" runat="server" >*</asp:RegularExpressionValidator><asp:RegularExpressionValidator ControlToValidate="TTelefono" ValidationExpression="^[0-9]+$" ID="RETelefono" runat="server" 
	                                    ErrorMessage="Por favor ingrese un numero entero." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator></td>
        <td align="right"><asp:TextBox runat="server" ID="TTelefono" CssClass="likenumero"></asp:TextBox></td>
        <td>Dirección<asp:RequiredFieldValidator ControlToValidate="TDireccion" ErrorMessage="Por favor ingrese una dirección." ID="R3" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td align="right"><asp:TextBox runat="server" ID="TDireccion"></asp:TextBox></td>
    </tr>
    <tr>
        <td>Tipo</td>
        <td align="right"><asp:DropDownList ID="DTipo" runat="server" DataSourceID="STipo" CssClass="anchomaxcombo" 
                DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
            </asp:DropDownList>
            <asp:SqlDataSource ID="STipo" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=44 AND szReservado IS NULL ORDER BY nombre">
            </asp:SqlDataSource>
        </td>
        <td>Email<asp:RequiredFieldValidator ControlToValidate="TEmail" ErrorMessage="Por favor ingrese una dirección de correo." ID="R5" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td align="right"><asp:TextBox runat="server" ID="TEmail"></asp:TextBox></td>
    </tr>
    <tr>
        <td>CAC</td>
        <td align="right"><asp:DropDownList ID="DCAC" runat="server" DataSourceID="SCAC" CssClass="amc"
                DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
            </asp:DropDownList>
            <asp:SqlDataSource ID="SCAC" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=5 AND (szReservado IS NULL OR szReservado!=-1) AND (extra IS NULL OR extra!=-1) ORDER BY nombre">
            </asp:SqlDataSource></td>
    </tr>
    <tr>
        <td colspan="5"><asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label><asp:ValidationSummary runat="server" ID="V" /></td>
    </tr>
    <tr>
        <td>
            <asp:Button runat="server" ID="BEliminar" Text="Eliminar" OnClientClick="confirm('¿Esta seguro de eliminar este cliente?');"
                CausesValidation="false" Visible="false" onclick="BEliminar_Click" />
        </td>
        <td colspan="3" align="right">
            <asp:Button runat="server" ID="BAceptar" Text="Aceptar" 
                onclick="BAceptar_Click" />
            <asp:Button runat="server" ID="BCancelar" Text="Cancelar" 
                CausesValidation="false" onclick="BCancelar_Click" />
        </td>
    </tr>
</table>

<asp:GridView ID="GCliente" runat="server" AutoGenerateColumns="False" 
        DataSourceID="SCliente" EmptyDataText="No se encontraron clientes" Width="100%" 
        DataKeyNames="documento" onselectedindexchanged="GCliente_SelectedIndexChanged">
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
        <asp:BoundField HeaderText="Documento" SortExpression="documento" DataField="documento" />
        <asp:BoundField HeaderText="Nombre" SortExpression="nombre" DataField="nombre" ItemStyle-Width="100%" ItemStyle-Wrap="false" />
        <asp:BoundField HeaderText="Teléfono" SortExpression="telefono" DataField="telefono" />
        <asp:BoundField HeaderText="Dirección" SortExpression="direccion" DataField="direccion" ItemStyle-Wrap="false" />
        <asp:BoundField HeaderText="Email" SortExpression="email" DataField="email" />
        <asp:BoundField HeaderText="CAC" SortExpression="cac" DataField="cac" ItemStyle-Wrap="false" />
    </Columns>
</asp:GridView>
    <asp:SqlDataSource ID="SCliente" runat="server" 
        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
        SelectCommand="SELECT documento,cliente.nombre,telefono,direccion,email,cac.nombre AS cac
            FROM cliente 
            LEFT JOIN shared AS cac ON (cac.id=cliente.cac)
            ORDER BY nombre;">
    </asp:SqlDataSource>
</asp:Content>