<%@ Page Title="Homologación" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="homologacion.aspx.cs" Inherits="sit_homologacion" %>
<%@ Register Src="~/sit/Modelo.ascx" TagName="Modelo" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <asp:Panel runat="server" ID="P" DefaultButton="BDescargar">
    <table>
        <tr>
            <td>Modelo</td>
            <td><uc1:Modelo ID="UCModelo" runat="server"/></td>
        </tr>
        <tr>
            <td>IMEI</td>
            <td><asp:TextBox runat="server" ID="TIMEI"></asp:TextBox></td>
            <td><asp:Button runat="server" ID="BDescargar" OnClick="BDescargar_Click" Text="Descargar" /></td>
            <td style="width: 100%"></td>
        </tr>
        <tr>
            <td colspan="4">
                <asp:Label runat="server" ID="LMessage" ForeColor="Red"></asp:Label>
            </td>
        </tr>
    </table>
    </asp:Panel>
</asp:Content>