<%@ Page Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="casos.aspx.cs" Inherits="amdocs_casos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <asp:Panel runat="server" ID="PD" DefaultButton="BBuscar">
    <table style="width: 100%;">
        <tr>
            <td class="px">Caso SIT Web</td>
            <td class="px"><asp:TextBox runat="server" ID="TCaso" AutoPostBack="true" OnTextChanged="TCaso_TextChanged"></asp:TextBox></td>
            <td class="px"><asp:Button runat="server" ID="BBuscar" Text="Buscar" CausesValidation="false" OnClick="BBuscar_Click" /></td>
            <td class="px"></td>
            <td style="width: 100%;"></td>
        </tr>
        <tr>
            <td>Fecha</td>
            <td class="nw"><asp:Label runat="server" ID="LFecha"></asp:Label></td>
            <td>Cliente</td>
            <td class="nw"><asp:Label runat="server" ID="LCliente"></asp:Label></td>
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
            <td>Atributos Flexibles</td>
            <td colspan="4" style="word-break: break-word;"><asp:Label runat="server" ID="LFlexibles"></asp:Label></td>
        </tr>
        <tr>
            <td class="nowrap">Atributos adicionales</td>
            <td colspan="4"><asp:Label runat="server" ID="LAdicionales"></asp:Label></td>
        </tr>
        <tr>
            <td colspan="4">
                <asp:ValidationSummary runat="server" ID="V" />
                <asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="4" align="right">
                <asp:HyperLink runat="server" ID="HBus" NavigateUrl="~/webservices/checkbus.ashx" Target="_blank" Text="CheckBus"></asp:HyperLink>
                <asp:Button runat="server" ID="BAceptar" Text="Aceptar" OnClick="BAceptar_Click" />
                <asp:Button runat="server" ID="BCancelar" Text="Cancelar" CausesValidation="false" OnClick="BCancelar_Click" />
            </td>
        </tr>
    </table>
    </asp:Panel>
</asp:Content>