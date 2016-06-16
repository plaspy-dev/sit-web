<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="ods_Default" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Consulta ODS</title>
    <link rel="Stylesheet" type="text/css" href="<%=SITVersion.CssPath("fontawesome/css/font-awesome.min.css")%>" />
    <link rel="Stylesheet" type="text/css" href="<%=SITVersion.CssPath("bootstrap.min.css")%>" />
    <% if (string.IsNullOrEmpty(Request.QueryString["f"])) {%>
        <link rel="Stylesheet" type="text/css" href="<%= ResolveClientUrl("~/ods/estilopanama.css")%>" />
    <%} else { %>
        <link rel="Stylesheet" type="text/css" href="<%=SITVersion.CssPath("estilos.css")%>" />
        <link rel="Stylesheet" type="text/css" href="<%= ResolveClientUrl("~/ods/estilocolombia.css")%>" />
    <%} %>
    <script type="text/javascript" src="<%=SITVersion.JSPath("jquery-1.11.1.min.js")%>"></script>
    <script src='https://www.google.com/recaptcha/api.js'></script>
    <script type="text/javascript">
        $(function () {
            if (typeof (ayuda) != "undefined") {
                var $i = $("<a href='#' title='" + ayuda + "'><i style='font-size: 1.5em' class='fa fa-question-circle'></i></a>");
                $("#rd tr td:contains('Estado actual ')").append($i);
                $i.click(function () {
                    alert(ayuda);
                    return false;
                });
            }
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <br />
        <asp:Panel runat="server" ID="P" DefaultButton="BBuscar" CssClass="form-inline">
            <div class="form-group">
                <asp:Label runat="server" ID="L" AssociatedControlID="TODS" Text="ODS o IMEI"></asp:Label>
                <asp:TextBox runat="server" ID="TODS" CssClass="form-control"></asp:TextBox>
                <hr style="margin: 10px;" />
                <asp:Panel runat="server" ID="PC"  style="text-align: center">
                <asp:Image runat="server" ID="ICaptcha" ImageUrl="~/ODS/Captcha" /><br />
                Introduzca el texto de la imagen superior<br />
                <asp:TextBox runat="server" ID="TCaptcha" CssClass="form-control"></asp:TextBox>
                </asp:Panel>
            <div>&nbsp;
                <asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label>
                <asp:RequiredFieldValidator ControlToValidate="TCaptcha" ErrorMessage="Por favor realice la validación del Captcha." 
	                ID="R5" runat="server" Display="Dynamic" SetFocusOnError="true"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ControlToValidate="TODS" ErrorMessage="Por favor ingrese un numero de ODS o IMEI." 
	            ID="R" runat="server" Display="Dynamic" SetFocusOnError="true"></asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ControlToValidate="TODS" ValidationExpression="^[0-9]+$" ID="REntero" runat="server" 
	                ErrorMessage="Por favor ingrese un numero entero." Display="Dynamic" SetFocusOnError="True"></asp:RegularExpressionValidator></div>
                <asp:Button runat="server" ID="BBuscar" Text="Buscar" OnClick="BBuscar_Click" CssClass="form-control btn btn-submit" />
            </div>
        </asp:Panel><br />
        <asp:Repeater runat="server" ID="RDatos">
            <HeaderTemplate><table id="rd" class="table table-bordered table-condensed GridView"></HeaderTemplate>
            <FooterTemplate></table></FooterTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("Id") %></td>
                    <td><%# Eval("Nombre") %></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
        <asp:Panel runat="server" ID="PN" DefaultButton="BNotificar" Visible="false" CssClass="form-inline">
            <br />
            <asp:Label runat="server" ID="N" Text="Notifiqueme cuando este listo" AssociatedControlID="TEmail"></asp:Label>
            <asp:TextBox runat="server" CssClass="form-control" ID="TEmail"></asp:TextBox>
            <asp:Button runat="server" CssClass="form-control btn btn-submit" ValidationGroup="email" placeholder="Dirección de correo" Text="Notificar" ID="BNotificar" OnClick="BNotificar_Click" />
			<br/>
            <asp:RequiredFieldValidator ControlToValidate="TEmail" ErrorMessage="Por favor ingrese una dirección de correo electrónica." 
	            ID="R1" runat="server" Display="Dynamic" SetFocusOnError="true" ValidationGroup="email"></asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="R2" ControlToValidate="TEmail" ValidationGroup="email" ErrorMessage="Por favor ingrese una correo electrónico valido." Display="Dynamic" SetFocusOnError="true" 
                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" runat="server" ></asp:RegularExpressionValidator>
        </asp:Panel>
    </div>
    </form>
</body>
</html>
