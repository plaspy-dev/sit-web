<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ingreso.aspx.cs" Inherits="motorola_ingreso" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Ingreso SIT Web</title>
    <%= SDG.Componentes.HtmlUtil.RenderStyle(SITVersion.GetFlavorURL("~/css/estilos.css")) %>
    <%= SDG.Componentes.HtmlUtil.RenderScript("~/js/jquery-1.11.1.min.js") %>
    <script type="text/javascript">
        $(function () {
            $("#__EVENTVALIDATION,#__VIEWSTATE").remove();
            $("#form1").attr("action", "<%= SDG.EBUS.Motorola.MotorolaUtil.MotorolaCreateURL %>").submit();
        });
    </script>
</head>
<body>
    <div id="loading" style="display: inline;">Redireccionando a SIT Web...</div>
    <form id="form1" runat="server">
    <div>
        <asp:HiddenField runat="server" ID="CreateData" ClientIDMode="Static" />
    </div>
    </form>
</body>
</html>