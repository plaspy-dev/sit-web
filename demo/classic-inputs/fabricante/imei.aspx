<%@ Page Title="Consulta por IMEI" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="imei.aspx.cs" Inherits="fabricante_imei" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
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
                <FooterStyle CssClass="GridFooter"></FooterStyle>
                <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                <Columns>
                    <asp:HyperLinkField HeaderText="ODS" DataTextField="ODS" DataNavigateUrlFields="ODS" ItemStyle-HorizontalAlign="Right" DataNavigateUrlFormatString="~/fabricante/ods.aspx?ods={0}"/>
                    <asp:HyperLinkField HeaderText="MIN" DataTextField="MIN" DataNavigateUrlFields="ODS" DataNavigateUrlFormatString="~/fabricante/ods.aspx?ods={0}"/>
                    <asp:HyperLinkField HeaderText="Fecha de Ingreso" DataTextField="Ingreso" ItemStyle-HorizontalAlign="Right" DataNavigateUrlFields="ODS" DataNavigateUrlFormatString="~/fabricante/ods.aspx?ods={0}"/>
                </Columns>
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

