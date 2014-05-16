<%@ Page Title="Almacén" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="almacen.aspx.cs" Inherits="fabricante_almacen" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<asp:GridView ID="GMarcas" runat="server" AutoGenerateColumns="False" 
        GridLines="None" ShowHeader="False" EmptyDataText="No se encontraron archivos">
    <RowStyle CssClass="GridRow"></RowStyle>
    <FooterStyle CssClass="GridFooter"></FooterStyle>
    <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
    <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
    <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
    <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
    <Columns>
        <asp:HyperLinkField DataNavigateUrlFields="Id" DataNavigateUrlFormatString="~/fabricante/almacen.aspx?marca={0}" DataTextField="Nombre" />
    </Columns>
</asp:GridView>
</asp:Content>

