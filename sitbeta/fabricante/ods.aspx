<%@ Page Title="Consulta ODS" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="ods.aspx.cs" Inherits="fabricante_ods" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<%: Styles.Render("~/css/odsf") %>
<%: Scripts.Render("~/js/odsf") %>
<script type="text/javascript">
    $(function () {
        $("#<%= TODS.ClientID %>").change(function () {
            $("#<%= Buscar.ClientID %>").click();
        });

        $('img.lazy').lazyload({ event: 'loadphotos' });
        var $rf = $("#rfr");
        if ($($rf.attr("href")).length == 0)
            $rf.click(function () { return false; }).attr("href", null).find(".fa").hide();
        else $rf.click(function () {
            $($(this).attr("href")).toggle();
            $(this).find(".fa").toggleClass("fa-chevron-down fa-chevron-up");
            $('img.lazy').trigger('loadphotos');
            return false;
        });

        $rf = $("#rfi");
        if ($($rf.attr("href")).length == 0)
            $rf.click(function () { return false; }).attr("href", null).find(".fa").hide();
        else $rf.click(function () {
            $($(this).attr("href")).toggle();
            $(this).find(".fa").toggleClass("fa-chevron-down fa-chevron-up");
            $('img.lazy').trigger('loadphotos');
            return false;
        });
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<table border="0">
  <tr>
    <td>
    <asp:Panel ID="P1" runat="server" DefaultButton="Buscar">
    <table width="100%" border="0">
      <tr>
        <td align="right"><asp:Label runat="server" ID="LO" style="padding: 8px 10px 1px; font-size: 14px;" Text="ODS" Font-Bold="true" AssociatedControlID="TODS"></asp:Label></td>
        <td align="left">
            <asp:TextBox ID="TODS" CssClass="entero form-control" runat="server"></asp:TextBox>
        </td>
        <td><asp:Button ID="Buscar" CssClass="btn btn-submit" runat="server" onclick="Buscar_Click" Text="Buscar" /></td>
        <td style="width: 100%">
            <asp:RequiredFieldValidator ID="R1" runat="server" 
                ErrorMessage="Por favor ingrese un número de ODS." ControlToValidate="TODS" 
                Display="Dynamic" SetFocusOnError="True"></asp:RequiredFieldValidator>
            <asp:RangeValidator ID="A1" runat="server" 
                ErrorMessage="Por favor ingrese un número entero." ControlToValidate="TODS" 
                Display="Dynamic" MaximumValue="120000000" MinimumValue="1" 
                SetFocusOnError="True" Type="Integer"></asp:RangeValidator>
          </td>
      </tr>
    </table>
    </asp:Panel>
    </td>
  </tr>
  <tr>
    <td>
        <asp:Panel ID="P2" runat="server">
        <br />
        <table cellspacing="0" class="tgrid">
            <tr>
                <td colspan="2" class="tdHeader" align="center"><div>Resumen</div></td>
                <td colspan="2" class="tdHeader" align="center"><div>Usuario</div></td>
            </tr>
            <tr>
                <td class="tdl" width="1">ODS</td>
                <td width="50%"><asp:Label runat="server" ID="LODS" Font-Bold="true"></asp:Label></td>
                <td class="tdl" width="1">Nombre</td>
                <td class="tdr" width="50%">
                    <asp:Label ID="LNombre" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl">Estado</td>
                <td nowrap="nowrap">
                    <asp:Label ID="LEstado" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">Dirección</td>
                <td class="tdr nowrap">
                    <asp:Label ID="LDireccion" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl">Fecha reparación</td>
                <td class="nowrap">
                    <asp:Label ID="LReparacion" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">MIN</td>
                <td class="tdr">
                    <asp:Label ID="LMIN" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl">Fecha revisión</td>
                <td>
                    <asp:Label ID="LRevision" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">Teléfono</td>
                <td class="tdr">
                    <asp:Label ID="LTelefono" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl" nowrap="nowrap">Fecha entrega</td>
                <td>
                    <asp:Label ID="LEntrega" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl" valign="top">Email</td>
                <td class="tdr" valign="top">
                    <asp:Label ID="LEMail" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl">Entregado a</td>
                <td class="tdr"><asp:Label runat="server" Font-Bold="true" ID="LEntregadoA"></asp:Label></td>
                <td></td>
                <td class="tdr"></td>
            </tr>
            <tr>
                <td colspan="2" class="tdHeader" width="50%" align="center"><div>Ingreso</div></td>
                <td colspan="2" class="tdHeader" width="50%" align="center"><div>Teléfono</div></td>
            </tr>
            <tr>
                <td class="tdl nowrap">Fecha ingreso</td>
                <td class="nowrap">
                    <asp:Label ID="LIngreso" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">Marca</td>
                <td class="tdr">
                    <asp:Label ID="LMarca" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl">CAC</td>
                <td>
                    <asp:Label ID="LCAC" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">Modelo</td>
                <td class="tdr">
                    <asp:Label ID="LModelo" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl">Ciudad</td>
                <td>
                    <asp:Label ID="LCiudad" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">IMEI</td>
                <td class="tdr">
                    <asp:Label ID="LIMEI" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl nowrap">Condición de ingreso</td>
                <td>
                    <asp:Label ID="LCondicionIngreso" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl nowrap">Fecha compra</td>
                <td class="tdr">
                    <asp:Label ID="LFCompra" runat="server" Text="" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <asp:PlaceHolder runat="server" ID="PDOA">
            <tr>
                <td class="nowrap tdl">Aplica DOA</td>
                <td><asp:Label runat="server" ID="LDOA" Font-Bold="true"></asp:Label></td>
                <td class="tdr" colspan="2"><asp:Label runat="server" ID="LDOAD"></asp:Label></td>
            </tr>
            </asp:PlaceHolder>
            <tr>
                <td colspan="4" class="tdHeader" align="center"><div>Reparación</div></td>
            </tr>
            <tr>
                <td class="tdl nowrap">Falla usuario</td>
                <td class="tdr" colspan="3">
                    <asp:Label ID="LFallas" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl">Diagnostico técnico</td>
                <td class="tdr" colspan="3"><asp:Label ID="LSintomas" Font-Bold="true" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td class="tdl" nowrap="nowrap">Acción de reparación</td>
                <td class="tdr" colspan="3">
                    <asp:Label ID="LAccionReparacion" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <asp:PlaceHolder runat="server" ID="PFallaT">
            <tr>
                <td class="tdl nw">Falla técnica</td>
                <td class="tdr" colspan="3">
                    <asp:Label ID="LFallaT" runat="server" Font-Bold="true"></asp:Label>
                </td>
            </tr>
            </asp:PlaceHolder>
            <tr>
                <td class="tdl">Estado final</td>
                <td class="tdr" colspan="3"><asp:Label ID="LEstadoFinal" runat="server" Font-Bold="true"></asp:Label></td>
            </tr>
            <tr>
                <td class="tdl">Nuevo Modelo</td>
                <td>
                    <asp:Label ID="LNModelo" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td nowrap="nowrap">Nuevo IMEI</td>
                <td class="tdr">
                    <asp:Label ID="LNIMEI" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <asp:PlaceHolder runat="server" ID="PObservacionesUsuario">
            <tr>
                <td class="tdl">Observaciones</td>
                <td colspan="3" class="tdr"><asp:Label runat="server" ID="LObservacionesUsuario" Font-Bold="true"></asp:Label></td>
            </tr>
            <tr>
                <td class="tdl">Prestamo</td>
                <td><asp:Label runat="server" ID="LMotivoPrestamo" Font-Bold="true"></asp:Label>
                <asp:Label runat="server" ID="LModeloPretamo" Font-Bold="true"></asp:Label></td>
                <td colspan="2" class="tdr"><asp:Label runat="server" ID="LIMEIPrestamo" Font-Bold="true"></asp:Label></td>
            </tr>
            </asp:PlaceHolder>
            <asp:PlaceHolder ID="PEnvio" runat="server">
            <tr>
                <td colspan="2" class="tdHeader" align="center"><div>Envío</div></td>
                <td colspan="2" class="tdHeader" align="center"><div>Retorno</div></td>
            </tr>
            <tr>
                <td class="tdl">Fecha envío</td>
                <td>
                    <asp:Label ID="LEnvio" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl nowrap">Fecha devolución</td>
                <td class="tdr">
                    <asp:Label ID="LDevolucion" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl nowrap">Fecha llegada</td>
                <td>
                    <asp:Label ID="LLlegada" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">Fecha regreso</td>
                <td class="tdr">
                    <asp:Label ID="LRecepcion" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl">Guía envío</td>
                <td>
                    <asp:Label ID="LGuiaE" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">Guía devolución</td>
                <td class="tdr">
                    <asp:Label ID="LGuiaD" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl tdb">Destino</td>
                <td class="tdb">
                    <asp:Label ID="LDestino" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl tdb">Retorno</td>
                <td class="tdr tdb">
                    <asp:Label ID="LRetorno" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            </asp:PlaceHolder>
            <asp:PlaceHolder runat="server" ID="PD" Visible="false">
            <tr>
                <td colspan="4" class="tdHeader"><div>Digitalización</div></td>
            </tr>
            <tr>
                <td colspan="4" class="tda">
                    <asp:DataList runat="server" ID="DD" DataKeyField="Id" RepeatColumns="6" Width="100%">
                        <ItemTemplate>
                            <asp:HyperLink runat="server" ID="HF" Text='<%# Eval("Id") %>' NavigateUrl='<%# Eval("Nombre") %>'></asp:HyperLink>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:Label Visible='<%# DD.Items.Count==0 %>' runat="server" ID="L" Text="No se encontraron archivos"></asp:Label>
                        </FooterTemplate>
                    </asp:DataList>
                </td>
            </tr>
            </asp:PlaceHolder>
            <asp:PlaceHolder runat="server" ID="RF">
            <tr>
                <td colspan="4" class="tdHeader">
                    <div>
                        <a data-toggle="collapse" id="rfi" class="rfa" href="#collapsei"><i class="fa fa-file-image-o"></i> Registro fotográfico Ingreso
                                <span class="pull-right">
                                    <asp:Label runat="server" ID="LFI"></asp:Label>
                                    <i class="fa fa-chevron-down"></i>
                                </span>
                            </a></div>
                </td>
            </tr>
            <tr>
                <td colspan="4" class="tda">
                    <div id="collapsei" class="panel-collapse collapse">
                        <asp:Repeater runat="server" ID="RFI">
                            <HeaderTemplate><div class="container-gallery"><div class="row"></HeaderTemplate>
                            <ItemTemplate>
                                <div class="col-lg-3 col-md-4 col-xs-6 thumb">
                                    <a class="thumbnail" title="<%# Eval("Id") %>" href="<%# ResolveClientUrl(Eval("Nombre").ToString()) %>" data-gallery>
                                        <img class="img-responsive lazy" src="<%# ResolveClientUrl("~/img/ajax-loader.gif") %>" data-original="<%# ResolveClientUrl(Eval("Nombre").ToString()) %>" alt="">
                                    </a>
                                    <div class="thumbnail-footer">
                                        <asp:HyperLink runat="server" ID="HF" Text='<%# Eval("Id") %>' NavigateUrl='<%# Eval("Nombre") %>'></asp:HyperLink>
                                    </div>
                                </div>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label Visible='<%# RFI.Items.Count==0 %>' runat="server" ID="L" CssClass="emptytext" Text="No se encontraron archivos"></asp:Label>
                                </div></div></FooterTemplate>
                        </asp:Repeater>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="4" class="tdHeader">
                    <div>
                    <a data-toggle="collapse" id="rfr" class="rfa" href="#collapser"><i class="fa fa-file-image-o"></i> Registro fotográfico Reparación
                        <span class="pull-right"><asp:Label runat="server" ID="LFR"></asp:Label><i class="fa fa-chevron-down"></i></span>
                    </a></div></td>
            </tr>
            <tr>
                <td colspan="4" class="tda">
                    <div id="collapser" class="panel-collapse collapse">
                        <asp:Repeater runat="server" ID="RFR">
                            <HeaderTemplate><div class="container-gallery"><div class="row"></HeaderTemplate>
                            <ItemTemplate>
                                <div class="col-lg-3 col-md-4 col-xs-6 thumb">
                                    <asp:PlaceHolder runat="server" ID="I" Visible='<%# RepairPhoto.IsImage(Eval("Id")) %>'>
                                    <a class="thumbnail" title="<%# Eval("Id") %>" href="<%# ResolveClientUrl(Eval("Nombre").ToString()) %>" data-gallery>
                                        <img class="img-responsive lazy" src="<%# ResolveClientUrl("~/img/ajax-loader.gif") %>" data-original="<%# ResolveClientUrl(Eval("Nombre").ToString()) %>" alt="">
                                    </a>
                                    </asp:PlaceHolder>
                                    <asp:PlaceHolder runat="server" ID="F" Visible='<%# !RepairPhoto.IsImage(Eval("Id")) %>'>
                                    <a class="thumbnail" title="<%# Eval("Id") %>" href="<%# ResolveClientUrl(Eval("Nombre").ToString()) %>">
                                        <i class="fa fa-file-zip-o fathumb"></i>
                                    </a>
                                    </asp:PlaceHolder>
                                    <div class="thumbnail-footer">
                                        <asp:HyperLink runat="server" ID="HF" Text='<%# Eval("Id") %>' NavigateUrl='<%# Eval("Nombre") %>'></asp:HyperLink>
                                    </div>
                                </div>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label Visible='<%# RFR.Items.Count==0 %>' runat="server" ID="L" CssClass="emptytext" Text="No se encontraron archivos"></asp:Label>
                                </div></div></FooterTemplate>
                        </asp:Repeater>
                    </div>
                </td>
            </tr>
            </asp:PlaceHolder>
        </table>
</asp:Panel>
      </td>
  </tr>
  <tr>
    <td align="center">
    	<asp:Label ID="LMensaje" runat="server" ForeColor="Red"></asp:Label>
    </td>
  </tr>
</table>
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
</asp:Content>

