<%@ Page Title="Consulta por IMEI" Language="C#" MasterPageFile="~/ingreso.master" AutoEventWireup="true" CodeFile="imei.aspx.cs" Inherits="imei" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<style type="text/css">
.encabezado {
    background:transparent url(imagenes/header.gif);
}
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table width="100%" border="0">
  <tr>
    <td>
    <asp:Panel ID="Panel1" runat="server" DefaultButton="Buscar">
    <table width="100%" border="0">
      <tr>
        <td align="right">IMEI</td>
        <td align="left">
            <asp:TextBox ID="TIMEI" runat="server"></asp:TextBox>
            <asp:Button ID="Buscar" runat="server" onclick="Buscar_Click" Text="Buscar" />
          </td>
      </tr>
    </table>
    </asp:Panel>
    </td>
  </tr>
  <tr>
    <td>
        <asp:Panel ID="Panel2" runat="server">
            <asp:GridView ID="GResultados" runat="server" AutoGenerateColumns="False" 
                CellPadding="4" ForeColor="#333333" ShowHeader="true">
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                <Columns>
                    <asp:HyperLinkField HeaderText="ODS" DataTextField="ODS" DataNavigateUrlFields="ODS" DataNavigateUrlFormatString="~/ods.aspx?ods={0}"/>
                    <asp:HyperLinkField HeaderText="MIN" DataTextField="MIN" DataNavigateUrlFields="ODS" DataNavigateUrlFormatString="~/ods.aspx?ods={0}"/>
                    <asp:HyperLinkField HeaderText="Fecha de Ingreso" DataTextField="Ingreso" DataNavigateUrlFields="ODS" DataNavigateUrlFormatString="~/ods.aspx?ods={0}"/>
                </Columns>
                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" CssClass="encabezado" />
                <EditRowStyle BackColor="#999999" />
                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
            </asp:GridView>
        </asp:Panel>
    </td>
  </tr>
  <tr>
    <td align="center">
    	<asp:Label ID="LMensaje" runat="server" ForeColor="Red"></asp:Label>
    </td>
  </tr>
</table>
</asp:Content>

