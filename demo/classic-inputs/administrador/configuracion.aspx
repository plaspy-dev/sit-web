<%@ Page Title="Configuración" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="configuracion.aspx.cs" Inherits="administrador_configuracion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<fieldset>
    <legend>Estados a mostrar</legend>
    <asp:CheckBoxList runat="server" ID="CEstado" DataSourceID="SEstado" DataValueField="id" DataTextField="nombre">
    </asp:CheckBoxList>
    <asp:SqlDataSource ID="SEstado" runat="server" 
        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
        SelectCommand="SELECT id AS id, nombre FROM shared WHERE nReservado IN (14,25) AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre">
    </asp:SqlDataSource>
    <br />
    <asp:Label runat="server" ID="LMensaje" Text="" ForeColor="Red"></asp:Label>
    <div align="right">
        <asp:Button runat="server" ID="BAceptar" Text="Aceptar" 
            onclick="BAceptar_Click" />
        <asp:Button runat="server" ID="BCancelar" Text="Cancelar" 
            CausesValidation="false" onclick="BCancelar_Click" />
    </div>
</fieldset>
</asp:Content>

