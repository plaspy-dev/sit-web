<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="inicio.aspx.cs" Inherits="inicio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<asp:HyperLink runat="server" ID="HContrasena" NavigateUrl="~/contrasena.aspx"></asp:HyperLink>
<asp:Label runat="server" ID="LExpira"></asp:Label>
</asp:Content>