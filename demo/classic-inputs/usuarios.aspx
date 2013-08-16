<%@ Page Title="Usuarios" Language="C#" MasterPageFile="~/ingreso.master" AutoEventWireup="true" CodeFile="usuarios.aspx.cs" Inherits="usuarios" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table>
        <tr>
            <td>
                Nombre</td>
            <td>
                <asp:TextBox ID="m_ENombre" runat="server"></asp:TextBox></td>
            <td>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="m_ENombre"
                    Display="Dynamic" ErrorMessage="Por favor ingrese un nombre" SetFocusOnError="True"></asp:RequiredFieldValidator></td>
        </tr>
        <tr>
            <td>
                Usuario</td>
            <td>
                <asp:TextBox ID="m_EUsuario" runat="server"></asp:TextBox></td>
            <td>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="m_EUsuario"
                    Display="Dynamic" ErrorMessage="Por favor ingrese un usuario" SetFocusOnError="True"></asp:RequiredFieldValidator></td>
        </tr>
    <tr>
        <td>
            Grupo</td>
        <td>
            <asp:DropDownList ID="m_CBGrupo" runat="server">
                <asp:ListItem Value="3">Consulta ODS</asp:ListItem>
                <asp:ListItem Value="2">Usuarios Estandar</asp:ListItem>
                <asp:ListItem Value="1">Administradores</asp:ListItem>
            </asp:DropDownList></td>
        <td>
        </td>
    </tr>
    <tr>
        <td>
            Marcas</td>
        <td>
            <asp:GridView ID="GMarcas" runat="server" AutoGenerateColumns="False" 
                CellPadding="4" ForeColor="#333333" GridLines="None" ShowHeader="False">
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <Columns>
                    <asp:TemplateField HeaderText=" ">
                        <ItemTemplate>
                            <asp:CheckBox ID="Enabled" runat="server" Checked='<%# Eval("enable") %>'/>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="marca" HeaderText="Todas" />
                </Columns>
                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <EditRowStyle BackColor="#999999" />
                <RowStyle BackColor="#EDF7FE" ForeColor="#333333" />
                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
            </asp:GridView></td>
        <td>
            &nbsp;</td>
    </tr>
        <tr>
            <td>
                Contrase&ntilde;a</td>
            <td>
                <asp:TextBox ID="m_EContrasena" runat="server" TextMode="Password"></asp:TextBox></td>
            <td>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="m_EContrasena"
                    Display="Dynamic" ErrorMessage="Por favor ingrese una contraseña" SetFocusOnError="True"></asp:RequiredFieldValidator></td>
        </tr>
        <tr>
            <td>
                Confirmar</td>
            <td>
                <asp:TextBox ID="m_EConfirmar" runat="server" TextMode="Password"></asp:TextBox></td>
            <td>
                <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="m_EContrasena"
                    ControlToValidate="m_EConfirmar" Display="Dynamic" ErrorMessage="Las contraseñas no coinciden"
                    SetFocusOnError="True"></asp:CompareValidator></td>
        </tr>
        <tr>
            <td>
                <asp:HiddenField ID="m_HId" runat="server" />
            </td>
            <td>
            </td>
            <td>
                <asp:Button ID="m_BInsertar" runat="server" OnClick="m_BInsertar_Click" Text="Nuevo" />
                <asp:Button ID="m_BCancelar" runat="server" OnClick="m_BCancelar_Click" Text="Cancelar" CausesValidation="False" />
                <asp:Button ID="m_BEliminar" runat="server" CausesValidation="False" OnClick="m_BEliminar_Click"
                    Text="Eliminar" Visible="False" /></td>
        </tr>
    </table>
    <asp:Label ID="m_SMensaje" runat="server"></asp:Label><br />
    <asp:GridView ID="GridView1" runat="server" AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" 
        DataSourceID="SqlDataSource1" ForeColor="#333333" 
        OnSelectedIndexChanged="GridView1_SelectedIndexChanged" 
        EmptyDataText="No hay usuarios" OnRowDataBound="GridView1_RowDataBound"
         DataKeyNames="id">
        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
        <Columns>
            <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/imagenes/edit.gif"/>
            <asp:BoundField DataField="nombre" HeaderText="Nombre" SortExpression="nombre" ItemStyle-Wrap="false" />
            <asp:BoundField DataField="usuario" HeaderText="Usuario" SortExpression="usuario" ItemStyle-Wrap="false" />
            <asp:BoundField DataField="grupo" HeaderText="Grupo" SortExpression="grupo" ItemStyle-Wrap="false" />
            <asp:BoundField DataField="ingreso" HeaderText="Último ingreso" SortExpression="ingreso" ItemStyle-Wrap="false" />
            <asp:BoundField DataField="marcas" HeaderText="Marcas" SortExpression="marcas" ItemStyle-Wrap="false" />
        </Columns>
        <RowStyle BackColor="#EDF7FE" ForeColor="#333333" />
        <EditRowStyle BackColor="#999999" />
        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" CssClass="ui-widget-header" />
        <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" CssClass="ui-widget-header" />
        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
    </asp:GridView>
    <asp:SqlDataSource ID="SqlDataSource1" ConnectionString ="<%$ ConnectionStrings:MySQLConnectionString %>" 
    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>"
    runat="server" 
        SelectCommand="SELECT error from error">
    </asp:SqlDataSource>
    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="Select"
        TypeName="CTablaSQL"></asp:ObjectDataSource>
</asp:Content>

