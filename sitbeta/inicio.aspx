<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="inicio.aspx.cs" Inherits="inicio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<asp:Panel runat="server" ID="P" CssClass="alert alert-warning">
	<p>
        <i class="fa fa-2x fa-warning"></i><asp:HyperLink runat="server" ID="HContrasena" NavigateUrl="~/Contrasena"></asp:HyperLink>
    <asp:Label runat="server" ID="LExpira"></asp:Label>
	<!-- Archived installation comment removed from the public example. --></p>
</asp:Panel>
</asp:Content>