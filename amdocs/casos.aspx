<%@ Page Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="casos.aspx.cs" Inherits="amdocs_casos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <table>
        <tr>
        <td>Caso Amdocs</td>
        <td colspan="3">
            <asp:DropDownList ID="DAmdocsCase" runat="server" DataSourceID="SAmdocsCase" Width="100%"
                DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" AutoPostBack="True" OnSelectedIndexChanged="DAmdocsCase_SelectedIndexChanged">
            </asp:DropDownList>
            <asp:SqlDataSource ID="SAmdocsCase" runat="server" 
                ConnectionString="<%$ ConnectionStrings:AmdocsConnect %>" 
                ProviderName="<%$ ConnectionStrings:AmdocsConnect.ProviderName %>" 
                SelectCommand="SELECT id,CONCAT(id,'-',nombre,' ',apellido,'. ',creacion) AS nombre FROM amdocs_case ORDER BY id DESC;">
            </asp:SqlDataSource>
        </td>
    </tr>
        <tr>
            <td>Estado actual</td>
            <td><asp:DropDownList runat="server" ID="DAntiguoEstado" AppendDataBoundItems="true">
                <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
            </asp:DropDownList></td>
        </tr>
        <tr>
            <td>Nuevo estado<asp:RequiredFieldValidator ControlToValidate="DNuevoEstado" ErrorMessage="Por favor seleccione un nuevo estado." 
	            ID="R1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
            <td><asp:DropDownList runat="server" ID="DNuevoEstado" AppendDataBoundItems="true">
                <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
            </asp:DropDownList></td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary runat="server" ID="V" />
                <asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="2" align="right">
                <asp:HyperLink runat="server" ID="HBus" NavigateUrl="~/webservices/checkbus.ashx" Target="_blank" Text="CheckBus"></asp:HyperLink>
                <asp:Button runat="server" ID="BAceptar" Text="Aceptar" OnClick="BAceptar_Click" />
                <asp:Button runat="server" ID="BCancelar" Text="Cancelar" CausesValidation="false" OnClick="BCancelar_Click" />
            </td>
        </tr>
    </table>
</asp:Content>