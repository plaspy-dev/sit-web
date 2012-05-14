<%@ Page Title="Almacén" Language="C#" MasterPageFile="~/ingreso.master" AutoEventWireup="true" CodeFile="almacen.aspx.cs" Inherits="almacen" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
            <asp:GridView ID="GMarcas" runat="server" AutoGenerateColumns="False" 
                    GridLines="None" ShowHeader="False">
                <RowStyle BorderStyle="None" />
                <Columns>
                    <asp:HyperLinkField DataNavigateUrlFields="marca" DataNavigateUrlFormatString="~/archivos.aspx?marca={0}"  DataTextField="marca" />
                </Columns>
            </asp:GridView>
    
</asp:Content>