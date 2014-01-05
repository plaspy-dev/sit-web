<%@ Page Title="Planillas" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="planillas.aspx.cs" Inherits="sit_planillas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <table>
        <tr>
            <td>Consulta</td>            
            <td>Incio<asp:RegularExpressionValidator ID="RegularExpressionValidator1" ControlToValidate="TInicio" ErrorMessage="Por favor ingrese una fecha valida" Display="Dynamic" SetFocusOnError="true" 
                    ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((19|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((19|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((19|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)))) (0[0-9]|1\d|2[0-3]):([0-5]\d)$" runat="server" >*</asp:RegularExpressionValidator></td>
            <td>Fin<asp:RegularExpressionValidator ID="RegularExpressionValidator2" ControlToValidate="TFin" ErrorMessage="Por favor ingrese una fecha valida" Display="Dynamic" SetFocusOnError="true" 
                    ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((19|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((19|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((19|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)))) (0[0-9]|1\d|2[0-3]):([0-5]\d)$" runat="server" >*</asp:RegularExpressionValidator></td>
            <td>CAC</td>
            <td>Digitador</td>
            <td>Guía</td>
            <td>Tipo</td>
            <td></td>
        </tr>
        <tr>
            <td><asp:DropDownList ID="DConsulta" runat="server" CssClass="anchomaxcombo" DataTextField="nombre" DataValueField="id">
                    <asp:ListItem Text="Ninunga" Value=""></asp:ListItem>
                </asp:DropDownList></td>
            <td><asp:TextBox runat="server" ID="TInicio" CssClass="fechahora"></asp:TextBox></td>
            <td><asp:TextBox runat="server" ID="TFin" CssClass="fechahora"></asp:TextBox></td>
            <td><asp:DropDownList ID="DCAC" runat="server" DataSourceID="SCAC" CssClass="anchomaxcombo"
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SCAC" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=5 AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre">
                </asp:SqlDataSource></td>
            <td><asp:DropDownList ID="DDigitador" runat="server" DataSourceID="SDigitador" CssClass="anchomaxcombo"
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SDigitador" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT nombre,id FROM usuarios WHERE grupo=2 AND estado IS NULL ORDER BY nombre;">
                </asp:SqlDataSource></td>
            <td><asp:TextBox runat="server" ID="TGuia"></asp:TextBox></td>
            <td></td>
            <td><asp:Button runat="server" ID="BRealizar" Text="Realizar" 
                    onclick="BRealizar_Click" /></td>
        </tr>
    </table>
</asp:Content>

