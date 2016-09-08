<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="ods_Default" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Consulta ODS</title>
    <link rel="Stylesheet" type="text/css" href="<%=SITVersion.CssPath("fontawesome/css/font-awesome.min.css")%>" />
    <link rel="Stylesheet" type="text/css" href="<%=SITVersion.CssPath("bootstrap.min.css")%>" />
    <link rel="Stylesheet" type="text/css" href="<%= ResolveClientUrl("~/ods/blueimp-gallery.min.css")%>" />
    <link rel="Stylesheet" type="text/css" href="<%= ResolveClientUrl("~/ods/bootstrap-image-gallery.min.css")%>" />
    <% if (string.IsNullOrEmpty(Request.QueryString["f"])) {%>
        <link rel="Stylesheet" type="text/css" href="<%= ResolveClientUrl("~/ods/ep.css")%>" />
    <%} else { %>
        <link rel="Stylesheet" type="text/css" href="<%=SITVersion.CssPath("estilos.css")%>" />
        <link rel="Stylesheet" type="text/css" href="<%= ResolveClientUrl("~/ods/ec.css")%>" />
    <%} %>
    <script type="text/javascript" src="<%=SITVersion.JSPath("jquery-1.11.1.min.js")%>"></script>
    <script type="text/javascript" src="<%=SITVersion.JSPath("bootstrap.min.js")%>"></script>
    <script src="<%= ResolveClientUrl("~/ods/jquery.blueimp-gallery.min.js")%>"></script>
    <script src="<%= ResolveClientUrl("~/ods/bootstrap-image-gallery.min.js")%>"></script>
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
            $("#rf").click(function () {
                $("#<%= BL.ClientID %>").click();
                $("#rf").find(".fa").toggleClass("fa-chevron-down fa-chevron-up");
            });
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager runat="server" ID="S"></asp:ScriptManager>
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
            <HeaderTemplate><table id="rd" class="table table-bordered table-condensed GridView" style="margin-bottom: 0"></HeaderTemplate>
            <FooterTemplate></table></FooterTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("Id") %></td>
                    <td><%# Eval("Nombre") %></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
        <asp:PlaceHolder runat="server" ID="PP" Visible="false">
            <!-- The Bootstrap Image Gallery lightbox, should be a child element of the document body -->
<div id="blueimp-gallery" class="blueimp-gallery blueimp-gallery-controls" data-use-bootstrap-modal="false">
    <!-- The container for the modal slides -->
    <div class="slides"></div>
    <!-- Controls for the borderless lightbox -->
    <h3 class="title"></h3>
    <a class="prev">‹</a>
    <a class="next">›</a>
    <a class="close">×</a>
    <a class="play-pause"></a>
    <ol class="indicator"></ol>
    <!-- The modal dialog, which will be used to wrap the lightbox content -->
    <div class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" aria-hidden="true">&times;</button>
                    <h4 class="modal-title"></h4>
                </div>
                <div class="modal-body next"></div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-default pull-left prev">
                        <i class="fa fa-arrow-left"></i>
                        Anterior
                    </button>
                    <button type="button" class="btn btn-primary next">
                        Siguiente
                        <i class="fa fa-arrow-right"></i>
                    </button>
                </div>
            </div>
        </div>
    </div>
</div>

        <div class="panel-group">
          <div class="panel panel-default">
            <div class="panel-heading rf">
              <h4 class="panel-title">
                <a data-toggle="collapse" id="rf" class="rfa" href="#collapse1">Registro fotográfico
                    <span class="pull-right">
                        <i class="fa fa-chevron-down"></i>
                    </span>
                </a>
              </h4>
            </div>
            <div id="collapse1" class="panel-collapse collapse">
              <div class="panel-body">
                  <asp:UpdatePanel runat="server" ID="U" UpdateMode="Conditional">
                      <ContentTemplate>
                          <asp:Panel runat="server" ID="LL" CssClass="well" style="text-align: center;"><i class="fa fa-spinner fa-pulse fa-2x fa-fw"></i> Cargando....</asp:Panel>
                          <asp:Button runat="server" ID="BL" CausesValidation="false" CssClass="hide" OnClick="BL_Click" />
                            <asp:Repeater runat="server" ID="RF" Visible="false">
                                <HeaderTemplate><div class="container"><div class="row"></HeaderTemplate>
                                <ItemTemplate>
                                    <div class="col-lg-3 col-md-4 col-xs-6 thumb">
                                        <a class="thumbnail" title="<%# Eval("Id") %>" href="<%# Eval("Nombre") %>" data-gallery>
                                            <img class="img-responsive" src="<%# Eval("Nombre") %>" alt="">
                                        </a>
                                    </div>
                                </ItemTemplate>
                                <FooterTemplate></div></div></FooterTemplate>
                            </asp:Repeater>
                      </ContentTemplate>
                  </asp:UpdatePanel>
              </div>
            </div>
          </div>
        </div>
        </asp:PlaceHolder>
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
