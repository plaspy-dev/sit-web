<%@ Page Title="Equipos" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="equipos.aspx.cs" Inherits="sistemas_equipos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <table>
        <tr>
            <td>Nombre<asp:RequiredFieldValidator ControlToValidate="TNombre" ErrorMessage="Por favor ingrese un nombre." 
	            ID="R1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
            <td><asp:TextBox runat="server" ID="TNombre"></asp:TextBox></td>
        </tr>
        <tr>
            <td>Descripción</td>
            <td><asp:TextBox runat="server" ID="TDescripción"></asp:TextBox></td>
        </tr>
        <tr>
            <td colspan="2"><asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label>
                <asp:ValidationSummary runat="server" ID="V" />
            </td>
        </tr>
        <tr>
            <td colspan="2" align="right">
                <asp:Button runat="server" ID="BAceptar" Text="Aceptar" OnClick="BAceptar_Click" />
                <asp:Button runat="server" ID="BCancelar" Text="Cancelar" CausesValidation="false" OnClick="BCancelar_Click" />
            </td>
        </tr>
    </table>
    <br />
    <asp:GridView ID="GEquipos" runat="server" AutoGenerateColumns="False" DataSourceID="SEquipos" EmptyDataText="No se encontraron equipos" 
        AllowSorting="true" DataKeyNames="nombre"
        AllowPaging="true" PageSize="50" OnSelectedIndexChanged="GEquipos_SelectedIndexChanged">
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
            <asp:BoundField DataField="nombre" HeaderText="Equipo" SortExpression="nombre" ItemStyle-Wrap="false" />
            <asp:BoundField DataField="descripcion" HeaderText="Descripción" SortExpression="descripcion" ItemStyle-Width="100%" />
            <asp:BoundField DataField="ingreso" HeaderText="Ingreso" SortExpression="ingreso" ItemStyle-Wrap="false" />
            <asp:BoundField DataField="ip" HeaderText="IP" SortExpression="ip" ItemStyle-Wrap="false" />
        </Columns>
    </asp:GridView>
    <asp:PlaceHolder runat="server" ID="PSubir">
    <br />
    <table style="border-collapse: collapse;">
        <tr>
            <td colspan="4" class="tdHeader">Subir</td>
        </tr>
        <tr>
            <td colspan="4" class="tdl tdr">
                <asp:HyperLink runat="server" ID="HL" Text="Archivo Actual check.zip" NavigateUrl="~/Equipo/check.zip"></asp:HyperLink><br />
                Para subir el archivo que descargan los equipos es una archivo comprimido en formato .zip
            </td>
        </tr>
        <tr>
            <td colspan="4" class="tdl tdr">
                <asp:RequiredFieldValidator ValidationGroup="archivo" ControlToValidate="FArchivo" ErrorMessage="Por favor seleccione un archivo." 
	                ID="R" runat="server" Display="Dynamic" SetFocusOnError="true"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ValidationGroup="archivo" ControlToValidate="FArchivo" ID="RA" SetFocusOnError="true" ValidationExpression="^.+\.((zip)|(ZIP))$" Display="Dynamic" runat="server" ErrorMessage="Por favor seleccione un archivo comprimido con formato zip."></asp:RegularExpressionValidator>
        </tr>
        <tr>
            <td class="tdl tdb" style="width: 1px">Archivo</td>
            <td class="tdb" style="width: 1px"><asp:FileUpload runat="server" ID="FArchivo" AllowMultiple="true" /></td>
            <td class="tdb" style="width: 1px"><asp:Button runat="server" ValidationGroup="archivo" ID="BSubir" Text="Subir" OnClick="BSubir_Clicked" /></td>
            <td class="tdb tdr"></td>
        </tr>
    </table>
    </asp:PlaceHolder>
    <asp:SqlDataSource ID="SEquipos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
        SelectCommand="SELECT nombre, ingreso,ip,descripcion FROM registro_equipo ORDER BY ingreso DESC"
        DeleteCommand="DELETE FROM registro_equipo WHERE nombre=@nombre">
    </asp:SqlDataSource>
</asp:Content>

