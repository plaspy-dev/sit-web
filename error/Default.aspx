<%@ Page Title="Error en la aplicación" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="error_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <p align="center">
        Ha ocurrido un error en la aplicación, lo sentimos estamos trabajando en esto.<br />
        <img alt="" src="error.jpg" /><br />
        <asp:HyperLink runat="server" ID="LAtras" Text="Volver" Visible="false"></asp:HyperLink>
        </p>
</asp:Content>