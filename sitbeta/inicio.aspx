<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="inicio.aspx.cs" Inherits="inicio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<asp:Panel runat="server" ID="P" CssClass="ui-widget">
	<div class="ui-state-error ui-corner-all" style="padding: 0 .7em;">
		<p><span class="ui-icon ui-icon-alert" style="float: left; margin-right: .3em;"></span>
        <asp:HyperLink runat="server" ID="HContrasena" NavigateUrl="~/Contrasena"></asp:HyperLink>
        <asp:Label runat="server" ID="LExpira"></asp:Label>
		<!-- Archived installation comment removed from the public example. --></p>
	</div>
</asp:Panel>
</asp:Content>