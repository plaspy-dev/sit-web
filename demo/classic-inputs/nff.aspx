<%@ Page Title="No presenta falla" Language="C#" MasterPageFile="~/vacia.master" AutoEventWireup="true" CodeFile="nff.aspx.cs" Inherits="nff" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table>
        <tr>
            <td colspan="2" class="GridHeader" style="text-align: center; font-size: 15px;"><asp:Label runat="server" ID="LODS"></asp:Label></td>
        </tr>
        <tr>
            <td colspan="2" class="GridHeader">Soportes</td>
        </tr>
        <tr>
            <td colspan="2">
            <asp:GridView ID="GArchivos" runat="server" AllowSorting="True" 
                AutoGenerateColumns="False" EmptyDataText="No hay archivos" ShowHeader="False" 
                DataKeyNames="name" GridLines="None" 
                onselectedindexchanged="GArchivos_SelectedIndexChanged" >
                <Columns>
                    <asp:CommandField SelectText="Eliminar" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/imagenes/eliminar.gif" />
                    <asp:TemplateField>
                        <ItemTemplate>
                            <span>
                                <a href='<%# string.Format("archivo/archivo.ashx?f={0}&ods={1}", Eval("name"), Eval("ods")) %>'><%# Eval("name") %></a>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Tamaño" DataField="tamano" ItemStyle-HorizontalAlign="Right" ItemStyle-Wrap="false" />
                </Columns>
            </asp:GridView>
            </td>
        </tr>
        <tr>
            <td colspan="2" nowrap="nowrap">
                <asp:FileUpload ID="FArchivo" runat="server" />
                <asp:RegularExpressionValidator ValidationGroup="archivo" ID="RFoto1" SetFocusOnError="true" ValidationExpression="^.+\.((docx)|(DOCX)|(doc)|(DOC)|(pdf)|(PDF)|(jpg)|(JPG)|(gif)|(GIF)|(jpeg)|(JPEG)|(png)|(PNG))$" Display="Dynamic" ControlToValidate="FArchivo" runat="server" ErrorMessage="Por favor seleccione un archivo de valido.">*</asp:RegularExpressionValidator>
                <asp:RequiredFieldValidator ValidationGroup="archivo" ControlToValidate="FArchivo" ErrorMessage="Por favor seleccione un archivo." ID="RFFoto1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                <asp:Button runat="server" ValidationGroup="archivo" ID="BSubir" Text="Subir" onclick="BSubir_Click" />
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary runat="server" ID="Validador1" />
                <asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="2" align="right"><asp:Button runat="server" ID="BAceptar" 
                    Text="Aceptar" onclick="BAceptar_Click" /><asp:Button runat="server" 
                    ID="BCancelar" Text="Cancelar" CausesValidation="false" 
                    onclick="BCancelar_Click" /></td>
        </tr>
    </table>
</asp:Content>

