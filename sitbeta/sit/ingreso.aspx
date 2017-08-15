<%@ Page Title="Ingreso" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="ingreso.aspx.cs" Inherits="sit_ingreso" %>
<%@ Register src="~/sit/correccion/tipo.ascx" TagName="correcciones" TagPrefix="uc1" %>
<%@ Register Src="~/sit/Modelo.ascx" TagName="Modelo" TagPrefix="uc1" %>
<%@ Register Src="~/sit/Alerta.ascx" TagName="Alerta" TagPrefix="uc1" %>
<%@ Register Src="~/debug/WatchTime.ascx" TagName="WatchTime" TagPrefix="Debug" %>
<%@ Register Src="~/sit/correccion/mensaje.ascx" TagPrefix="uc1" TagName="Correccion" %>
<%@ Register Src="~/sit/correccion/nueva.ascx" TagPrefix="uc1" TagName="NuevaCorreccion" %>
<%@ Register Src="~/sit/ctrl/warnings.ascx" TagPrefix="uc1" TagName="Warnings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<%: Styles.Render("~/css/ingreso") %>
<%: Scripts.Render("~/js/ingreso") %>
<style type="text/css">
#UO,#<%= UVP.ClientID %>,
#<%= UCAC.ClientID %> {
    display: inline;
}
#<%= UCiudad.ClientID %> 
{
    position: absolute;
    display: inline;
    padding-top: 4px;
}
#<%= UVColor.ClientID %>,#<%= UVIMEI.ClientID %> { display: inline; }
</style>
<%=
@"<!--[if lte IE 8]><style type='text/css'>.amc { width: 150px; }</style><![endif]-->"
%>
<script type="text/javascript">
    var maxSizeFile=<%= MaxFileSize %>;
    var dropBateria = $();
    var dropMemoria = $();
    var rFotos=0;

    function onValidate_Problemas(sender, args) {
        args.IsValid = false;
        $("#<%= CP.ClientID %> input").each(function() {
            if($(this).is(":checked"))
                args.IsValid = true;
        });
    }
    function onValidate_CIngreso(sender, args) {
        args.IsValid = false;
        $(excluyentes).each(function() {
            if ($(this).is(":checked"))
                args.IsValid = true;
        });
    }
    function checkBuyDate() {
        var compraenabled=false;
        $("#<%= TCompra.ClientID %>").prop("disabled", true);
        enableValidator($("#<%= RCompra.ClientID %>")[0], false);
        $(garantia).each(function() {
            if ($(this).is(":checked")) {
                compraenabled=true;
                $("#<%= TCompra.ClientID %>").prop("disabled", false);
                enableValidator($("#<%= RCompra.ClientID %>")[0], true);
            }
        });

        enableValidator($("#<%= RFactura.ClientID %>")[0], false);
        $(excluyentes).each(function() {
            if ($("label[for='" + $(this).attr('id') + "']").text().toLowerCase().indexOf('fuera') != -1)
                enableValidator($("#<%= RFactura.ClientID %>")[0], $(this).is(":checked"));
        });
        var showExtension=false;
        if(compraenabled) {
            var buyDate= $("#<%= TCompra.ClientID %>").datepicker('getDate');
            if(buyDate) {
                var currentDate= new Date();
                currentDate.setYear(currentDate.getFullYear()-1);
                currentDate.setHours(0,0,0,0);
                showExtension= currentDate>buyDate;
            }
        }
        $(".egarantia").toggle(showExtension);
        $("#<%= REG.ClientID %>").enableValidator(showExtension);
    }

    function cd_ServerValidate(sender, args) {
        args.IsValid = false;
        var value = args.Value.toLowerCase().trim();
        var startswith = false;
        for (var i in direccion) {
            var info= direccion[i];
            if (value.startsWith(info + " "))
                startswith = true;
            value = value.replace(new RegExp(info + " ", 'g'), "").replace(new RegExp(" " + info, 'g'), "").trim();
        }
        args.IsValid = startswith && value.split(" ").length>2;
    }

    function cvFoto_ServerValidate(sender, args) {
        args.IsValid = false;
        var requiredphotos = 0;
        $(".ec").each(function () {
            if (inspeccion[$(this).val()]) {
                if(inspeccion[$(this).val()]>requiredphotos)
                    requiredphotos= inspeccion[$(this).val()];
            }
        });
        requiredphotos-=rFotos;
        if(requiredphotos<0)
            requiredphotos=0;
        sender.errormessage="Por favor seleccione por lo menos " + requiredphotos + " archivos";
        var inputFoto=$("#<%= FFoto.ClientID %>")[0];
        if (inputFoto.files.length >= requiredphotos) {
            for (var i = 0; i < inputFoto.files.length; i++) {
                /*if (!inputFoto.files[i].name.startsWith('<%= ViewState["ods"] %>')) // tiene que iniciar con el numero de ods
                    return;*/
                if (!inputFoto.files[i].name.toLowerCase().endsWith("jpg") 
                    && !inputFoto.files[i].name.toLowerCase().endsWith("jpeg")
                    && !inputFoto.files[i].name.toLowerCase().endsWith("pdf")
                    && !inputFoto.files[i].name.toLowerCase().endsWith("zip"))
                    return;
                if (inputFoto.files[i].size > maxSizeFile)
                    return;
            }
            args.IsValid = true;
        }
    }

    function addMessage(message) {
        var $parent=$(".tablesit").parent();
        $parent.find(".alert-msg").remove();
        if(message) {
            alert(message);
            $parent.prepend("<div class='alert-msg alert alert-warning'><i class='fa fa-warning'></i> " + message + "</div>");
        }
    }
    
    function updateDateTimeValidators() {
        try { $("#<%= DTVFecha.ClientID %>")[0].maximunValue = new Date(); } catch (e) { }
        try { $("#<%= DTVEntrega.ClientID %>")[0].maximunValue = new Date(); } catch (e) { }
        try { $("#<%= DTVEntrega.ClientID %>")[0].minimunValue = getMaximunDateTime($("#<%= TFecha.ClientID %>").val()); } catch (e) { }
    }

    
    var count= 0;
    function onValidate_Observaciones(sender, args) {
        args.IsValid = count==-1 || count>199;
    }

    $(function() {
        $("#<%= TDocumento.ClientID %>").autocomplete({
            source: function(request, response) {
                $.ajax({
                    url: "../webservices/servicios.asmx/GetClientes",
                    data: "{ 'q': '" + request.term + "' }",
                    dataType: "json",
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    dataFilter: function(data) { return data; },
                    success: function(data) {
                        response($.map(data.d, function(item) {
                            return {
                                value: item.value, label: item.item
                            }
                        }))
                    },
                    error: function(XMLHttpRequest, textStatus, errorThrown) {
                        alert(textStatus);
                    }
                });
            },
            minLength: 3,
            select: function(event, ui) {
                // $.goURL("cdoc=" + ui.item.value);
                return false;
            }
        });

        CheckBoxList.init("#<%= CP.ClientID %>");
        CheckBoxList.init("#<%= CCI.ClientID %>");

        setInterval(updateDateTimeValidators, 5000);
        $("#<%= TObservaciones.ClientID %>,#<%= TComentarios.ClientID %>,.autogrow")
            .autoGrow();

        $("#<%= BEliminar.ClientID %>").click(function() {
            return confirm('¿Esta seguro de eliminar esta ODS?. Esta acción no se puede deshacer.');
        });
        $("#<%= CCI.ClientID %>").find("input").change(function() {
            if ($(this).is(":checked")) {
                if (excluyentes.indexOf($(this).attr("id")) != -1) {
                    $(excluyentes).prop("checked", false);
                    $(this).prop("checked", true);
                }
            }
            checkBuyDate();
        });

        $("#<%= TCompra.ClientID %>").datepicker({ onSelect: function () { checkBuyDate(); } }).change(function() {
            checkBuyDate();
        });
        $("#<%= DI.ClientID %> label").each(function() {
            if ($(this).text().toLowerCase() == "batería") {
                dropBateria = $("#" + $(this).attr("for"));
                dropBateria.change(function() {
                    enableValidator($("#<%= RBateria.ClientID %>")[0], $(this).find("option:selected").text().toLowerCase() != "no");
                }).change();
            } else if ($(this).text().toLowerCase() == "memory card") {
                dropMemoria = $("#" + $(this).attr("for"));
                dropMemoria.change(function() {
                    enableValidator($("#<%= RMemoria.ClientID %>")[0], $(this).find("option:selected").text().toLowerCase() != "no");
                }).change();
            }
        });
        setInterval(function() {
            dropBateria.change();
            dropMemoria.change();
        }, 2000);
        $("#<%= TODS.ClientID %>").keydown(function(event) {
            if (event.which == 13) {
                $("#<%= BBuscar.ClientID %>").click();
                event.preventDefault();
            }
        });
        $("#<%= BBuscar.ClientID %>").click(function() {
            var ods = $("#<%= TODS.ClientID %>").val();
            if(ods)
                $.goURL("ods=" + ods);
            return false;
        });

        if (typeof (urlprint) !== 'undefined') {
            window.open(urlprint);
            if (typeof (cacprint) !== 'undefined') // solo mandamos la segunda impresion si es un CAC.
                setTimeout(function () { window.open(urlprint); }, 2000);
            if (typeof (motorolaURL) !== 'undefined')
                setTimeout(function () { window.location=motorolaURL; }, 4000);
        }
        $("#<%= TFecha.ClientID %>").change(updateDateTimeValidators);


        var patterLock = new PatternLock("#patternContainer", {
            enableSetPattern : true,
            onDraw: function (pattern) {
                $("#<%=TPatron.ClientID %>").val(pattern);
            }
        });
        var $rf=$("#rf"); 
        if($($rf.attr("href")).length==0) 
            $rf.click(function() { return false; }).attr("href", null).find(".fa:not(.fa-file-image-o)").hide();
        else $rf.click(function () {
            $($(this).attr("href")).toggle();
            $(this).find(".fa:not(.fa-file-image-o)").toggleClass("fa-chevron-down fa-chevron-up");
            $('img.lazy').trigger('loadphotos');
            return false;
        });

        $('img.lazy').lazyload({event : 'loadphotos'});
        patterLock.setPattern($("#<%=TPatron.ClientID %>").val());
        <% if (!BAceptar.Enabled) {%>patterLock.disable();<%} %>
        $("#btnsec").click(function() {
            if($(this).find(".fa-close").length) {
                $(".hides").hide();
                $(this).html("<i class='fa fa-unlock-alt'></i>");
                localStorage["hidesecurity"]=true;
            } else {
                $(".hides").show();
                $(this).html("<i class='fa fa-close'></i>");
                localStorage.removeItem("hidesecurity");
            }
            $(window).resize();
            return false;
        });

        $("#<%= RReingreso.ClientID %>_0,#<%= RReingreso.ClientID %>_1").change(function() {
            var checked=$("#<%= RReingreso.ClientID %>_1").is(":checked");
            $(".rsolicitud").toggle(checked);
            $("#<%= RSol.ClientID %>").enableValidator(checked);
        }).change();

        if(!localStorage["hidesecurity"]) 
            $("#btnsec").click();

        var $tusr= $("#<%= TUsuario.ClientID %>");
        if(!$tusr.is("[readonly]") && $tusr.attr("iadm")!="1") {
            $tusr.on("keyup", function(e) {

                if(count==-1)
                    count=0;
                if(isValidKey(e.which))
                    count++;
                updateCount(this,"#<%= TCU.ClientID %>");
            }).focusout(function() {
                updateCount(this,"#<%= TCU.ClientID %>");
            });
            count= getInitialCount($("#<%= TCU.ClientID %>").val());
            if(count>0)
                $tusr.focusout();
        }
    });

    $inicio(function () {
        $("#<%= DCAC.ClientID %>,#<%= TDocumento.ClientID %>,#<%= TImei.ClientID %>,#<%= DMotivo.ClientID %>,#<%= UCModelo.ClientID %>_TModelo,#<%= UCModeloP.ClientID %>_TModelo").change(fixValidatorPostBack);
        $("#inconsistencias").toggle($("#<%= TInconsistencias.ClientID %>").length == 1);
        $("#prestamo").toggle($("#<%= DMotivo.ClientID %>").length == 1);
        $("#factura").toggle($("#<%= TFactura.ClientID %>").length == 1);
        $("#<%= TPropiedades.ClientID %>").focus(function() {
            $(this).removeAttr("type").prop('type', 'text');
        }).focusout(function() {
            $(this).removeAttr("type").prop('type', 'password');
        });
        $("#<%= TFactura.ClientID %>").change(function() {
            enableValidator($("#<%= RValor.ClientID %>")[0], $(this).val().length != 0);
        }).change();
        $("#<%=TEntrega.ClientID%>").change(function() {
            $("#<%=RE.ClientID%>").enableValidator($(this).val().length>0);
        }).change();
        $("#<%= DEstado.ClientID %>").change(function() {
            $("#<%=RSintoma.ClientID%>").enableValidator($(this).val().length>0);
        });
        $("#<%=RSintoma.ClientID%>").enableValidator($("#<%= DEstado.ClientID %>").length>0 && $("#<%= DEstado.ClientID %>").val().length>0);
        $("#<%=RF.ClientID%>").enableValidator(!!$("#<%= DS.ClientID %>").val());
        $("#<%=RR.ClientID%>").enableValidator(!!$("#<%= DS.ClientID %>").val());

        checkBuyDate();

        if(typeof(maskIMEI)==="function")
            maskIMEI();
        if (typeof (maskFactura) === "function")
            maskFactura();
        if (typeof (maskProp) === "function")
            maskProp();
        $("#sFalla").toggle($("#<%= DF.ClientID %>").length>0);
        $("#<%= RF.ClientID %>").enableValidator($("#<%= DF.ClientID %>").length>0 && $("#<%= DS.ClientID %>").val().length>0);
        try { updateDateTimeValidators(); } catch (e) {}
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <uc1:Alerta runat="server" ID="UCAlerta" Visible="false" />
    <uc1:Warnings runat="server" ID="UW" />
    <uc1:Correccion runat="server" ID="UCorreccionTop" Visible="false"></uc1:Correccion>
    <Debug:WatchTime runat="server" ID="DWT" />
    <asp:TextBox runat="server" ID="TCU" CssClass="hide"></asp:TextBox>
    <table class="tablesit">
        <tr>
            <td>
    <table class="tabla">
<asp:PlaceHolder runat="server" ID="PAmdocs" Visible="false">
    <tr>
        <td>Caso SIT Web</td>
        <td colspan="3">
            <asp:UpdatePanel ID="UCA" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:DropDownList ID="DAmdocsCase" runat="server" DataSourceID="SAmdocsCase" Width="352px"
                        DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="DAmdocsCase_SelectedIndexChanged">
                        <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SAmdocsCase" runat="server"
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        SelectCommand="SELECT id,CONCAT(id,'-',IFNULL(nombre,''),' ',IFNULL(apellido,''),'. ',creacion) AS nombre 
                                    FROM amdocs_case 
                                    WHERE ods IS NULL 
                                    AND (0=0 OR cac=@cac) 
                                    AND creacion>NOW()-INTERVAL 1 HOUR
                                    ORDER BY id;">
                        <SelectParameters>
                            <asp:ControlParameter ControlID="DCAC" Name="cac" PropertyName="SelectedValue" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="TDocumento" />
                    <asp:PostBackTrigger ControlID="DAmdocsCase" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
    </tr>
</asp:PlaceHolder>
<asp:PlaceHolder runat="server" ID="PCasoClaro" Visible="false">
    <tr>
        <td>Caso Claro</td>
        <td colspan="3">
            <asp:UpdatePanel ID="UCC" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:DropDownList ID="DCasoClaro" runat="server" DataSourceID="SCasoClaro" Width="100%"
                        DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="DCasoClaro_SelectedIndexChanged">
                        <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SCasoClaro" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        SelectCommand="SELECT id, CONCAT('[', RIGHT(id, 2), '] - ', documento,' - ',IFNULL(nombres,''),' ',IFNULL(apellidos,''),'. (',creacion, ')') AS nombre 
                                FROM consultor
                                WHERE cav=@cac
                                AND ods IS NULL
                                AND creacion>NOW()-INTERVAL 1 HOUR
                                ORDER BY documento">
                        <SelectParameters>
                            <asp:ControlParameter ControlID="DCAC" Name="cac" PropertyName="SelectedValue" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="TDocumento" />
                    <asp:PostBackTrigger ControlID="DCasoClaro" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
        <td colspan="2">
            <asp:UpdatePanel ID="UCL" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:HyperLink runat="server" ID="HCasoClaro" NavigateUrl="~/ODS/Consultor" Visible="false" Target="_blank" Text="Ver caso"></asp:HyperLink>
                    &nbsp;<asp:HyperLink runat="server" ID="HArchivo" Visible="false" Text="Soporte" CssClass="archivo"></asp:HyperLink>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="TDocumento" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
    </tr>
</asp:PlaceHolder>
    <tr>
        <td>ODS<asp:RequiredFieldValidator ControlToValidate="TODS" ErrorMessage="Por favor ingrese una ODS." 
	        ID="RODS" runat="server" Display="Dynamic" ValidationGroup="ods" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td width=1 class="nowrap">
            <asp:TextBox runat="server" ID="TODS" CssClass="entero"></asp:TextBox>
            <asp:LinkButton runat="server" ID="BBuscar" CssClass="btn btn-xs btn-default" OnClick="BBuscar_Clicked" ValidationGroup="ods"><i class="fa fa-search"></i></asp:LinkButton>
        </td>
        <td width=1>Fecha<sdg:DateTimeValidator runat="server" ID="DTVFecha" ControlToValidate="TFecha" ErrorMessage="Por favor ingrese una fecha valida." 
                    Display="Dynamic" SetFocusOnError="true">*</sdg:DateTimeValidator><asp:RequiredFieldValidator ControlToValidate="TFecha" ErrorMessage="Por favor ingrese una fecha." ID="R4" 
                            runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="RE1" ControlToValidate="TFecha" 
                            ErrorMessage="Por favor ingrese una fecha valida" Display="Dynamic" SetFocusOnError="true" 
                            ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((19|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((19|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((19|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)))) (0[0-9]|1\d|2[0-3]):([0-5]\d)$" 
                            runat="server" >*</asp:RegularExpressionValidator>
        </td>
        <td width=1><asp:TextBox runat="server" ID="TFecha" CssClass="fechahora"></asp:TextBox></td>
        <td width=1>CAC<asp:RequiredFieldValidator ControlToValidate="DCAC" ErrorMessage="Por favor seleccione un CAC." 
	        ID="RC" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td style="white-space:nowrap">
            <asp:UpdatePanel runat="server" ID="UCAC" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:DropDownList ID="DCAC" runat="server" DataSourceID="SCAC" CssClass="amc"
                        DataTextField="nombre" DataValueField="id" AutoPostBack="True" 
                    onselectedindexchanged="DCAC_SelectedIndexChanged">
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SCAC" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        SelectCommand="SELECT id, nombre FROM shared 
                        WHERE nReservado=5 AND (szReservado IS NULL OR szReservado!=-1) AND (extra IS NULL OR extra!=-1) 
                        AND (@all=1 OR FIND_IN_SET(id, '@cacs')!=0)
                        ORDER BY nombre">
                        <SelectParameters>
                            <asp:Parameter Name="all" DefaultValue="0" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="TDocumento" />
                    <asp:PostBackTrigger ControlID="DCAC" />
                </Triggers>
            </asp:UpdatePanel>
            <asp:UpdatePanel ID="UCiudad" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:Label runat="server" ID="LCiudad"></asp:Label>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="TDocumento" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
    </tr>
    <tr>
        <td colspan="6" class="tdHeader"><div>Usuario</div></td>
    </tr>
    <tr class="altrow">
        <td class="tdl">Documento<asp:RegularExpressionValidator ID="RDocumento" ControlToValidate="TDocumento" ErrorMessage="Por favor ingrese un documento valido" 
		    Display="Dynamic" SetFocusOnError="true" ValidationExpression="^$" runat="server" >*</asp:RegularExpressionValidator><asp:RequiredFieldValidator ControlToValidate="TDocumento" 
		    ErrorMessage="Por favor ingrese un documento." ID="R1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><asp:RegularExpressionValidator ControlToValidate="TDocumento" ValidationExpression="^[0-9]+$" ID="REDocumento" runat="server" 
	                                    ErrorMessage="Por favor ingrese un numero entero." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator></td>
        <td>
        <asp:UpdatePanel runat="server" ID="UDoc" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:TextBox runat="server" ID="TDocumento" CssClass="likenumero"
                    AutoPostBack="true" ontextchanged="TDocumento_TextChanged"></asp:TextBox>
            </ContentTemplate>
        </asp:UpdatePanel></td>
        <td>Nombre<asp:RequiredFieldValidator ControlToValidate="TNombre" ErrorMessage="Por favor ingrese un nombre." ID="R2" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td>
            <asp:UpdatePanel ID="UN" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:TextBox runat="server" ID="TNombre" Width="98%"></asp:TextBox>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="TDocumento" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
        <td>Tipo<asp:RequiredFieldValidator ControlToValidate="DTipo" ErrorMessage="Por favor seleccione un tipo de usuario." 
	        ID="R8" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td class="tdr">
            <asp:UpdatePanel runat="server" ID="UTC" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:DropDownList ID="DTipo" runat="server" DataSourceID="STipo" CssClass="anchomaxcombo" 
                        DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                        <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                    </asp:DropDownList>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="TDocumento" />
                </Triggers>
            </asp:UpdatePanel>
            <asp:SqlDataSource ID="STipo" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=44 AND szReservado IS NULL ORDER BY nombre">
            </asp:SqlDataSource>
        </td>
    </tr>
    <tr>
        <td class="tdl tdb">Teléfono
            <asp:RequiredFieldValidator ControlToValidate="TTelefono" ErrorMessage="Por favor ingrese un número de teléfono." 
	            ID="RT" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="RTelefono" ControlToValidate="TTelefono" ErrorMessage="Por favor ingrese un teléfono valido" 
		    Display="Dynamic" SetFocusOnError="true" ValidationExpression="^$" runat="server" >*</asp:RegularExpressionValidator><asp:RegularExpressionValidator ControlToValidate="TTelefono" ValidationExpression="^[0-9]+$" ID="RETelefono" runat="server" 
	                                    ErrorMessage="Por favor ingrese un numero entero." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator></td>
        <td class="tdb">
            <asp:UpdatePanel runat="server" ID="UT" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:TextBox runat="server" ID="TTelefono" CssClass="likenumero modelo"></asp:TextBox>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="TDocumento" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
        <td class="tdb">Dirección
            <asp:RequiredFieldValidator ControlToValidate="TDireccion" ErrorMessage="Por favor ingrese una dirección." ID="R3" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
            <asp:CustomValidator runat="server" ID="CD" ErrorMessage="Por favor ingrese una dirección valida." 
                        ClientValidationFunction="cd_ServerValidate" OnServerValidate="CD_ServerValidate"
                        Display="Dynamic" SetFocusOnError="true" ControlToValidate="TDireccion">*</asp:CustomValidator>
        </td>
        <td class="tdb">
            <asp:UpdatePanel ID="UD" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:TextBox runat="server" ID="TDireccion" Width="98%"></asp:TextBox>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="TDocumento" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
        <td class="tdb">Email<asp:RequiredFieldValidator ControlToValidate="TEmail" ErrorMessage="Por favor ingrese una dirección de correo." ID="R5" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td class="tdr tdb">
            <asp:UpdatePanel ID="UE" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:TextBox runat="server" ID="TEmail" Width="98%"></asp:TextBox>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="TDocumento" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
    </tr>
    <tr>
        <td colspan="6" class="tdHeader">
            <asp:UpdatePanel ID="UM" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:Label runat="server" ID="LMarca" Text="Teléfono"></asp:Label>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="UCModelo$TModelo" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
    </tr>
    <tr>
        <td class="tdl"></td>
        <td>
        <asp:UpdatePanel ID="UR" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Menu runat="server" ID="MReingresos">
                    <DynamicHoverStyle CssClass="GridAltRow"/>
                    <DynamicMenuItemStyle  CssClass="GridRow" />
                </asp:Menu>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="TImei" />
            </Triggers>
        </asp:UpdatePanel>
        </td>
        <td></td>
        <td colspan="2" class="nowrap">
            <asp:UpdatePanel ID="UC" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:HyperLink runat="server" ID="HCambio" Target="_blank" Visible="false"></asp:HyperLink>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="TImei" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
        <td class="tdr">
            <asp:Menu runat="server" ID="MArchivos" Visible="false">
                <DynamicHoverStyle CssClass="GridAltRow"/>
                <DynamicMenuItemStyle  CssClass="GridRow" />
            </asp:Menu>
        </td>
    </tr>
    <tr class="altrow">
        <td class="tdl">Modelo<asp:RequiredFieldValidator ControlToValidate="UCModelo$TModeloID" ErrorMessage="Por favor ingrese un modelo." 
                                    ID="RModelo" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td><uc1:Modelo ID="UCModelo" runat="server" CssClass="modelo" AutoPostBack="true" OnTextChanged="OnModelo_TextChanged" /></td>
        <td>Color
        <asp:UpdatePanel runat="server" ID="UVColor" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:RequiredFieldValidator ControlToValidate="DColor" ErrorMessage="Por favor seleccione un color." 
	                ID="RColor" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
	        </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="UCModelo$TModelo" />
            </Triggers>
        </asp:UpdatePanel></td>
        <td>
            <asp:UpdatePanel runat="server" ID="UColor" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:DropDownList ID="DColor" runat="server" DataSourceID="SColor"
                        DataTextField="nombre" DataValueField="id" Width="100%" CssClass="amc">
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SColor" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        SelectCommand="(SELECT '' AS id,'(Ninguno)' AS nombre) UNION (SELECT CAST(id AS CHAR) AS id, descripcion AS nombre FROM shared WHERE nReservado=30 AND nombre=@modelo AND szReservado IS NULL ORDER BY nombre)">
                        <SelectParameters>
                            <asp:ControlParameter ControlID="UCModelo$TModeloID" Name="modelo" PropertyName="Text" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="UCModelo$TModelo" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
        <td>MIN
            <asp:RequiredFieldValidator ControlToValidate="TMin" ErrorMessage="Por favor ingrese un número de MIN." 
	            ID="RM" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="RMIN" ControlToValidate="TMin" ErrorMessage="Por favor ingrese un MIN valido" 
		Display="Dynamic" SetFocusOnError="true" ValidationExpression="^$" runat="server" >*</asp:RegularExpressionValidator><asp:RegularExpressionValidator ControlToValidate="TMin" ValidationExpression="^[0-9]+$" ID="REMin" runat="server" 
	                                    ErrorMessage="Por favor ingrese un numero entero." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator></td>
        <td class="tdr"><asp:TextBox runat="server" ID="TMin" Width="145px" CssClass="likenumero amc"></asp:TextBox></td>
    </tr>
    <tr>
        <td class="tdl tdb">IMEI<asp:RequiredFieldValidator ControlToValidate="TImei" ErrorMessage="Por favor ingrese un imei." ID="RVIMEI" runat="server" 
                                        Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><asp:UpdatePanel runat="server" ID="UVIMEI" UpdateMode="Conditional">
            <ContentTemplate><asp:RegularExpressionValidator ID="RIMEI" ControlToValidate="TImei" ErrorMessage="Por favor ingrese un IMEI valido." 
                                Display="Dynamic" SetFocusOnError="true" ValidationExpression="^ $" runat="server" >*</asp:RegularExpressionValidator><asp:RegularExpressionValidator 
                                ID="RPropiedades" ControlToValidate="TPropiedades" ErrorMessage="Por favor ingrese un valor valido." Display="Dynamic" SetFocusOnError="true" 
                                ValidationExpression="^ $" runat="server" >*</asp:RegularExpressionValidator><asp:RequiredFieldValidator ControlToValidate="TPropiedades" ErrorMessage="Por favor ingrese una propiedad." 
                                        ID="RePropiedades" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><asp:CustomValidator runat="server" ControlToValidate="TImei" ErrorMessage="Por favor ingrese un IMEI valido." 
                                        ClientValidationFunction="onValidate_IMEI" OnServerValidate="OnValidate_IMEI"
                    Display="Dynamic" SetFocusOnError="true">*</asp:CustomValidator>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="UCModelo$TModelo" />
            </Triggers>
        </asp:UpdatePanel>
        </td>
        <td class="tdb" colspan="2">
            <asp:UpdatePanel runat="server" ID="UIMEI" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:TextBox runat="server" ID="TImei" AutoPostBack="true" Width="98%" 
                        ontextchanged="TImei_TextChanged"></asp:TextBox>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="UCModelo$TModelo" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
        <td class="tdb">
            <asp:UpdatePanel runat="server" ID="UA" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:TextBox runat="server" ID="TPropiedades" Width="98%"></asp:TextBox>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="UCModelo$TModelo" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
        <td class="tdb">Servicio<asp:RequiredFieldValidator ControlToValidate="DServicio" ErrorMessage="Por favor seleccione un servicio."
	        ID="RS" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td class="tdb tdr"><asp:DropDownList ID="DServicio" runat="server" DataSourceID="SServicio" CssClass="amc" Width="100%" 
                    DataTextField="nombre" DataValueField="id">
                </asp:DropDownList>
                <asp:SqlDataSource ID="SServicio" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="(SELECT '' AS id,'(Ninguno)' AS nombre) UNION
                            (SELECT id, nombre FROM shared 
                            WHERE nReservado=43 
                            AND szReservado IS NULL 
                            AND (@barra=0 OR parametro1=1)
                            ORDER BY nombre)">
                    <SelectParameters>
                        <asp:Parameter Name="barra" DefaultValue="0" />
                    </SelectParameters>
                </asp:SqlDataSource></td>
    </tr>
    <tr>
        <td colspan="6" class="tdHeader"><div>Problema<asp:CustomValidator runat="server" ErrorMessage="Por favor seleccione por lo menos un problema." 
                                        ClientValidationFunction="onValidate_Problemas" OnServerValidate="OnValidate_Problemas" ID="CV2"
                    Display="Dynamic" SetFocusOnError="true">*</asp:CustomValidator></div></td>
    </tr>
    <tr>
        <td colspan="6" class="tdb tdr tdl">
            <asp:CheckBoxList runat="server" ID="CP" DataSourceID="SProblema" DataTextField="nombre" DataValueField="id" RepeatColumns="5" CssClass="tgrid" Width="100%">
            </asp:CheckBoxList>
            <asp:SqlDataSource ID="SProblema" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT szReservado AS id, nombre FROM shared WHERE nReservado=12 AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre">
                </asp:SqlDataSource></td>
    </tr>
    <tr>
        <td colspan="2" class="tdHeader"><div>Condición ingreso<asp:CustomValidator runat="server" ID="CV1" ErrorMessage="Por favor seleccione por lo menos una condición de ingreso." 
                                        ClientValidationFunction="onValidate_CIngreso" OnServerValidate="OnValidate_CIngreso"
                    Display="Dynamic" SetFocusOnError="true">*</asp:CustomValidator></div></td>
        <td colspan="4" class="tdHeader"><asp:Label runat="server" ID="LIF" Text="Inspección física"></asp:Label></td>
    </tr>
    <tr>
        <td colspan="2" class="tdl tdr">
            <asp:CheckBoxList runat="server" ID="CCI" DataSourceID="SCondicionIngreso" RepeatColumns="2" DataTextField="nombre" DataValueField="id" CssClass="tgrid cingreso" Width="100%">
            </asp:CheckBoxList>
            <asp:SqlDataSource ID="SCondicionIngreso" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT CAST(CONCAT(id,'_',IFNULL(szReservado,'0')) AS CHAR) AS id, nombre FROM shared WHERE nReservado=11 AND (szReservado!='-1' OR szReservado IS NULL) ORDER BY IFNULL(szReservado,0)&1=0">
            </asp:SqlDataSource>
        </td>
        <td colspan="4" class="tdl tdr" valign="top">
            <asp:DataList runat="server" RepeatColumns="5" ID="DI" 
                DataSourceID="SInspeccion" DataKeyField="id" CssClass="inpeccion" 
                CellPadding="0" CellSpacing="0" onitemcreated="DI_ItemCreated">
                <ItemTemplate>
                    <table cellpadding=0 cellspacing=0>
                        <tr>
                            <td nowrap="nowrap">
                                <asp:Label runat="server" AssociatedControlID="DI" ID="LV" Text='<%# Eval("nombre") %>'></asp:Label><asp:RequiredFieldValidator ControlToValidate="DI" 
                                            ErrorMessage='<%# string.Format("Por favor ingrese un estado para {0}.", Eval("nombre")) %>'
                                            ID="R" runat="server" Display="Dynamic" SetFocusOnError="false">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr class="altrow">
                            <td>
                                <asp:DropDownList ID="DI" runat="server" DataSourceID="SValor" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" CssClass="ec">
                                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                                </asp:DropDownList>
                                <asp:SqlDataSource ID="SValor" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    SelectCommand="SELECT parametro1 AS id, nombre FROM shared WHERE nReservado=9 AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre">
                                </asp:SqlDataSource>
                            </td>
                        </tr>
                    </table>
                </ItemTemplate>
            </asp:DataList>
            <asp:SqlDataSource ID="SInspeccion" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=10 AND szReservado IS NULL ORDER BY descripcion">
            </asp:SqlDataSource>
            <asp:PlaceHolder runat="server" ID="PReparacion" Visible="false">
                <table style="width: 100%;">
                    <tr>
                        <td class="px">Sintoma<asp:RequiredFieldValidator ControlToValidate="DS" ErrorMessage="Por favor seleccione un sintoma." Enabled="false"
	                                        ID="RSintoma" CssClass="vrsintoma" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                        <td class="px">
                            <asp:UpdatePanel runat="server" ID="US" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="DS" runat="server" DataSourceID="SSintoma" CssClass="amc sintoma" AppendDataBoundItems="true" AutoPostBack="true" 
                                        DataTextField="nombre" DataValueField="id">
                                        <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:SqlDataSource ID="SSintoma" runat="server" 
                                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                        SelectCommand="SELECT id,CONCAT(nombre, ' - ', descripcion) AS nombre FROM shared WHERE nReservado=7 AND szReservado=@marca AND parametro2 IS NOT NULL ORDER BY nombre">
                                        <SelectParameters>
                                            <asp:ControlParameter ControlID="HMarca" PropertyName="Value" Name="marca" DefaultValue="-7" />
                                        </SelectParameters>
                                    </asp:SqlDataSource>
                                    <asp:HiddenField runat="server" ID="HMarca" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="UCModelo$TModelo" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="px nw"><span id="sFalla" class="hidet">Falla</span>
                            <asp:RequiredFieldValidator ControlToValidate="DF" ErrorMessage="Por favor seleccione una falla." Enabled="false"
	                                        ID="RF" CssClass="vrfalla" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                        <td>
                            <asp:UpdatePanel runat="server" ID="IF" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="DF" runat="server" DataSourceID="SFalla" CssClass="amc falla"
                                        DataTextField="nombre" DataValueField="id">
                                        <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:SqlDataSource ID="SFalla" runat="server" 
                                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                        SelectCommand="(SELECT '' AS id,'(Ninguno)' AS nombre) UNION (SELECT shared.id,CONCAT(shared.nombre, ' - ', shared.descripcion) AS nombre FROM shared AS sintoma
                                                    LEFT JOIN shared ON (shared.nReservado=39 AND shared.parametro1=@marca AND FIND_IN_SET(shared.id, sintoma.szParametro2)!=0)
                                                    WHERE 
                                                    sintoma.id=@sintoma
                                                    AND shared.id IS NOT NULL
                                                    AND shared.parametro2 IS NOT NULL
                                                    ) ORDER BY nombre">
                                        <SelectParameters>
                                            <asp:ControlParameter ControlID="HMarca" PropertyName="Value" Name="marca" DefaultValue="-7" />
                                            <asp:ControlParameter ControlID="DS" PropertyName="SelectedValue" Name="sintoma" DefaultValue="-7" />
                                        </SelectParameters>
                                    </asp:SqlDataSource>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="UCModelo$TModelo" />
                                    <asp:AsyncPostBackTrigger ControlID="DS" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td>Código<asp:RequiredFieldValidator ControlToValidate="DR" ErrorMessage="Por favor seleccione una reparación." ID="RR" CssClass="vreparacion" Enabled="false"
	                                    runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                        <td>
                            <asp:UpdatePanel runat="server" ID="UCR" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="DR" runat="server" DataSourceID="SReparacion" CssClass="amc reparacion"
                                        DataTextField="nombre" DataValueField="id">
                                        <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:SqlDataSource ID="SReparacion" runat="server" 
                                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                        SelectCommand="(SELECT '' AS id,'(Ninguno)' AS nombre) UNION (SELECT shared.id,IFNULL(CONCAT(shared.nombre, ' - ',SUBSTRING_INDEX(shared.descripcion,'?', 1)),'') AS nombre 
                                                        FROM shared AS sintoma
                                                        LEFT JOIN shared ON (shared.nReservado=8 AND shared.szReservado=@marca AND FIND_IN_SET(shared.id, sintoma.szParametro1)!=0)
                                                        WHERE 
                                                        sintoma.id=@sintoma
                                                        AND shared.parametro2 IS NOT NULL
                                                        AND shared.id IS NOT NULL) ORDER BY nombre">
                                        <SelectParameters>
                                            <asp:ControlParameter ControlID="HMarca" PropertyName="Value" Name="marca" DefaultValue="-7" />
                                            <asp:ControlParameter ControlID="DS" PropertyName="SelectedValue" Name="sintoma" DefaultValue="-7" />
                                        </SelectParameters>
                                    </asp:SqlDataSource>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="UCModelo$TModelo" />
                                    <asp:AsyncPostBackTrigger ControlID="DS" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" class="tdHeader">Entrega</td>
                    </tr>
                    <tr>
                        <td class="nw">Estado final
                            <asp:UpdatePanel runat="server" ID="UVP" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:RequiredFieldValidator ControlToValidate="DEstado" ErrorMessage="Por favor seleccione un estado." 
	                                ID="RE" Enabled="false" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator 
                                        ID="RFormatoPropiedades" ControlToValidate="TPEF" ErrorMessage="Por favor ingrese un valor valido." Display="Dynamic" SetFocusOnError="true" 
                                        ValidationExpression="^ $" runat="server" >*</asp:RegularExpressionValidator><asp:RequiredFieldValidator ControlToValidate="TPEF" ErrorMessage="Por favor ingrese una propiedad." 
                                                ID="RPEF" Enabled="false" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><asp:CustomValidator ID="CIMEI" runat="server" ControlToValidate="TPEF" ErrorMessage="Por favor ingrese un IMEI valido." 
                                                ClientValidationFunction="onValidate_IMEI" OnServerValidate="OnValidate_IMEI"
                                        Display="Dynamic" SetFocusOnError="true">*</asp:CustomValidator>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DEstado" />
                                    <asp:AsyncPostBackTrigger ControlID="UCModelo$TModelo" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td>
                            <asp:DropDownList ID="DEstado" runat="server" DataSourceID="SEstado" CssClass="amc" 
                                DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="DEstado_SelectedIndexChanged">
                                <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                            </asp:DropDownList>
                            <asp:SqlDataSource ID="SEstado" runat="server" 
                                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=14 AND szReservado IS NULL AND parametro1&4 ORDER BY nombre">
                            </asp:SqlDataSource>
                        </td>
                        <td colspan="2">
                            <asp:UpdatePanel runat="server" ID="UPEF" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:TextBox runat="server" ID="TPEF" Width="100%"></asp:TextBox>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DEstado" />
                                    <asp:AsyncPostBackTrigger ControlID="UCModelo$TModelo" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
            </asp:PlaceHolder>
        </td>
    </tr>
    <tr>
        <td class="tdl tdb">Compra<sdg:DateTimeValidator runat="server" ID="DTVCompra" ControlToValidate="TCompra" ErrorMessage="Por favor ingrese una fecha valida." 
                    Display="Dynamic" SetFocusOnError="true">*</sdg:DateTimeValidator><asp:RequiredFieldValidator ControlToValidate="TCompra" ErrorMessage="Por favor ingrese una fecha de compra." 
	                ID="RCompra" runat="server" Display="Dynamic" SetFocusOnError="false">*</asp:RequiredFieldValidator>
            <div class="egarantia">Motivo<asp:RequiredFieldValidator ControlToValidate="DGarantia" ErrorMessage="Por favor seleccione un motivo de extensión de garantía." 
	            ID="REG" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></div>
        </td>
        <td class="tdb">
            <asp:TextBox runat="server" ID="TCompra" CssClass="fecha"></asp:TextBox>
            <div class="egarantia">
                <asp:DropDownList ID="DGarantia" runat="server" DataSourceID="SGarantia" AppendDataBoundItems="true" 
                    DataTextField="nombre" DataValueField="id" CssClass="amc">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SGarantia" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=60 AND szReservado IS NULL ORDER BY nombre">
                </asp:SqlDataSource>
            </div>
        </td>
        <asp:PlaceHolder runat="server" ID="PIF">
        <td class="tdb tdl tdvt" nowrap="nowrap">Serial Batería<asp:RegularExpressionValidator ID="RSerialBateria" ControlToValidate="TSerialBateria" ErrorMessage="Por favor ingrese un serial de batería valido." 
		        Display="Dynamic" SetFocusOnError="true" ValidationExpression="^$" runat="server" >*</asp:RegularExpressionValidator><asp:RequiredFieldValidator ControlToValidate="TSerialBateria" ErrorMessage="Por favor ingrese un serial de batería." 
	            ID="RBateria" runat="server" Display="Dynamic">*</asp:RequiredFieldValidator></td>
        <td class="tdb tdvt"><asp:TextBox runat="server" ID="TSerialBateria"></asp:TextBox><br /></td>
        <td class="tdb tdvt">Memoria<asp:RequiredFieldValidator ControlToValidate="DMemoria" ErrorMessage="Por favor seleccione una memoria." 
	            ID="RMemoria" runat="server" Display="Dynamic">*</asp:RequiredFieldValidator></td>
        <td class="tdb tdr tdvt">
            <asp:DropDownList ID="DMemoria" runat="server" DataSourceID="SMemoria" AppendDataBoundItems="true" 
                DataTextField="nombre" DataValueField="id">
                <asp:ListItem Text="No" Value=""></asp:ListItem>
            </asp:DropDownList>
            <asp:SqlDataSource ID="SMemoria" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=26 AND szReservado IS NULL AND nombre!='no' ORDER BY nombre">
            </asp:SqlDataSource>
        </td>
        </asp:PlaceHolder>
        <asp:PlaceHolder runat="server" ID="PRB" Visible="false">
            <td class="tdb tdl tdvt" style="padding-right: 25px;">Entrega<sdg:DateTimeValidator runat="server" ID="DTVEntrega" ControlToValidate="TEntrega" ErrorMessage="Por favor ingrese una fecha valida." 
                Display="Dynamic" SetFocusOnError="true">*</sdg:DateTimeValidator></td>
            <td class="tdb tdvt"><asp:TextBox runat="server" ID="TEntrega" CssClass="fechahora"></asp:TextBox></td>
            <td class="tdb tdr tdvt" colspan="2">
                <asp:Button runat="server" CssClass="pull-right" Visible="false" Text="Ingresar a ST" ID="BIngresoST" CausesValidation="false" OnClick="BIngresoST_Click" />
            </td>
        </asp:PlaceHolder>
    </tr>
    <asp:PlaceHolder runat="server" ID="PRegistroFotografico">
    <tr>
        <td colspan="6" class="tdHeader">
            <div>
            <a data-toggle="collapse" id="rf" class="rfa" href="#collapse1"><i class="fa fa-file-image-o"></i> Registro fotográfico <asp:Label runat="server" ID="LF"></asp:Label>
                    <span class="pull-right">
                        <i class="fa fa-chevron-down"></i>
                    </span>
                </a></div>
            </td>
    </tr>
    <tr>
        <td colspan="6" class="tdl tdr">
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

                <div id="collapse1" class="panel-collapse collapse">
                    <asp:UpdatePanel runat="server" ID="URF" UpdateMode="Conditional" Visible="false">
                        <ContentTemplate>
                            <asp:Repeater runat="server" ID="RFotos">
                                <HeaderTemplate><div class="container-gallery"><div class="row"></HeaderTemplate>
                                <ItemTemplate>
                                    <div class="col-lg-3 col-md-4 col-xs-6 thumb">
                                        <a class="thumbnail" title="<%# Eval("Id") %>" href="<%# ResolveClientUrl(Eval("Nombre").ToString()) %>" data-gallery>
                                            <img class="img-responsive lazy" src="<%# ResolveClientUrl("~/img/ajax-loader.gif") %>" data-original="<%# ResolveClientUrl(Eval("Nombre").ToString()) %>" alt="">
                                        </a>
                                        <div class="thumbnail-footer">
                                            <asp:HyperLink runat="server" ID="HF" Text='<%# Eval("Id") %>' NavigateUrl='<%# Eval("Nombre") %>'></asp:HyperLink>
                                            <asp:LinkButton runat="server" ID="BF" CssClass="btn btn-danger btn-xs" Visible='<%# CUsuario.GetInstance().CanDelete() %>' 
                                                OnClick="BF_Click" CommandArgument='<%# Eval("Id") %>'
                                                CausesValidation="False" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton>
                                        </div>
                                    </div>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label Visible='<%# RFotos.Items.Count==0 %>' runat="server" ID="L" Text="No se encontraron archivos"></asp:Label>
                                    </div></div></FooterTemplate>
                            </asp:Repeater>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </asp:PlaceHolder>
        </td>
    </tr>
    </asp:PlaceHolder>
    <asp:PlaceHolder runat="server" ID="PSubirImagenes">
    <tr>
        <td class="tdl">Archivos<asp:CustomValidator runat="server" ID="CVFoto" ErrorMessage="Por favor seleccione por lo menos 1 archivos." 
                        ClientValidationFunction="cvFoto_ServerValidate" OnServerValidate="CVFoto_ServerValidate"
                        Display="Dynamic" SetFocusOnError="true" ControlToValidate="FFoto" ValidateEmptyText="true">*</asp:CustomValidator></td>
        <td colspan="5" class="tdr"><asp:FileUpload runat="server" ID="FFoto" AllowMultiple="true" /></td>
    </tr>
    </asp:PlaceHolder>
    <tr>
        <td colspan="6" class="inconsistencia tdr" id="inconsistencias">
             <asp:UpdatePanel ID="UI" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:PlaceHolder runat="server" ID="PInconsistencias" Visible="false">
                    <table width="100%" style="border-collapse: collapse;">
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
                        <td colspan="4" class="tdb"><asp:TextBox runat="server" ID="TInconsistencias" Width="99%"></asp:TextBox></td>
                    </tr>
                    </table>
                    </asp:PlaceHolder>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="TDocumento" />
                </Triggers>
            </asp:UpdatePanel>   
        </td>
    </tr>
    <tr>
        <td colspan="6" class="inconsistencia tdr" id="factura">
            <asp:UpdatePanel ID="UF" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:PlaceHolder runat="server" ID="PFactura" Visible="false">
                        <table width="100%" style="border-collapse: collapse;">
                            <tr>
                                <td colspan="6" class="tdHeader"><div>Factura</div></td>
                            </tr>
                            <tr>
                                <td class="tdb tdl" width=90>Número<asp:RequiredFieldValidator ControlToValidate="TFactura" ErrorMessage="Por favor ingrese una factura." 
	                                        ID="RFactura" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="RFacturaFormato" ControlToValidate="TFactura" ErrorMessage="Por favor ingrese un factura valida." 
		                                    Display="Dynamic" SetFocusOnError="true" ValidationExpression="^$" runat="server" >*</asp:RegularExpressionValidator></td>
                                <td class="tdb" width=160><asp:TextBox runat="server" ID="TFactura" CssClass="likenumero"></asp:TextBox></td>
                                <td class="tdb" width=90>Valor<asp:RequiredFieldValidator ControlToValidate="TValor" ErrorMessage="Por favor ingrese un valor." 
	                                ID="RValor" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
	                                <asp:RegularExpressionValidator ValidationExpression="^\$[+-]?[0-9]{1,3}(?:,?[0-9]{3})*(?:\.[0-9]{2})?$" ID="RDecimal" runat="server" ControlToValidate="TValor"
	                                    ErrorMessage="Por favor ingrese un numero decimal." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator>
	                                </td>
                                <td class="tdb" width=1><asp:TextBox runat="server" ID="TValor" CssClass="dinero"></asp:TextBox></td>
                                <td class="tdb"></td>
                            </tr>
                        </table>
                    </asp:PlaceHolder>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="UCModelo$TModelo" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
    </tr>
    <tr>
        <td colspan="6" class="inconsistencia" id="prestamo">
            <asp:UpdatePanel ID="UP" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:PlaceHolder runat="server" ID="PPrestamo" Visible="false">
                        <table width="100%" class="tabla">
                            <tr>
                                <td colspan="7" class="tdHeader"><div>Prestamo <asp:Label runat="server" ID="LMarcaP"></asp:Label> <asp:Label runat="server" ID="LPrestamo" Font-Bold="false" CssClass="pull-right"></asp:Label></div></td>
                            </tr>
                            <tr>
                                <td class="tdl tdb" style="width: 88px;">Motivo</td>
                                <td class="tdb" style="width: 1px"><asp:DropDownList ID="DMotivo" runat="server" DataSourceID="SMotivo" CssClass="amc" 
                                            DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" AutoPostBack="true" onselectedindexchanged="DMotivo_SelectedIndexChanged">
                                                <asp:ListItem Text="Prestamo" Value=""></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:SqlDataSource ID="SMotivo" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=38 AND szReservado IS NULL ORDER BY nombre">
                                        </asp:SqlDataSource></td>
                                <asp:PlaceHolder runat="server" ID="PPrestamoM">
                                    <td class="tdb" style="width: 60px">Modelo<asp:RequiredFieldValidator ControlToValidate="UCModeloP$TModeloID" ErrorMessage="Por favor ingrese un modelo." ID="RModeloP" 
                                    runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td class="tdb" style="width: 150px">
                                        <uc1:Modelo ID="UCModeloP" runat="server" CssClass="modelo" AutoPostBack="true" OnTextChanged="OnModeloP_TextChanged" />
                                    </td>
                                    <td class="tdb">IMEI<asp:RequiredFieldValidator ControlToValidate="TIMEIP" ErrorMessage="Por favor ingrese un IMEI." 
	                                    ID="RVIMEIP" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
	                                    <asp:RegularExpressionValidator ID="RIMEIP" ControlToValidate="TIMEIP" ErrorMessage="Por favor ingrese un IMEI valido." 
                                            Display="Dynamic" SetFocusOnError="true" ValidationExpression="^ $" runat="server" >*</asp:RegularExpressionValidator>
                                        <asp:CustomValidator ID="CIMEIP" runat="server" ControlToValidate="TIMEIP" ErrorMessage="Por favor ingrese un IMEI valido." 
                                                ClientValidationFunction="onValidate_IMEI" OnServerValidate="OnValidate_IMEI"
                                                Display="Dynamic" SetFocusOnError="true">*</asp:CustomValidator>
	                                    </td>
                                    <td class="tdb"><asp:TextBox runat="server" ID="TIMEIP" Width="165px"></asp:TextBox></td>
                                </asp:PlaceHolder>
                                <td class="tdb tdr"></td>
                            </tr>
                        </table>
                    </asp:PlaceHolder>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="TDocumento" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
    </tr>
    <asp:PlaceHolder runat="server" ID="PDomicilio">
    <tr class="tdl tdr">
        <td>Domicilio</td>
        <td><asp:DropDownList ID="DDomicilio" runat="server">
                    <asp:ListItem Text="Sin confirmar" Value=""></asp:ListItem>
                    <asp:ListItem Text="Acepta" Value="1"></asp:ListItem>
                    <asp:ListItem Text="No acepta" Value="0"></asp:ListItem>
                </asp:DropDownList></td>
        <td>Recibió<asp:RequiredFieldValidator ControlToValidate="DRecibidoPor" ErrorMessage="Por favor seleccione un funcionario." 
	            ID="RRecibio" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td><asp:DropDownList ID="DRecibidoPor" runat="server" DataSourceID="SRecibidoPor" CssClass="amc" AppendDataBoundItems="true"
                    DataTextField="nombre" DataValueField="id">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SRecibidoPor" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT nombre,id FROM usuarios WHERE id=@usuario OR (grupo=2 AND estado IS NULL) ORDER BY nombre;">
                    <SelectParameters>
                        <asp:Parameter Name="usuario" Type="Int32" DefaultValue="0" />
                    </SelectParameters>
                </asp:SqlDataSource></td>
        <td></td>
        <td></td>
    </tr>
    </asp:PlaceHolder>
    <asp:PlaceHolder runat="server" ID="PTicketClaro">
    <tr class="tdl tdr altrow">
        <td>Turno Claro<asp:RequiredFieldValidator ControlToValidate="TTicketClaro" ErrorMessage="Por favor ingrese un numero de turno." 
	        ID="RTC" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td><asp:TextBox runat="server" ID="TTicketClaro" CssClass="entero"></asp:TextBox></td>
        <td>Reingreso</td>
        <td>
            <asp:RadioButtonList runat="server" ID="RReingreso" RepeatColumns="2" CssClass="rreingreso">
                <asp:ListItem Text="No" Value="0"></asp:ListItem>
                <asp:ListItem Text="Si" Value="1"></asp:ListItem>
            </asp:RadioButtonList>
        </td>
        <td><span class="rsolicitud">Solicitud</span><asp:RequiredFieldValidator ControlToValidate="DSolicitud" ErrorMessage="Por favor selecione una solicitud." 
	                            ID="RSol" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td><asp:DropDownList ID="DSolicitud" runat="server" DataSourceID="SSolicitud" CssClass="rsolicitud anchomaxcombo" AppendDataBoundItems="true" 
                DataTextField="nombre" DataValueField="id">
                <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
            </asp:DropDownList>
            <asp:SqlDataSource ID="SSolicitud" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=57 AND szReservado IS NULL ORDER BY nombre">
            </asp:SqlDataSource></td>
    </tr>
    <tr class="tdl tdr tdb">
        <td colspan="6" style="max-width: 200px; text-align: justify">Se informa que si la tarjeta SIM es utilizada en otro equipo no se le generará compensación, si no la utiliza CLARO le generará compensación al cliente</td>
    </tr>
    </asp:PlaceHolder>
    <asp:PlaceHolder runat="server" ID="POIngreso">
    <tr>
        <td colspan="6" class="tdHeader">Observaciones ingreso</td>
    </tr>
    </asp:PlaceHolder>
    <tr class="altrow tdr tdl">
        <td valign="top">Observaciones</td>
        <td colspan="5"><asp:TextBox runat="server" ID="TObservaciones" TextMode="MultiLine" Rows="1" Width="98%"></asp:TextBox></td>
    </tr>
    <tr class="tdr tdl tdb">
        <td valign="top">Comentarios</td>
        <td colspan="5"><asp:TextBox runat="server" ID="TComentarios" TextMode="MultiLine" Rows="1" Width="98%"></asp:TextBox></td>
    </tr>
    <asp:PlaceHolder runat="server" ID="POReparacion">
    <tr>
        <td colspan="6" class="tdHeader">Observaciones reparación</td>
    </tr>
    <tr class="tdr tdl">
        <td valign="top">Usuario
            <span id="ous" style="float:right; margin-top: 3px;"><i class="fa"></i><span></span></span>
            <asp:UpdatePanel runat="server" ID="UO" UpdateMode="Conditional" ClientIDMode="Static">
                <ContentTemplate>
                    <asp:RequiredFieldValidator ControlToValidate="TUsuario" Enabled="false" ErrorMessage="Por favor ingrese unas observaciones" 
                        ID="RU" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                    <asp:CustomValidator ID="CVU" runat="server" ControlToValidate="TUsuario" ErrorMessage="Por favor ingrese unas observaciones validas mayor a 200 carácteres." 
                        ClientValidationFunction="onValidate_Observaciones" OnServerValidate="OnValidate_Observaciones"
                        Display="Dynamic" SetFocusOnError="true">*</asp:CustomValidator>
                    <asp:RegularExpressionValidator ID="EU" Enabled="false" ControlToValidate="TUsuario" ErrorMessage="Por favor ingrese unas observaciones mayor a 200 carácteres" Display="Dynamic" SetFocusOnError="true" 
                            ValidationExpression=".{200,}" runat="server" >*</asp:RegularExpressionValidator>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="DEstado" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
        <td colspan="5"><asp:TextBox runat="server" ID="TUsuario" TextMode="MultiLine" Rows="1" Width="98%" CssClass="autogrow"></asp:TextBox></td>
    </tr>
    <tr class="tdr tdl tdb">
        <td valign="top">Centro de servicio</td>
        <td colspan="5"><asp:TextBox runat="server" ID="TCentro" TextMode="MultiLine" Rows="1" Width="98%" CssClass="autogrow"></asp:TextBox></td>
    </tr>
    </asp:PlaceHolder>
    <tr>
        <td colspan="6" style="word-break: break-word;">
            <asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label>
            <asp:ValidationSummary runat="server" />
        </td>
    </tr>
    <tr>
        <td colspan="2">
            <uc1:NuevaCorreccion runat="server" ID="UCNuevaCorreccion" Seccion="1" Visible="false" />
            <asp:Button runat="server" ID="BEliminar" CausesValidation="false" Visible="false" 
                Text="Eliminar" onclick="BEliminar_Click" /></td>
        <td></td>
        <td colspan="3" align="right">
            <asp:HyperLink runat="server" Visible="false" ID="HMotorola" Text="Crear Work Order Motorola" Target="_blank" NavigateUrl="~/Motorola/Ingreso"></asp:HyperLink>
            <asp:Button runat="server" ID="BAceptar" CssClass="corregir"
                Text="Aceptar" onclick="BAceptar_Click" />
                <asp:Button runat="server" 
                ID="BCancelar" Text="Cancelar" CausesValidation="false" 
                onclick="BCancelar_Click" /></td>
    </tr>
</table>

                </td>
            <td>
                <table>
                    <tr style="border: none; height: 2.1em;">
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td colspan="2" class="tdHeader"><div><span class="hides"><i class="fa fa-unlock-alt"></i> Seguridad</span><a id="btnsec" class=" btn btn-xs pull-right" href="#" onclick="return false;"><i class="fa fa-unlock-alt"></i></a></div></td>
                    </tr>
                    <tr class="hides">
                        <td class="tdl">Código de seguridad</td>
                        <td class="tdr"><asp:TextBox runat="server" ID="TContrasena"></asp:TextBox></td>
                    </tr>
                    <tr class="hides">
                        <td colspan="2" class="tdHeader"><div>Patrón de Bloqueo</div></td>
                    </tr>
                    <tr class="hides">
                        <td colspan="2" class="tdl tdr tdb"><div id="patternContainer"></div><asp:TextBox runat="server" ID="TPatron" CssClass="hide"></asp:TextBox></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
<asp:PlaceHolder runat="server" ID="PConfirmar">
<script type="text/javascript">
    $(function() {
        enableValidator($("#<%= RConfirmar.ClientID %>")[0], false);
        var boton = $(".corregir");
        if (!boton.is(":enabled"))
            return;
        boton.after('<input type="button" id="corbut" value="' + boton.val() + '" />').hide();
        $("#corbut").click(function() {
            // primero validemos la pagina antes de mostrar el dialogo.
            enableValidator($("#<%= RConfirmar.ClientID %>")[0], false);
            if (Page_ClientValidate()) {
                if ($("#<%= TPropiedades.ClientID %>").val().length == 0) { // hacemos el clic normal.
                    $("#corbut").hide();
                    boton.click();
                    return false;
                } else {
                    $("#<%= TConfirmar.ClientID %>").val("");
                    enableValidator($("#<%= CConfirmar.ClientID %>")[0], true);
                    enableValidator($("#<%= RConfirmar.ClientID %>")[0], true);
                    addDialog('#dPConfirmar', '#dConfirmar', true);
                    $("#dConfirmar").on("dialogclose", function(event, ui) {
                        enableValidator($("#<%= CConfirmar.ClientID %>")[0], false);
                        enableValidator($("#<%= RConfirmar.ClientID %>")[0], false);
                    });
                }
            }
        });
        $("#BCAceptar").click(function() {
            if (!Page_ClientValidate())
                return false;
            $("#corbut").hide();
            $("#dConfirmar").dialog('close');
            boton.click();
            return false;
        });
        $("#BCCancelar").click(function() {
            $("#dConfirmar").dialog('close');
            return false;
        });
    });
</script>
<div id="dPConfirmar">
<div id="dConfirmar" title="Confirmar propiedades" class="hidet">
<asp:TextBox runat="server" ID="TConfirmar"></asp:TextBox><br />
<asp:CompareValidator ID="CConfirmar" runat="server" ControlToCompare="TPropiedades" Enabled="false"
                    ControlToValidate="TConfirmar" Display="Dynamic" ErrorMessage="Las propiedades no coinciden"
                    SetFocusOnError="True"></asp:CompareValidator>
<asp:RequiredFieldValidator ControlToValidate="TConfirmar" ErrorMessage="Por favor ingrese un valor." Enabled="false"
	ID="RConfirmar" runat="server" Display="Dynamic" SetFocusOnError="true"></asp:RequiredFieldValidator>
<div align="right">
<button id="BCAceptar">Aceptar</button>
<button id="BCCancelar">Cancelar</button>
</div>
</div>
</div>
</asp:PlaceHolder>
<uc1:correcciones runat="server" ID="UCCorreccion" Visible="false" />
</asp:Content>