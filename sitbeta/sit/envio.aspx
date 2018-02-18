<%@ Page Title="Envíos" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="envio.aspx.cs" Inherits="sit_envio" %>
<%@ Register src="~/sit/correccion/tipo.ascx" TagName="correcciones" TagPrefix="uc1" %>
<%@ Register Src="~/sit/Alerta.ascx" TagName="Alerta" TagPrefix="uc1" %>
<%@ Register Src="~/debug/WatchTime.ascx" TagName="WatchTime" TagPrefix="Debug" %>
<%@ Register Src="~/sit/correccion/mensaje.ascx" TagPrefix="uc1" TagName="Correccion" %>
<%@ Register Src="~/sit/correccion/nueva.ascx" TagPrefix="uc1" TagName="NuevaCorreccion" %>
<%@ Register Src="~/sit/ctrl/warnings.ascx" TagPrefix="uc1" TagName="Warnings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<%= SDG.Componentes.HtmlUtil.RenderScript("~/js/jquery.autogrowtextarea.min.js") %>
<style type="text/css">
input[type="text"],textarea
{
    text-transform: uppercase;
}
.tabla 
{
    border-collapse: collapse;
}
.tabla td 
{
    padding: 1px;
}
.ggenerate {
    padding-left: 25px;
}
.btn-guia {
    margin-bottom: 2px;
    margin-left: 2px;
}
#<%= UDVObs.ClientID %>,#<%= UDCom.ClientID %>,#<%= UDMen.ClientID %> { display: inline; }
</style>
<%=
@"<!--[if lte IE 8]><style type='text/css'>.amc { width: 150px; }</style><![endif]-->"
%>
<script type="text/javascript">
    function updateDateTimeValidators() {

        // try { $("#<%= DTVEnvio.ClientID %>")[0].minimunValue = getMaximunDateTime(ingreso); } catch (e) { }
        try { $("#<%= DTVLlegada.ClientID %>")[0].minimunValue = getMaximunDateTime(ingreso, $("#<%= TEnvio.ClientID %>").val()); } catch (e) { }
        try { $("#<%= DTVDevolucion.ClientID %>")[0].minimunValue = getMaximunDateTime(ingreso, reparacion, $("#<%= TEnvio.ClientID %>").val(), $("#<%= TLlegada.ClientID %>").val()); } catch (e) { }
        try { $("#<%= DTVRegreso.ClientID %>")[0].minimunValue = getMaximunDateTime(ingreso, reparacion, $("#<%= TEnvio.ClientID %>").val(), $("#<%= TLlegada.ClientID %>").val(), $("#<%= TDevolucion.ClientID %>").val()); } catch (e) { }
        try { $("#<%= DTVEntrega.ClientID %>")[0].minimunValue = getMaximunDateTime(ingreso, reparacion, $("#<%= TEnvio.ClientID %>").val(), $("#<%= TLlegada.ClientID %>").val(), $("#<%= TDevolucion.ClientID %>").val(), $("#<%= TRegreso.ClientID %>").val()); } catch (e) { }

        // ahora habilitamos los validadores
        
        var enabled = $("#<%= TEnvio.ClientID %>").val().length > 0;

        enableValidator($("#<%= REnviadoPor.ClientID %>")[0], enabled);
        enableValidator($("#<%= RGuiaEnvio.ClientID %>")[0], enabled);
        enableValidator($("#<%= RDestino.ClientID %>")[0], enabled);

        enabled = $("#<%= TLlegada.ClientID %>").val().length > 0 || $("#<%= DDestino.ClientID %>").val().length > 0 || $("#<%= DEnviadoPor.ClientID %>").val().length > 0 || $("#<%= TGuiaEnvio.ClientID %>").val().length > 0;
        enableValidator($("#<%= REnvio.ClientID %>")[0], enabled);
        if (enabled)
            enableValidator($("#<%= RGuiaEnvio.ClientID %>")[0], $("#<%= TLlegada.ClientID %>").val().length > 0);

        enabled = $("#<%= TDevolucion.ClientID %>").val().length > 0;

        enableValidator($("#<%= RLlegada.ClientID %>")[0], enabled);
        enableValidator($("#<%= RRetorno.ClientID %>")[0], enabled);
        enableValidator($("#<%= RDevueltoPor.ClientID %>")[0], enabled);
        enableValidator($("#<%= RGuiaDevol.ClientID %>")[0], enabled);

        enabled = $("#<%= TRegreso.ClientID %>").val().length > 0 || $("#<%= DRetorno.ClientID %>").val().length > 0 || $("#<%= DDevueltoPor.ClientID %>").val().length > 0 || $("#<%= TGuiaDevol.ClientID %>").val().length > 0;
        enableValidator($("#<%= RDevolucion.ClientID %>")[0], enabled);

        enabled = $("#<%= TEntrega.ClientID %>").val() != null && $("#<%= TEntrega.ClientID %>").val().length > 0;

        enableValidator($("#<%= RStatus.ClientID %>")[0], enabled);
        enableValidator($("#<%= RObservaciones.ClientID %>")[0], enabled);
        enableValidator($("#<%= REntregadoPor.ClientID %>")[0], enabled);
        enableValidator($("#<%= RRegreso.ClientID %>")[0], enabled && $("#<%= TEnvio.ClientID %>").val().length > 0);

        enableValidator($("#<%= RFactura.ClientID %>")[0], enabled);
        enableValidator($("#<%= RValor.ClientID %>")[0], enabled);

        // no tiene parametros de las observaciones
        if (enabled) {
            var option= $("#<%= DObservaciones.ClientID %> option");
            enableValidator($("#<%= RObservaciones.ClientID %>")[0]
                , option.length > 1 || (option.length > 0 && option.val()!="")
            );
        }
        
        enableValidator($("#<%= REntrega.ClientID %>")[0], $("#<%= DEntregadoPor.ClientID %>").val() != null && $("#<%= DEntregadoPor.ClientID %>").val().length > 0);
    }

    $inicio(function() {
        try {
            updateDateTimeValidators();
        } catch (e) { }
        $("#<%= DStatus.ClientID %>").change(fixValidatorPostBack);
    });

    $(function() {
        setInterval(function() {
            try { $("#<%= DTVEntrega.ClientID %>")[0].maximunValue = new Date(); } catch (e) { }
            // try { $("#<%= DTVEnvio.ClientID %>")[0].minimunValue = new Date(); } catch (e) { }
            try { $("#<%= DTVEnvio.ClientID %>")[0].maximunValue = new Date(); } catch (e) { }
            try { $("#<%= DTVRegreso.ClientID %>")[0].maximunValue = new Date(); } catch (e) { }
            try { $("#<%= DTVLlegada.ClientID %>")[0].maximunValue = new Date(); } catch (e) { }
            try { $("#<%= DTVDevolucion.ClientID %>")[0].maximunValue = new Date(); } catch (e) { }
        }, 5000);

        $(".autogrow")
            .autoGrow();

        var guiadevol = typeof (cacs) !== "undefined" && $("#<%= TGuiaDevol.ClientID %>").val().length == 0;
        var guiaenvio = typeof (cacs) !== "undefined" && $("#<%= TGuiaEnvio.ClientID %>").val().length == 0;

        $("#<%= TEntrega.ClientID %>,#<%= TRegreso.ClientID %>").change(updateDateTimeValidators);
        $("#<%= TEnvio.ClientID %>,#<%= TLlegada.ClientID %>,#<%= TDevolucion.ClientID %>").change(updateDateTimeValidators);

        if (!$("#<%= TEnvio.ClientID %>,#<%= TLlegada.ClientID %>,#<%= TDevolucion.ClientID %>").is('[readonly]'))
            $("#<%= TEnvio.ClientID %>,#<%= TLlegada.ClientID %>,#<%= TDevolucion.ClientID %>").datepicker({ onSelect: updateDateTimeValidators })
        if (!$("#<%= TEntrega.ClientID %>,#<%= TRegreso.ClientID %>").is('[readonly]'))
            $("#<%= TEntrega.ClientID %>,#<%= TRegreso.ClientID %>").datetimepicker({ hour: new Date().getHours(), minute: new Date().getMinutes(), onSelect: updateDateTimeValidators });
        $("#<%= DDestino.ClientID %>,#<%= DEnviadoPor.ClientID %>,#<%= TGuiaEnvio.ClientID %>,#<%= DRetorno.ClientID %>,#<%= DDevueltoPor.ClientID %>,#<%= TGuiaDevol.ClientID %>").change(updateDateTimeValidators);

        $("#<%= DRetorno.ClientID %>").change(function() {
            if ($(this).val() == "" || $("#<%= DDestino.ClientID %>").val() == "")
                $("#sDevolucion").text("");
            else $("#sDevolucion").text(" desde " + $("#<%= DDestino.ClientID %>").find("option:selected").text() + " hacia " + $(this).find("option:selected").text());
            if (guiadevol) {
                var formato = cacs[$(this).val()];
                if (typeof (formato) !== "undefined")
                    formato += $.datepicker.formatDate('ymmdd', new Date());
                else formato = "";
                $("#<%= TGuiaDevol.ClientID %>").val(formato);
            }
        });
        $("#<%= TODS.ClientID %>").keydown(function(event) {
            if (event.which == 13) {
                // $("#<%= BBuscar.ClientID %>").click();
                eval($("#<%= BBuscar.ClientID %>").attr("href"));
                event.preventDefault();
            }
        });
        $("#<%= BBuscar.ClientID %>").click(function() {
            var ods = $("#<%= TODS.ClientID %>").val();
            if (ods)
                $.goURL("ods=" + ods);
            return false;
        });
        $("#<%= TODSM.ClientID %>").keydown(function(event) {
            if (event.which == 13) {
                // $("#<%= IBuscarM.ClientID %>").click();
                eval($("#<%= IBuscarM.ClientID %>").attr("href"));
                event.preventDefault();
            }
        });
        $("#<%= DDestino.ClientID %>").change(function() {
            if ($(this).val() == "")
                $("#sEnvio").text("");
            else $("#sEnvio").text(" desde " + cac + " hacia " + $(this).find("option:selected").text());
            if (guiaenvio) {
                var formato = cacs[$(this).val()];
                if (typeof (formato) !== "undefined") {
                    formato = cacs[cacId];
                    if (typeof (formato) !== "undefined") 
                        formato += $.datepicker.formatDate('ymmdd', new Date());
                    else formato = "";
                } else formato = "";
                $("#<%= TGuiaEnvio.ClientID %>").val(formato);
            }
            var guiat = guiadevol;
            guiadevol = false;
            $("#<%= DRetorno.ClientID %>").change();
            guiadevol = guiat;
        }).change();

        $("#<%= DStatus.ClientID %>").change(function() {
            if ($("option:selected", this).text().toLowerCase() == "entregado")
                $("#<%= DEntregadoPor.ClientID %>").val("<%= CUsuario.UsuarioDomicilio %>");
            else if ($("#<%= DEntregadoPor.ClientID %>").val() == "<%= CUsuario.UsuarioDomicilio %>")
                $("#<%= DEntregadoPor.ClientID %>").val("");
        });

        var generateGuiaField = "";

        $("#deok").click(function () {
            $('#dEmpaque').dialog('close');
            $(generateGuiaField).val("<%= GuiaGenerate %>");
            return false;
        });

        $("#<%= HGE.ClientID %>").click(function () {
            generateGuiaField = "#<%= TGuiaEnvio.ClientID %>";
            addDialog("form", "#dEmpaque", true);
            return false;
        });

        $("#<%= HGD.ClientID %>").click(function () {
            generateGuiaField = "#<%= TGuiaDevol.ClientID %>";
            addDialog("form", "#dEmpaque", true);
            return false;
        });
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <uc1:Alerta runat="server" ID="UCAlerta" Visible="false" />
    <uc1:Warnings runat="server" ID="UW" />
    <uc1:Correccion runat="server" ID="UCorreccionTop" Visible="false"></uc1:Correccion>
    <Debug:WatchTime runat="server" ID="DWT" />
<table class="tabla">
    <tr>
        <td class="nowrap"><asp:CheckBox runat="server" ID="CMultiple" Text="Multiples" CssClass="nowrap"
                AutoPostBack="True" oncheckedchanged="CMultiple_CheckedChanged" /> ODS<asp:RequiredFieldValidator ControlToValidate="TODS" ErrorMessage="Por favor ingrese una ODS." 
	        ID="RODS" runat="server" Display="Dynamic" ValidationGroup="ods" SetFocusOnError="true">*</asp:RequiredFieldValidator><asp:RequiredFieldValidator ControlToValidate="TODSM" ErrorMessage="Por favor ingrese una ODS." 
	        ID="RODSM" Visible="false" runat="server" Display="Dynamic" ValidationGroup="odsm" SetFocusOnError="false">*</asp:RequiredFieldValidator></td>
        <td class="nowrap">
            <asp:PlaceHolder runat="server" ID="PODS">
                <asp:TextBox runat="server" ID="TODS" CssClass="entero"></asp:TextBox>&nbsp;
                <asp:LinkButton runat="server" ID="BBuscar" CssClass="btn btn-xs btn-default" OnClick="BBuscar_Clicked" ValidationGroup="ods"><i class="fa fa-search"></i></asp:LinkButton>
            </asp:PlaceHolder>
            <asp:TextBox runat="server"  ID="TODSM" Visible="false" CssClass="entero"></asp:TextBox>
            <asp:LinkButton runat="server" ID="IBuscarM" CssClass="btn btn-xs btn-default" OnClick="BBuscarM_Clicked" Visible="false" ValidationGroup="odsm"><i class="fa fa-search"></i></asp:LinkButton>
        </td>
        <td colspan="2"><asp:Label runat="server" ID="LDisponible"></asp:Label></td>
        <td align="right"><asp:Label runat="server" ID="LModelo"></asp:Label></td>
    </tr>
    <tr>
        <td colspan="6"><asp:Label runat="server" ForeColor="Red" ID="LMultiple"></asp:Label> &nbsp;</td>
        <asp:PlaceHolder runat="server" ID="PMultiple" Visible="false">
        <td rowspan="20" valign="top">
            <asp:UpdatePanel runat="server" ID="UMultiple" UpdateMode="Conditional">
                <ContentTemplate>
                     <table cellpadding=1 cellspacing=1>
                        <tr>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td class="tdHeader"><div>Multiples ODS</div></td>
                        </tr>
                        <tr>
                            <td class="tdb tdr tdl">
                                <asp:GridView ID="GMultiple" runat="server" AutoGenerateColumns="False" EmptyDataText="No se encontraron ODS" 
                                        DataKeyNames="ODS,IdMov" Width="100%" ShowHeader="false"
                                        OnRowDeleting="GMultiple_RowDeleting"
                                        >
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
                                        <asp:BoundField DataField="ODS" HeaderText="ODS" ItemStyle-Width="100%" ItemStyle-HorizontalAlign="Right" ItemStyle-Wrap="false" />
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
        </td>
        </asp:PlaceHolder>
    </tr>
    <asp:PlaceHolder runat="server" ID="PG" Visible="false">
        <tr>
            <td colspan="6">
                <div class="panel panel-default">
                  <div class="panel-heading">
                      <i class="fa fa-truck"></i> Guías generadas
                  </div>
                  <div class="panel-body">
                      <ul class="list-group">
                          <asp:Repeater runat="server" ID="RG">
                            <ItemTemplate>
                                <li class="list-group-item">
                                    <asp:HyperLink runat="server" ID="H" Text='<%# Eval("Guia") %>' NavigateUrl='<%# string.Format("~/Guia/{0}.pdf", Eval("Guia")) %>'></asp:HyperLink>
                                </li>
                            </ItemTemplate>
                        </asp:Repeater>
                    </ul>
                  </div>
                </div>
            </td>
        </tr>
    </asp:PlaceHolder>
    <asp:PlaceHolder runat="server" ID="PD" Visible="false">
    <asp:PlaceHolder runat="server" ID="PEntregaAlUsuario">
    <tr>
        <td colspan="6" class="tdHeader"><div>Entrega al usuario</div></td>
    </tr>
    <tr class="altrow">
        <td class="tdl" width=1>Entrega<asp:RequiredFieldValidator ControlToValidate="DEntregadoPor" ErrorMessage="Por favor seleccione quien entrega." ID="REntregadoPor" 
	        runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td width=1><asp:DropDownList ID="DEntregadoPor" runat="server" DataSourceID="SEntrega" CssClass="amc"
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SEntrega" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="(SELECT nombre,id FROM usuarios WHERE id=ABS(@usuario) OR ((@usuario<0 OR descripcion=@cac) AND grupo=2 AND estado IS NULL) 
                                ) UNION (
                                    SELECT nombre,id FROM usuarios WHERE id=@domicilio OR id=15491
                                ) ORDER BY nombre;">
                    <SelectParameters>
                        <asp:Parameter Name="usuario" Type="Int32" />
                        <asp:Parameter Name="cac" />
                        <asp:Parameter Name="domicilio" DefaultValue="0" />
                    </SelectParameters>
                </asp:SqlDataSource></td>
        <td width=1>Fecha<asp:RequiredFieldValidator ControlToValidate="TEntrega" ErrorMessage="Por favor ingrese una fecha de entrega." ID="REntrega" 
	            runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><sdg:DateTimeValidator runat="server" ID="DTVEntrega" ControlToValidate="TEntrega" ErrorMessage="Por favor ingrese una fecha valida." 
                    Display="Dynamic" SetFocusOnError="true">*</sdg:DateTimeValidator></td>
        <td width=1><asp:TextBox runat="server" ID="TEntrega" CssClass="fechahora"></asp:TextBox></td>
        <td width=1></td>
        <td class="tdr"></td>
    </tr>
    </asp:PlaceHolder>
    <asp:PlaceHolder runat="server" ID="PDomicilio" Visible="false">
    <tr>
        <td colspan="6" class="tdHeader"><div>Seguimiento telefónico</div></td>
    </tr>
    <asp:PlaceHolder runat="server" ID="PStatus" Visible="false">
    <tr>
        <td class="tdl">Status<asp:RequiredFieldValidator ControlToValidate="DStatus" ErrorMessage="Por favor seleccione un status." ID="RStatus" 
	    runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
	    <td>Observaciones
            <asp:UpdatePanel ID="UDVObs" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:RequiredFieldValidator ControlToValidate="DObservaciones" ErrorMessage="Por favor seleccione unas observaciones." ID="RObservaciones" 
	                    runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
	            </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="DStatus" />
                </Triggers>
            </asp:UpdatePanel>
	    </td>
	    <td>Mensajero
	        <asp:UpdatePanel ID="UDMen" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:RequiredFieldValidator ControlToValidate="DMensajero" ErrorMessage="Por favor seleccione un mensajero." ID="RMensajero" 
                            runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="DStatus" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
        <td></td>
        <td></td>
        <td class="tdr"></td>
    </tr>
    <tr>
        <td class="tdl"><asp:DropDownList ID="DStatus" runat="server" DataSourceID="SStatus" CssClass="amc" 
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="DStatus_SelectedIndexChanged">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SStatus" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=37 AND szReservado IS NULL ORDER BY nombre">
                </asp:SqlDataSource></td>
        <td>
            <asp:UpdatePanel ID="UDObs" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:DropDownList ID="DObservaciones" runat="server" DataSourceID="SObservaciones" CssClass="amc" 
                        DataTextField="nombre" DataValueField="id">
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SObservaciones" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        SelectCommand="(SELECT NULL AS id,'(Ninguno)' AS nombre) UNION (SELECT id, nombre FROM shared WHERE nReservado=36 AND szReservado IS NULL AND parametro1=@status ORDER BY nombre)">
                        <SelectParameters>
                            <asp:ControlParameter ControlID="DStatus" Name="status" PropertyName="SelectedValue" DefaultValue="0" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="DStatus" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
        <td><asp:DropDownList ID="DMensajero" runat="server" DataSourceID="SMensajero" DataTextField="nombre" DataValueField="id" CssClass="amc">
            </asp:DropDownList>
            <asp:SqlDataSource ID="SMensajero" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="(SELECT NULL AS id,'(Ninguno)' AS nombre) UNION (SELECT id, nombre FROM shared WHERE nReservado=10002 AND parametro1=@ciudad AND szReservado IS NULL ORDER BY nombre)">
                <SelectParameters>
                    <asp:Parameter Name="ciudad" DefaultValue="0" />
                </SelectParameters>
            </asp:SqlDataSource>
        </td>
        <td></td>
        <td></td>
        <td class="tdr"></td>
    </tr>
    <tr>
        <td class="tdl">Comentarios
            <asp:UpdatePanel ID="UDCom" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:RequiredFieldValidator ControlToValidate="TComentarios" ErrorMessage="Por favor ingrese unos comentarios." ID="RComentarios" 
	                    runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
	            </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="DStatus" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
        <td colspan="5" class="tdr">
            <asp:TextBox runat="server" ID="TComentarios" TextMode="MultiLine" Rows="1" Width="98%" CssClass="autogrow"></asp:TextBox>
        </td>
    </tr>
    </asp:PlaceHolder>
    <tr>
        <td colspan="6" class="tdl tdr">
            <asp:GridView ID="GDomicilio" runat="server" AutoGenerateColumns="False" DataSourceID="SDomicilio" EmptyDataText="No se encontraron domicilios" DataKeyNames="id" Width="100%">
                <RowStyle CssClass="GridRow" Font-Size="9px"></RowStyle>
                <FooterStyle CssClass="GridFooter"></FooterStyle>
                <PagerStyle CssClass="GridPager"></PagerStyle>
                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                <HeaderStyle CssClass="GridHeader" Font-Size="9px"></HeaderStyle>
                <AlternatingRowStyle CssClass="GridAltRow" Font-Size="9px"></AlternatingRowStyle>
                <Columns>
                    <asp:BoundField DataField="fecha" HeaderText="Fecha" DataFormatString="{0:d} {0:hh:mm}" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="resultado" HeaderText="Resultado" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="agendamiento" HeaderText="Agendamiento" DataFormatString="{0:d} {0:hh:mm}" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="mensajero" HeaderText="Mensajero" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="status" HeaderText="Status" />
                    <asp:BoundField DataField="obs" HeaderText="Observaciones" />
                    <asp:BoundField DataField="observaciones_entrega" HeaderText="Comentarios" />
                </Columns>
            </asp:GridView>
            <asp:SqlDataSource ID="SDomicilio" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT 
                            seguimiento_telefonico.id
                            ,seguimiento_telefonico.fecha
                            ,resultado.nombre AS resultado
                            ,seguimiento_domicilio.fecha AS agendamiento
                            ,mensajero.nombre AS mensajero
                            ,status.nombre AS status
                            ,statusobs.nombre AS obs
                            ,seguimiento_domicilio.observaciones_entrega
                            FROM seguimiento_telefonico 
                            LEFT JOIN shared AS resultado ON (resultado.id=seguimiento_telefonico.estado)
							LEFT JOIN seguimiento_domicilio ON (seguimiento_domicilio.seguimiento=seguimiento_telefonico.id)
							LEFT JOIN shared AS mensajero ON (mensajero.id=seguimiento_domicilio.mensajero)
							LEFT JOIN shared AS status ON (status.id=seguimiento_domicilio.status)
							LEFT JOIN shared AS statusobs ON (statusobs.id=seguimiento_domicilio.status_obs)
                            WHERE seguimiento_telefonico.ods=@ods ORDER BY seguimiento_telefonico.fecha DESC">
                            <SelectParameters>
                                <asp:Parameter Name="ods" />
                            </SelectParameters>
            </asp:SqlDataSource>
        </td>
    </tr>
    </asp:PlaceHolder>
    <asp:PlaceHolder runat="server" ID="PFactura">
    <tr>
        <td colspan="6" class="tdHeader"><div>Factura</div></td>
    </tr>
    <tr>
        <td class="tdl">Número<asp:RequiredFieldValidator ControlToValidate="TFactura" ErrorMessage="Por favor ingrese una factura." ID="RFactura" Visible="false" 
	runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="RFFactura" ControlToValidate="TFactura" ErrorMessage="Por favor ingrese una factura valida." Display="Dynamic" SetFocusOnError="true" ValidationExpression="^$" runat="server" >*</asp:RegularExpressionValidator></td>
        <td>Valor<asp:RequiredFieldValidator ControlToValidate="TValor" ErrorMessage="Por favor ingrese un valor." ID="RValor" Visible="false"
	runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><asp:RegularExpressionValidator ValidationExpression="^\$[+-]?[0-9]{1,3}(?:,?[0-9]{3})*(?:\.[0-9]{2})?$" ID="RFValor" runat="server" ControlToValidate="TValor"
	                                    ErrorMessage="Por favor ingrese un numero decimal." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator></td>
        <td>Numero 2<asp:RegularExpressionValidator ID="RFFactura2" ControlToValidate="TFactura2" ErrorMessage="Por favor ingrese una factura valida." Display="Dynamic" SetFocusOnError="true" ValidationExpression="^$" runat="server" >*</asp:RegularExpressionValidator></td>
        <td>Valor 2<asp:RegularExpressionValidator ValidationExpression="^\$[+-]?[0-9]{1,3}(?:,?[0-9]{3})*(?:\.[0-9]{2})?$" ID="RFValor2" runat="server" ControlToValidate="TValor2"
	                                    ErrorMessage="Por favor ingrese un numero decimal." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator></td>
        <td></td>
        <td class="tdr"></td>
    </tr>
    <tr class="altrow">
        <td class="tdl"><asp:TextBox runat="server" ID="TFactura" CssClass="likenumero factura"></asp:TextBox></td>
        <td><asp:TextBox runat="server" ID="TValor" CssClass="dinero"></asp:TextBox></td>
        <td><asp:TextBox runat="server" ID="TFactura2" CssClass="likenumero factura"></asp:TextBox></td>
        <td><asp:TextBox runat="server" ID="TValor2" CssClass="dinero"></asp:TextBox></td>
        <td></td>
        <td class="tdr"></td>
    </tr>
    </asp:PlaceHolder>
    <asp:PlaceHolder runat="server" ID="PEnvios">
    <tr>
        <td colspan="6" class="tdHeader"><div>Envíos</div></td>
    </tr>
    <tr>
        <td colspan="6" class="tdl tdr">
            <asp:GridView ID="GEnvios" runat="server" AutoGenerateColumns="False" DataSourceID="SEnvios" EmptyDataText="No se encontraron envíos" DataKeyNames="id" Width="100%">
                <RowStyle CssClass="GridRow" Font-Size="9px"></RowStyle>
                <FooterStyle CssClass="GridFooter"></FooterStyle>
                <PagerStyle CssClass="GridPager"></PagerStyle>
                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                <HeaderStyle CssClass="GridHeader" Font-Size="9px"></HeaderStyle>
                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                <Columns>
                    <asp:TemplateField ItemStyle-CssClass="px">
	                    <ItemTemplate><asp:LinkButton runat="server" ID="D" CssClass="btn btn-danger btn-xs" CausesValidation="False" CommandName="Delete" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton></ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="destino" HeaderText="Destino" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="enviadopor" HeaderText="Enviado por" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="guia" HeaderText="Guía envío" />
                    <asp:BoundField DataField="envio" HeaderText="Envío" DataFormatString="{0:d}" />
                    <asp:BoundField DataField="enviof" HeaderText="Llegada" DataFormatString="{0:d}" />
                    <asp:BoundField DataField="retorno" HeaderText="Recepción" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="devueltopor" HeaderText="Devuelto por" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="guia" HeaderText="Guía devolución" />
                    <asp:BoundField DataField="llegadaf" HeaderText="Devolución" DataFormatString="{0:d}" />
                    <asp:BoundField DataField="llegada" HeaderText="Regreso" DataFormatString="{0:d}" />
                </Columns>
            </asp:GridView>
            <asp:SqlDataSource ID="SEnvios" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                DeleteCommand="DELETE FROM movimientos WHERE id=@id"
                SelectCommand="SELECT movimientos.id
	                            ,movimientos.envio
	                            ,movimientos.llegada
	                            ,movimientos.enviof
	                            ,movimientos.llegadaf
	                            ,movimientos.guia
	                            ,movimientos.guiaf
	                            ,destino.nombre AS destino
	                            ,retorno.nombre AS retorno
	                            ,enviadopor.nombre AS enviadopor
	                            ,devueltopor.nombre AS devueltopor
                            FROM movimientos 
                            LEFT JOIN shared AS destino ON (destino.id=movimientos.ciudad)
                            LEFT JOIN shared AS retorno ON (retorno.id=movimientos.ciudadf)
                            LEFT JOIN usuarios AS enviadopor ON (enviadopor.id=movimientos.enviadopor)
                            LEFT JOIN usuarios AS devueltopor ON (devueltopor.id=movimientos.devueltopor)
                            WHERE movimientos.ods=@ods">
                  <SelectParameters>
                    <asp:Parameter Name="ods" />
                  </SelectParameters>
            </asp:SqlDataSource>
        </td>
    </tr>
    </asp:PlaceHolder>
    <tr>
        <td colspan="6" class="tdHeader"><div>Envío<span id="sEnvio"></span></div></td>
    </tr>
    <tr>
        <td class="tdl"><asp:HyperLink runat="server" ID="HDestino" Text="Destino"></asp:HyperLink><asp:RequiredFieldValidator ControlToValidate="DDestino" ErrorMessage="Por favor seleccione un destino." ID="RDestino" 
	            runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td>Enviado por
            <asp:RequiredFieldValidator ControlToValidate="DEnviadoPor" ErrorMessage="Por favor seleccione quien envía." ID="REnviadoPor" 
	runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td><asp:HyperLink runat="server" ID="HGuiaE" Target="_blank" Text="Guía"></asp:HyperLink>
            <a runat="server" id="HGE" href="#" onclick="return false;" class="ggenerate">Generar</a>
            <asp:RequiredFieldValidator ControlToValidate="TGuiaEnvio" ErrorMessage="Por favor ingrese un número de guía." ID="RGuiaEnvio" 
	runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="RFGuiaEnvio" ControlToValidate="TGuiaEnvio" ErrorMessage="Por favor ingrese una guía valida." 
		    Display="Dynamic" SetFocusOnError="true" ValidationExpression="^$" runat="server" >*</asp:RegularExpressionValidator></td>
        <td>Fecha envío<asp:RequiredFieldValidator ControlToValidate="TEnvio" ErrorMessage="Por favor ingrese una fecha de envío." ID="REnvio" 
	runat="server" Display="Dynamic" SetFocusOnError="false">*</asp:RequiredFieldValidator><sdg:DateTimeValidator runat="server" ID="DTVEnvio" ControlToValidate="TEnvio" ErrorMessage="Por favor ingrese una fecha valida." 
                    Display="Dynamic" SetFocusOnError="true">*</sdg:DateTimeValidator></td>
        <td>Fecha regreso<asp:RequiredFieldValidator ControlToValidate="TRegreso" ErrorMessage="Por favor ingrese una fecha de regreso." ID="RRegreso" 
	runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><sdg:DateTimeValidator runat="server" ID="DTVRegreso" ControlToValidate="TRegreso" ErrorMessage="Por favor ingrese una fecha valida." 
                    Display="Dynamic" SetFocusOnError="true">*</sdg:DateTimeValidator></td>
        <td class="tdr"></td>
    </tr>
    <tr class="altrow">
        <td class="tdl"><asp:DropDownList ID="DDestino" runat="server" DataSourceID="SCAC" CssClass="amc"
                DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
            </asp:DropDownList>
            <asp:SqlDataSource ID="SCAC" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=5 AND (szReservado IS NULL OR szReservado!=-1) AND (extra IS NULL OR extra!=-1) ORDER BY nombre">
            </asp:SqlDataSource></td>
        <td><asp:DropDownList ID="DEnviadoPor" runat="server" DataSourceID="SDevuelve" CssClass="amc"
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SDevuelve" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT nombre,id FROM usuarios WHERE id=ABS(@usuario) OR (@usuario<0 AND grupo=2 AND estado IS NULL) ORDER BY nombre;">
                    <SelectParameters>
                        <asp:Parameter Name="usuario" Type="Int32" />
                    </SelectParameters>
                </asp:SqlDataSource>
                </td>
        <td class="nw"><asp:TextBox runat="server" ID="TGuiaEnvio" CssClass="likenumero"></asp:TextBox>
            <asp:HyperLink runat="server" ID="DGE" Visible="false" NavigateUrl="~/Guia/" CssClass="btn btn-default btn-guia btn-xs" Text="Descargar"><i class="fa fa-download"></i></asp:HyperLink></td>
        <td><asp:TextBox runat="server" ID="TEnvio" CssClass="fecha"></asp:TextBox></td>
        <td><asp:TextBox runat="server" ID="TRegreso" CssClass="fechahora"></asp:TextBox></td>
        <td class="tdr"></td>
    </tr>
    <asp:PlaceHolder runat="server" ID="PInconsistencias" Visible="false">
    <tr>
        <td colspan="6" class="tdHeader"><div>Inconsistencias</div></td>
    </tr>
    <tr>
        <td class="tdb tdl" width=1>
            <asp:DropDownList ID="DIncosistencias" runat="server" DataSourceID="SIncosistencias" CssClass="amc" 
                DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                <asp:ListItem Text="(Ninguna)" Value=""></asp:ListItem>
            </asp:DropDownList>
            <asp:SqlDataSource ID="SIncosistencias" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=31 AND szReservado IS NULL ORDER BY nombre">
            </asp:SqlDataSource>
        </td>
        <td class="tdb" width=1>Observaciones</td>
        <td colspan="4" class="tdb tdr"><asp:TextBox runat="server" ID="TInconsistencias" Width="99%"></asp:TextBox></td>
    </tr>
    </asp:PlaceHolder>
    <tr>
        <td colspan="6" class="tdHeader"><div>Devolución<span id="sDevolucion"></span></div></td>
    </tr>
    <tr>
        <td class="tdl">Fecha llegada<asp:RequiredFieldValidator ControlToValidate="TLlegada" ErrorMessage="Por favor ingrese una fecha de llegada." ID="RLlegada" 
	runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><sdg:DateTimeValidator runat="server" ID="DTVLlegada" ControlToValidate="TLlegada" ErrorMessage="Por favor ingrese una fecha valida." 
                    Display="Dynamic" SetFocusOnError="true">*</sdg:DateTimeValidator></td>
        <td><asp:HyperLink runat="server" ID="HCiudad" Text="Ciudad"></asp:HyperLink>
        <asp:RequiredFieldValidator ControlToValidate="DRetorno" ErrorMessage="Por favor ingrese una ciudad de destino." ID="RRetorno" 
	runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td>Devuelto por<asp:RequiredFieldValidator ControlToValidate="DDevueltoPor" ErrorMessage="Por favor ingrese quien realiza la devolución." ID="RDevueltoPor" 
	runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td>
            <asp:HyperLink runat="server" ID="HGuiaD" Target="_blank" Text="Guía"></asp:HyperLink>
            <a runat="server" id="HGD" href="#" onclick="return false;" class="ggenerate">Generar</a>
            <asp:RequiredFieldValidator ControlToValidate="TGuiaDevol" ErrorMessage="Por favor ingrese un número de guía." ID="RGuiaDevol" 
	runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="RFGuiaDevol" ControlToValidate="TGuiaDevol" ErrorMessage="Por favor ingrese una guía valida." 
		    Display="Dynamic" SetFocusOnError="true" ValidationExpression="^$" runat="server" >*</asp:RegularExpressionValidator></td>
        <td>Fecha devolución<asp:RequiredFieldValidator ControlToValidate="TDevolucion" ErrorMessage="Por favor ingrese una fecha de devolución." ID="RDevolucion" 
	runat="server" Display="Dynamic" SetFocusOnError="false">*</asp:RequiredFieldValidator><sdg:DateTimeValidator runat="server" ID="DTVDevolucion" ControlToValidate="TDevolucion" ErrorMessage="Por favor ingrese una fecha valida." 
                    Display="Dynamic" SetFocusOnError="true">*</sdg:DateTimeValidator></td>
        <td class="tdr"></td>
    </tr>
    <tr class="altrow">
        <td class="tdl"><asp:TextBox runat="server" ID="TLlegada" CssClass="fecha"></asp:TextBox></td>
        <td><asp:DropDownList ID="DRetorno" runat="server" DataSourceID="SCAC" CssClass="amc" AppendDataBoundItems="true"
                DataTextField="nombre" DataValueField="id">
                <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
            </asp:DropDownList></td>
        <td><asp:DropDownList ID="DDevueltoPor" runat="server" DataSourceID="SDevuelve" CssClass="amc"
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList></td>
        <td class="nw"><asp:TextBox runat="server" ID="TGuiaDevol" CssClass="likenumero"></asp:TextBox>
            <asp:HyperLink runat="server" ID="DGD" Visible="false" NavigateUrl="~/Guia/" CssClass="btn btn-default btn-guia btn-xs" Text="Descargar"><i class="fa fa-download"></i></asp:HyperLink>
        </td>
        <td><asp:TextBox runat="server" ID="TDevolucion" CssClass="fecha"></asp:TextBox></td>
        <td class="tdr"></td>
    </tr>
    <tr>
        <td colspan="6" align="right" class="tdl tdr"><asp:Button runat="server" ID="BAgregar" Text="+" Visible="false" OnClick="BAgregar_Click" /></td>
    </tr>
    <asp:PlaceHolder runat="server" ID="PObservaciones">
    <tr>
        <td colspan="6" class="tdHeader"><div>Observaciones</div></td>
    </tr>
    <tr>
        <td colspan="6" class="tdl tdr"><asp:Label runat="server" ID="LObservaciones"></asp:Label></td>
    </tr>
    <tr class="altrow">
        <td colspan="6" class="tdl tdr"><asp:TextBox runat="server" ID="TObservaciones" TextMode="MultiLine" Rows="1" Width="98%" CssClass="autogrow"></asp:TextBox></td>
    </tr>
    </asp:PlaceHolder>
    <tr>
        <td colspan="6" class="tdb tdl tdr"></td>
    </tr>
    <tr>
        <td colspan="6">
            <asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label>
            <asp:ValidationSummary runat="server" />
        </td>
    </tr>
    <tr>
        <td colspan="2">
            <asp:LinkButton runat="server" ID="LC" Visible="false" Text="Certificado" OnClick="LC_Click"></asp:LinkButton>
            <uc1:NuevaCorreccion runat="server" ID="UCNuevaCorreccion" Seccion="3" Visible="false" />
        </td>
        <td colspan="4" align="right">
            <asp:Button runat="server" ID="BAceptarM" Text="Aceptar" onclick="BAceptarM_Click" Visible="false" />
            <asp:Button runat="server" ID="BAceptar" Text="Aceptar" onclick="BAceptar_Click" CssClass="corregir" />&nbsp;<asp:Button runat="server" ID="BCancelar" Text="Cancelar" CausesValidation="false" onclick="BCancelar_Click" />
        </td>
    </tr>
    </asp:PlaceHolder>    
</table>
<uc1:correcciones runat="server" ID="UCCorreccion" Visible="false" />
<div id="dEmpaque" title="Unidad de empaque" class="hidet">
    <table>
        <tr>
            <td>Unidad</td>
            <td>
                <asp:DropDownList ID="DUnidad" runat="server" DataSourceID="SUnidad" CssClass="anchomaxcombo" 
                    DataTextField="nombre" DataValueField="id">
                </asp:DropDownList>
                <asp:SqlDataSource ID="SUnidad" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=67 AND (szReservado IS NULL OR szReservado!='-1') ORDER BY nombre">
                </asp:SqlDataSource>
            </td>
        </tr>
        <tr>
            <td colspan="2">&nbsp;</td>
        </tr>
        <tr>
            <td colspan="2" class="r">
                <button onclick="return false;" id="deok">Aceptar</button>
                <button onclick="$('#dEmpaque').dialog('close');return false;">Cancelar</button>
            </td>
        </tr>
    </table>
</div>
</asp:Content>