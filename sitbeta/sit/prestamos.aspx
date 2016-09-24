<%@ Page Title="Prestamos" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="prestamos.aspx.cs" Inherits="sit_prestamos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<table>
    <tr>
        <td colspan="3">
        Consideraciones para importar los prestamos
        <ul>
            <li>Los archivos deben tener en la primera línea los titulos de las columnas.</li>
            <li>Despues de una columna con el título en blanco el resto son omitidas.</li>
            <li>Las unicas columnas obligatorias son ODS,IMEI_PRESTAMO,MODELO,FECHA_PRESTAMO.</li>
            <li>La fecha debe estar en formato 'dd/mm/yyyy'.</li>
            <li>El IMEI debe cumplir con los requisitos del <a href="http://es.wikipedia.org/wiki/Algoritmo_de_Luhn" target="_blank">algoritmo de Luhn</a>.</li>
            <li>El modelo del telefono debe ser la referencia comercial o el nombre del modelo en SIT.</li>
            <li>El archivo debe estar codificado en UTF-7.</li>
            <li>El separador de comas es ';'.</li>
        </ul>
        </td>
    </tr>
    <tr>
        <td>Importar archivo separador por comas (Max: 20MB)</td>
        <td><asp:FileUpload runat="server" ID="FImportar" /></td>
        <td><asp:Button runat="server" ID="BImportar" Text="Importar" ValidationGroup="archivo" onclick="BImportar_Click" /></td>
    </tr>
    <tr>
        <td colspan="3">
            <asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label>
            <asp:RegularExpressionValidator ValidationGroup="archivo" ID="RFoto1" SetFocusOnError="true" ValidationExpression="^.+\.((csv)|(CSV))$" Display="Dynamic" ControlToValidate="FImportar" runat="server" ErrorMessage="Por favor seleccione un archivo csv valido."></asp:RegularExpressionValidator>
            <asp:RequiredFieldValidator ValidationGroup="archivo" ControlToValidate="FImportar" ErrorMessage="Por favor seleccione un archivo." ID="RFFoto1" runat="server" Display="Dynamic" SetFocusOnError="true"></asp:RequiredFieldValidator>
        </td>
    </tr>
</table>
</asp:Content>

