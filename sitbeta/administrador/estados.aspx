<%@ Page Title="Estados" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="estados.aspx.cs" Inherits="administrador_estados" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<asp:Panel ID="Panel1" runat="server" DefaultButton="BAceptar">
    <table width="100%" border="0">
  <tr>
    <td valign="top"><table width="100%" border="0">
      <tr>
        <td>
<table width="100%" border="0">
          <tr>
            <td width=1>Nombre</td>
            <td>
                <asp:TextBox ID="TNombre" runat="server"></asp:TextBox>
              </td>
            <td>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                    ControlToValidate="TNombre" Display="Dynamic" 
                    ErrorMessage="Por favor ingrese un nombre." SetFocusOnError="True"></asp:RequiredFieldValidator>
              </td>
          </tr>
          <tr>
            <td>Descripción</td>
            <td>
                <asp:TextBox ID="TDescripcion" runat="server" EnableViewState="False"></asp:TextBox>
              </td>
            <td align="right">
                <asp:HiddenField ID="HId" runat="server" />
              </td>
          </tr>
            <td class="nowrap">Estado que aplica</td>
            <td><asp:DropDownList ID="DEstado" runat="server" DataSourceID="SEstado" AppendDataBoundItems="true"
                    DataTextField="nombre" DataValueField="id">
                    <asp:ListItem Text="(Todos)" Value=""></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SEstado" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id AS id, nombre FROM shared WHERE nReservado IN (14,25) AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre">
                </asp:SqlDataSource>
            </td>
          <tr>
            <td></td>
            <td><asp:CheckBox runat="server" ID="CPersonaContactada" Text="Requiere persona contactada" CssClass="nowrap" /></td>
          </tr>
          <tr>
              <td>&nbsp;</td>
              <td><asp:CheckBox runat="server" ID="CCerrarLlamada" Text="Cierra el caso" /></td>
              <td align="right">&nbsp;</td>
          </tr>
          <tr>
            <td></td>
            <td><asp:CheckBox runat="server" ID="CDomicilio" Text="Requiere domicilio" /></td>
          </tr>
          <tr>
            <td></td>
            <td><asp:CheckBox runat="server" ID="CStatus" Text="No requiere status" /></td>
          </tr>
          <tr>
              <td>Acción</td>
              <td><asp:RadioButtonList runat="server" ID="RAccion">
                <asp:ListItem Text="(Ninguna)" Value="0" Selected="True"></asp:ListItem>
                <asp:ListItem Text="Genera domicilio" Value="2"></asp:ListItem>
                <asp:ListItem Text="Genera PQR" Value="4"></asp:ListItem>
              </asp:RadioButtonList>
              <td align="right">&nbsp;</td>
          </tr>
          <tr>
            <td>&nbsp;</td>
            <td align="right">
                <asp:Button ID="BAceptar" runat="server" Text="Aceptar" onclick="BAceptar_Click" />
                <asp:Button ID="BCancelar" runat="server" CausesValidation="False" Text="Cancelar" onclick="BCancelar_Click" />
              </td>
            <td width="100%"></td>
          </tr>
        </table></td>
      </tr>
      <tr>
        <td>
            <asp:GridView ID="GResultado" runat="server" AutoGenerateColumns="False" Width="100%"
                DataKeyNames="id" DataSourceID="SResultados" AllowSorting="true" 
                onselectedindexchanged="GResultado_SelectedIndexChanged" 
                onrowdatabound="GResultado_RowDataBound" >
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
                    <asp:BoundField DataField="nombre" HeaderText="Nombre" SortExpression="nombre" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="descripcion" HeaderText="Descripción" SortExpression="descripcion" ItemStyle-Width="100%" />
                    <asp:BoundField DataField="estado" HeaderText="Estado" SortExpression="estado" ItemStyle-Wrap="false" NullDisplayText="(Todos)" />
                    <asp:TemplateField HeaderText="Cierra el caso" SortExpression="parametro1" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:CheckBox runat="server" Enabled="false" ID="CCierra" Checked='<%# Eval("parametro1")==DBNull.Value ? false : (Convert.ToInt32(Eval("parametro1"))&1)==1 %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Requiere persona contactada" SortExpression="parametro1" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:CheckBox runat="server" Enabled="false" ID="CContacto" Checked='<%# Eval("parametro1")==DBNull.Value ? false : (Convert.ToInt32(Eval("parametro1"))&64)==64 %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Requiere domicilio" SortExpression="parametro1" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:CheckBox runat="server" Enabled="false" ID="CDom" Checked='<%# Eval("parametro1")==DBNull.Value ? false : (Convert.ToInt32(Eval("parametro1"))&128)==128 %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="No requiere status" SortExpression="parametro1" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:CheckBox runat="server" Enabled="false" ID="CRS" Checked='<%# Eval("parametro1")==DBNull.Value ? false : (Convert.ToInt32(Eval("parametro1"))&256)==256 %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="parametro1" HeaderText="Acción" SortExpression="parametro1" ItemStyle-Wrap="false" />
                </Columns>
            </asp:GridView>
            <asp:SqlDataSource ID="SResultados" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT shared.id, shared.nombre, shared.descripcion,shared.parametro1,estados.nombre AS estado
                            FROM shared 
                            LEFT JOIN shared AS estados ON (estados.id=shared.extra)
                            WHERE shared.nReservado=10001 AND shared.szReservado IS NULL" 
                DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id" >
                <SelectParameters></SelectParameters>
            </asp:SqlDataSource>
          </td>
      </tr>
    </table></td>
  </tr>
</table>
</asp:Panel>
</asp:Content>

