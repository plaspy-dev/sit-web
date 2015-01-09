<%@ Page Title="Consultor" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="consultor.aspx.cs" Inherits="sit_consultor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <table style="border-collapse: collapse;">
        <tr>
            <td>CAV</td>
            <td><asp:DropDownList ID="DCAC" runat="server" DataSourceID="SCAC" CssClass="anchomaxcombo"
                        DataTextField="nombre" DataValueField="id">
                    </asp:DropDownList>
                <asp:SqlDataSource ID="SCAC" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=5 AND (szReservado IS NULL OR szReservado!=-1) AND (extra IS NULL OR extra!=-1) ORDER BY nombre">
                </asp:SqlDataSource>
            </td>
            <asp:PlaceHolder runat="server" ID="PM" Visible="false">
            <td>ODS</td>
            <td><asp:HyperLink runat="server" ID="HODS" NavigateUrl="~/ODS/Ingreso?ods=" Target="_blank"></asp:HyperLink></td>
            </asp:PlaceHolder>
        </tr>
        <tr>
            <td colspan="4" class="tdHeader">Datos de usuario</td>
        </tr>
        <tr>
            <td class="tdl">Documento<asp:RegularExpressionValidator ControlToValidate="TDocumento" ValidationExpression="^[0-9]+$" ID="REntero" runat="server" 
	                                    ErrorMessage="Por favor ingrese un documento sin puntos, ni guiones." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator>
                <asp:RegularExpressionValidator ControlToValidate="TDocumento" ValidationExpression="^[0-9]{6,}$" ID="R8" runat="server" 
	                                    ErrorMessage="Por favor ingrese un documento de mínimo 6 digitos." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator>
                <asp:RequiredFieldValidator ControlToValidate="TDocumento" ErrorMessage="Por favor ingrese un documento." 
	                ID="R5" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
            </td>
            <td><asp:TextBox runat="server" ID="TDocumento"></asp:TextBox></td>
            <td>Tipo</td>
            <td class="tdr"><asp:RadioButtonList runat="server" ID="RTipo" RepeatColumns="2">
                <asp:ListItem Text="Final" Value="" Selected="True"></asp:ListItem>
                <asp:ListItem Text="Distribuidor" Value="1"></asp:ListItem>
                </asp:RadioButtonList></td>
        </tr>
        <tr class="altrow">
            <td class="tdl">Nombres<asp:RequiredFieldValidator ControlToValidate="TNombres" ErrorMessage="Por favor ingrese un nombre." 
	            ID="R6" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
            <td><asp:TextBox runat="server" ID="TNombres"></asp:TextBox></td>
            <td>Apellidos</td>
            <td class="tdr"><asp:TextBox runat="server" ID="TApellidos"></asp:TextBox></td>
        </tr>
        <tr>
            <td class="tdl">MIN<asp:RegularExpressionValidator ControlToValidate="TMIN" ValidationExpression="^[0-9]+$" ID="R1" runat="server" 
	                                    ErrorMessage="Por favor ingrese un numero entero." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator></td>
            <td><asp:TextBox runat="server" ID="TMIN"></asp:TextBox></td>
            <td>Dirección</td>
            <td class="tdr"><asp:TextBox runat="server" ID="TDireccion"></asp:TextBox></td>
        </tr>
        <tr>
            <td colspan="4" class="tdHeader">Información de contacto</td>
        </tr>
        <tr class="altrow">
            <td class="tdl">Teléfono fijo<asp:RegularExpressionValidator ControlToValidate="TTelefono" ValidationExpression="^[0-9]+$" ID="R2" runat="server" 
	                                    ErrorMessage="Por favor ingrese un numero entero." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator></td>
            <td><asp:TextBox runat="server" ID="TTelefono"></asp:TextBox></td>
            <td>Teléfono móvil<asp:RegularExpressionValidator ControlToValidate="TMovil" ValidationExpression="^[0-9]+$" ID="R3" runat="server" 
	                                    ErrorMessage="Por favor ingrese un numero entero." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator></td>
            <td class="tdr"><asp:TextBox runat="server" ID="TMovil"></asp:TextBox></td>
        </tr>
        <tr>
            <td class="tdl">Correo electrónico<asp:RegularExpressionValidator ID="R4" ControlToValidate="TCorreo" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" runat="server" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Por favor ingrese una dirección de correo electrónico valida.">*</asp:RegularExpressionValidator></td>
            <td class="tdr" colspan="3"><asp:TextBox runat="server" Width="99%" ID="TCorreo"></asp:TextBox></td>
        </tr>
        <tr class="altrow">
            <td colspan="4" class="tdl tdr">Falla relacionada</td>
        </tr>
        <tr>
            <td colspan="4" class="tdl tdr"><asp:TextBox runat="server" ID="TFalla" Width="99%" TextMode="MultiLine"></asp:TextBox></td>
        </tr>
        <tr class="altrow">
            <td>
                <asp:HyperLink runat="server" ID="HArchivo" Text="Soporte"></asp:HyperLink>
                <asp:RegularExpressionValidator ControlToValidate="FArchivo" ID="RA" SetFocusOnError="true" ValidationExpression="^.+\.((jpg)|(JPG)|(jpeg)|(JPEG))$" Display="Dynamic" runat="server" ErrorMessage="Por favor seleccione un archivo de imagen con formato jpg.">*</asp:RegularExpressionValidator>
            </td>
            <td><asp:FileUpload runat="server" ID="FArchivo" /></td>
        </tr>
        <tr class="altrow">
            <td colspan="4"><asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label> <asp:ValidationSummary runat="server" ID="V" /></td>
        </tr>
        <tr>
            <td colspan="4" align="right">
                <asp:Button runat="server" ID="BAceptar" Text="Aceptar" OnClick="BAceptar_Click" />
                <asp:Button runat="server" ID="BCancelar" Text="Cancelar" CausesValidation="false" OnClick="BCancelar_Click" />
            </td>
        </tr>
    </table>
</asp:Content>

