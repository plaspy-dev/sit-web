<%@ Page Title="Motorola" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="respuesta.aspx.cs" Inherits="motorola_respuesta" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <table style="border-collapse: collapse;">
        <tr>
            <td colspan="2" class="tdHeader"><div>Respuesta</div></td>
        </tr>
        <tr>
            <td class="tdl">ODS</td>
            <td class="tdr"><asp:Label runat="server" Font-Bold="true" ID="LODS"></asp:Label></td>
        </tr>
        <tr>
            <td class="tdl">Work Order</td>
            <td class="tdr"><asp:Label runat="server" ID="LWorkOrder" Font-Bold="true"></asp:Label></td>
        </tr>
        <tr>
            <td class="tdl">Respuesta</td>
            <td class="tdr"><asp:Label runat="server" Font-Bold="true" ID="LRespuesta"></asp:Label></td>
        </tr>
        <tr>
            <td colspan="2" class="tdl tdr"><hr /></td>
        </tr>
        <tr>
            <td class="tdl tdb"></td>
            <td class="tdr tdb" style="text-align: right;">
                <asp:Button runat="server" ID="BReintentar" Visible="false" Text="Reintentar" OnClick="BReintentar_Click" />
                <asp:Button runat="server" ID="BRespuesta" Text="Continuar" OnClick="BRespuesta_Click" />
            </td>
        </tr>
    </table>
</asp:Content>