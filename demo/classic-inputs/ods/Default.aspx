<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="ods_Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Consulta ODS</title>
    <link rel="Stylesheet" type="text/css" href="<%=SITVersion.CssPath("fontawesome/css/font-awesome.min.css")%>" />
    <link rel="Stylesheet" type="text/css" href="<%= ResolveClientUrl("~/ods/estilo.css")%>" />
    <script type="text/javascript" src="<%=SITVersion.JSPath("jquery-1.11.1.min.js")%>"></script>
    <script type="text/javascript">
        $(function () {
            var $i = $("<a href='#' title='" + ayuda + "'><i class='fa fa-question-circle'></i></a>");
            $("#rd tr td:contains('Estado actual ')").append($i);
            $i.click(function () {
                alert(ayuda);
                return false;
            });
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:Panel runat="server" ID="P" DefaultButton="BBuscar">
            ODS o IMEI <asp:TextBox runat="server" ID="TODS"></asp:TextBox> <asp:Button runat="server" ID="BBuscar" Text="Buscar" OnClick="BBuscar_Click" />
            <br /><br />
            <asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label>
            <asp:RequiredFieldValidator ControlToValidate="TODS" ErrorMessage="Por favor ingrese un numero de ODS o IMEI." 
	            ID="R" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ControlToValidate="TODS" ValidationExpression="^[0-9]+$" ID="REntero" runat="server" 
	                ErrorMessage="Por favor ingrese un numero entero." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator>
        </asp:Panel>
        <asp:Repeater runat="server" ID="RDatos">
            <HeaderTemplate><table id="rd"></HeaderTemplate>
            <FooterTemplate></table></FooterTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("Id") %></td>
                    <td><%# Eval("Nombre") %></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
        <asp:Panel runat="server" ID="PN" DefaultButton="BNotificar" Visible="false">
            <br />Notifiqueme cuando este listo <asp:TextBox runat="server" ID="TEmail"></asp:TextBox> <asp:Button runat="server" ValidationGroup="email" Text="Notificar" ID="BNotificar" OnClick="BNotificar_Click" />
            <asp:RequiredFieldValidator ControlToValidate="TEmail" ErrorMessage="Por favor ingrese una dirección de correo electrónica." 
	            ID="R1" runat="server" Display="Dynamic" SetFocusOnError="true" ValidationGroup="email"></asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="R2" ControlToValidate="TEmail" ValidationGroup="email" ErrorMessage="Por favor ingrese una correo electrónico valido." Display="Dynamic" SetFocusOnError="true" 
                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" runat="server" ></asp:RegularExpressionValidator>
        </asp:Panel>
    </div>
    </form>
</body>
</html>
