<%@ Page Title="Fuera de garantía" Language="C#" MasterPageFile="~/vacia.master" AutoEventWireup="true" CodeFile="ffg.aspx.cs" Inherits="ffg" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table>
    <tr>
        <td colspan="2" class="GridHeader" style="text-align: center; font-size: 15px;"><asp:Label runat="server" ID="LODS"></asp:Label></td>
    </tr>
    <tr>
        <td colspan="2" class="GridHeader">Diagnóstico</td>
    </tr>
    <tr>
        <td colspan="2">
            <asp:DataList runat="server" ID="DDiagnostico" DataSourceID="SDiagnostico" 
                DataKeyField="id" RepeatColumns="2">
                <ItemTemplate>
                    <asp:CheckBox runat="server" ID="CD" Text='<%# Eval("nombre") %>' Checked='<%# (Eval("estado").ToString()=="" || Eval("estado").ToString()=="0") ? false : true %>' />
                </ItemTemplate>
            </asp:DataList>
            <asp:SqlDataSource ID="SDiagnostico" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT shared.szReservado AS id, shared.nombre,descripcion.diagnostico_fg&shared.szReservado AS estado FROM shared
                    LEFT JOIN descripcion ON (descripcion.id=@ods)
                    WHERE shared.nReservado=32 AND shared.szReservado!=-1
                    ORDER BY shared.nombre;">
                    <SelectParameters>
                        <asp:QueryStringParameter Name="ods" QueryStringField="ods" />
                    </SelectParameters>
            </asp:SqlDataSource>
        </td>
    </tr>
    <tr>
        <td colspan="2" class="GridHeader">Evidencia fotografica</td>
    </tr>
    <tr>
        <td><asp:ImageButton runat="server" ID="IFoto1" AlternateText="No hay foto" CausesValidation="false" /></td>
        <td><asp:ImageButton runat="server" ID="IFoto2" AlternateText="No hay foto" CausesValidation="false" /></td>
    </tr>
    <tr>
        <td><asp:FileUpload ID="FFoto1" runat="server" />
            <asp:RegularExpressionValidator ID="RFoto1" SetFocusOnError="true" ValidationExpression="^.+\.((jpg)|(JPG)|(gif)|(GIF)|(jpeg)|(JPEG)|(png)|(PNG))$" Display="Dynamic" ControlToValidate="FFoto1" runat="server" ErrorMessage="Por favor seleccione un archivo de imagen valido.">*</asp:RegularExpressionValidator>
            <asp:RequiredFieldValidator ControlToValidate="FFoto1" ErrorMessage="Por favor seleccione una imagen." ID="RFFoto1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
        </td>
        <td><asp:FileUpload ID="FFoto2" runat="server" />
            <asp:RegularExpressionValidator ID="RFoto2" SetFocusOnError="true" ValidationExpression="^.+\.((jpg)|(JPG)|(gif)|(GIF)|(jpeg)|(JPEG)|(png)|(PNG))$" Display="Dynamic" ControlToValidate="FFoto2" runat="server" ErrorMessage="Por favor seleccione un archivo de imagen valido.">*</asp:RegularExpressionValidator>
            <asp:RequiredFieldValidator ControlToValidate="FFoto2" ErrorMessage="Por favor seleccione una imagen." ID="RFFoto2" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
        </td>
    </tr>
    <tr>
        <td>Comentarios</td>
        <td><asp:TextBox runat="server" ID="TComentarios" TextMode="MultiLine" Width="98%"></asp:TextBox></td>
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