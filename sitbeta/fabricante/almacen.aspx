<%@ Page Title="Almacén" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="almacen.aspx.cs" Inherits="fabricante_almacen" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .ntdc {
            padding-right: 50px;
            white-space: nowrap;
        }
        .ftdc {
            padding-left: 10px;
            white-space: nowrap;
            text-align: right;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <asp:GridView ID="GMarcas" runat="server" AutoGenerateColumns="False" DataKeyNames="Nombre"
        GridLines="None" ShowHeader="False" EmptyDataText="No se encontraron archivos" OnRowDeleting="GMarcas_RowDeleting">
    <RowStyle CssClass="GridRow"></RowStyle>
    <FooterStyle CssClass="GridFooter"></FooterStyle>
    <PagerStyle CssClass="GridPager"></PagerStyle>
    <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
    <HeaderStyle CssClass="GridHeader"></HeaderStyle>
    <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
    <Columns>
        <asp:TemplateField ItemStyle-CssClass="px">
	        <ItemTemplate><asp:LinkButton runat="server" ID="D" CssClass="btn btn-danger btn-xs" CausesValidation="False" CommandName="Delete" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton></ItemTemplate>
        </asp:TemplateField>
        <asp:HyperLinkField DataNavigateUrlFields="Nombre" DataNavigateUrlFormatString="~/Fabricante/Almacen/{0}" DataTextField="Nombre" ItemStyle-CssClass="ntdc" />
        <asp:BoundField DataField="TamanoH" HeaderText="Tamaño" ItemStyle-HorizontalAlign="Right" ItemStyle-Wrap="false" ItemStyle-Font-Bold="true" />
        <asp:BoundField DataField="Fecha" HeaderText="Modificación" ItemStyle-CssClass="ftdc" />
    </Columns>
</asp:GridView>
    <asp:PlaceHolder runat="server" ID="PSubir">
    <br />
    <table style="border-collapse: collapse; max-width: 500px;">
        <tr>
            <td colspan="3" class="tdHeader">Subir</td>
        </tr>
        <tr>
            <td colspan="3" class="tdl tdr">
                Para subir archivos puede subir archivos uno por uno siempre que comiencen con el nombre de la marca por ejemplo <b>Nokia</b>10245.xls, <b>Nokia</b>.doc, etc.<br />
                También puede subir varios archivos comprimidos en un archivo comprimido .zip, los archivos contenidos dentro del archivo comprimido en formato zip también deben cumplir la condición anterior.
            </td>
        </tr>
        <tr>
            <td colspan="3" class="tdl tdr">
                <asp:RequiredFieldValidator ControlToValidate="FArchivo" ErrorMessage="Por favor seleccione un archivo." 
	                ID="R" runat="server" Display="Dynamic" SetFocusOnError="true"></asp:RequiredFieldValidator>
                <asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label></td>
        </tr>
        <tr>
            <td class="tdl tdb">Archivo</td>
            <td class="tdb"><asp:FileUpload runat="server" ID="FArchivo" AllowMultiple="true" /></td>
            <td class="tdb tdr"><asp:Button runat="server" ID="BSubir" Text="Subir" OnClick="BSubir_Clicked" /></td>
        </tr>
    </table>
    </asp:PlaceHolder>
</asp:Content>

