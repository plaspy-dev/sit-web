<%@ Page Title="Reparación" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="reparacion.aspx.cs" Inherits="sit_reparacion" %>
<%@ Register src="~/sit/correccion/tipo.ascx" TagName="correcciones" TagPrefix="uc1" %>
<%@ Register Src="~/sit/Modelo.ascx" TagName="Modelo" TagPrefix="uc1" %>
<%@ Register Src="~/sit/Tecnico.ascx" TagName="Tecnico" TagPrefix="uc1" %>
<%@ Register Src="~/sit/Alerta.ascx" TagName="Alerta" TagPrefix="uc1" %>
<%@ Register Src="~/debug/WatchTime.ascx" TagName="WatchTime" TagPrefix="Debug" %>
<%@ Register Src="~/sit/correccion/mensaje.ascx" TagPrefix="uc1" TagName="Correccion" %>
<%@ Register Src="~/sit/correccion/nueva.ascx" TagPrefix="uc1" TagName="NuevaCorreccion" %>
<%@ Register Src="~/sit/reparacionh/verificacion.ascx" TagPrefix="uc1" TagName="Verificacion" %>
<%@ Register Src="~/sit/reparacionh/CommentsVerify.ascx" TagPrefix="uc1" TagName="CommentsVerify" %>
<%@ Register Src="~/sit/ctrl/warnings.ascx" TagPrefix="uc1" TagName="Warnings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<%: Styles.Render("~/css/reparacion") %>
<%: Scripts.Render("~/js/reparacion") %>
<style type="text/css">
#UO,#<%= UI.ClientID %>,#<%= UReparacion.ClientID %>,#<%= URevision.ClientID %>,#<%= UVIMEI.ClientID %> { display: inline; }
</style>
<%=
@"<!--[if lte IE 8]>
  <style type='text/css'>.sintoma,.reparacion,.repuesto,.falla { width: 250px; }.amc { width: 150px; }</style>
<![endif]-->"
%>
<script type="text/javascript">
    var maxSizeFile=<%= MaxFileSize %>;
    function Obligatorio(repuesto, obligatorio) {
        this.repuesto = repuesto;
        this.obligatorio = obligatorio;
    }
    if (typeof String.prototype.endsWith !== 'function') {
        String.prototype.endsWith = function (suffix) {
            return this.indexOf(suffix, this.length - suffix.length) !== -1;
        };
    }
    if (typeof String.prototype.startsWith != 'function') {
        String.prototype.startsWith = function (str) {
            return this.indexOf(str) === 0;
        };
    }
    function cvFoto_ServerValidate(sender, args) {
        args.IsValid = false;
        var fotos= parseInt($(sender).attr("nf"));
        var inputFoto=$("#<%= FFoto.ClientID %>")[0];
        if (inputFoto.files.length >= fotos) {
            for (var i = 0; i < inputFoto.files.length; i++) {
                if (!inputFoto.files[i].name.startsWith('<%= ViewState["ods"] %>')) // tiene que iniciar con el numero de ods
                    return;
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
    function onValidate_Reparacion(sender, args) {
        args.IsValid = false;
        $(".sintoma").each(function() {
            if ($(this).val() != "") {
                args.IsValid = true;
                return false;
            }
        });
        if (args.IsValid) {
            var $fallas = $(".falla");
            if ($fallas.length > 0) {  // esta visible
                args.IsValid = false;
                $fallas.each(function() {
                    if ($(this).val() != "") {
                        args.IsValid = true;
                        return false;
                    }
                });
            }
        }
    }
    function onValidate_Pendientes(sender, args) {
        args.IsValid = $("#<%= GRepuestos.ClientID %> input:checked").length>0;
    }
    function onValidate_DEstado(sender, args) {
        args.IsValid = $("#<%= TReparacion.ClientID %>").is('[readonly]') || $("#<%= TReparacion.ClientID %>").datetimepicker('getDate') == null || estadoFinal;
    }
    function updateDateTimeValidators() {
        $("#<%= DTVAutorizacion.ClientID %>")[0].minimunValue = getMaximunDateTime(ingreso, $("#<%= TRevision.ClientID %>").val());
        $("#<%= DTVReparacion.ClientID %>")[0].minimunValue = getMaximunDateTime(ingreso, $("#<%= TRevision.ClientID %>").val(), $("#<%= TAutorizacion.ClientID %>").val());
    }
    function updatTotal() {
        var total = 0;
        $("#<%= GR.ClientID %> input:checkbox:checked").each(function() {
            var label = $(this).closest("tr").find(".lv");
            if (label.length == 0) // porque agregan un span con disabled
                label = $(this).closest("tr").find(".lv");
            total += parseInt(label.text().replace("$", "").replace(/\./g, ""));
        });
        $("#<%= LTotal.ClientID %>").text(currencyFormatted(total));
    }

    var count=0;
    function onValidate_Observaciones(sender, args) {
        args.IsValid = count==-1 || count>199;
    }
    
    $(function () {
        setInterval(function() {
            try {
                $("#<%= DTVAutorizacion.ClientID %>")[0].maximunValue = new Date();
                $("#<%= DTVReparacion.ClientID %>")[0].maximunValue = new Date();
                $("#<%= DTVRevision.ClientID %>")[0].maximunValue = new Date();
            } catch (e) {}
        }, 5000);
        try {
            $("#<%= TPropiedades.ClientID %>").val($("#<%= TPropiedades.ClientID %>").val().trim()); // corrige problema con el mono, que agrega un tabulador al renderizado del textobox
        } catch (e) { }
        $(".autogrow")
            .autoGrow();
        $("#<%= TRevision.ClientID %>,#<%= TAutorizacion.ClientID %>").change(updateDateTimeValidators);
        $("#<%= TReparacion.ClientID %>").change(updateDateTimeValidators);
        if(!$("#<%= TReparacion.ClientID %>").is('[readonly]'))
            $("#<%= TReparacion.ClientID %>").datetimepicker({ hour: new Date().getHours(), minute: new Date().getMinutes(), onSelect: updateDateTimeValidators });
        if (!$("#<%= TRevision.ClientID %>,#<%= TAutorizacion.ClientID %>").is('[readonly]'))
            $("#<%= TRevision.ClientID %>,#<%= TAutorizacion.ClientID %>").datepicker({ onSelect: updateDateTimeValidators })
        $("#<%= TODS.ClientID %>").keydown(function(event) {
            if (event.which == 13) {
                $("#<%= BBuscar.ClientID %>").click();
                event.preventDefault();
            }
        });
        $("#<%= BBuscar.ClientID %>").click(function() {
            var ods = $("#<%= TODS.ClientID %>").val();
            if (ods)
                $.goURL("ods=" + ods);
            return false;
        });
        $('img.lazy').lazyload({event : 'loadphotos'});
        var $rf=$("#rf"); 
        if($($rf.attr("href")).length==0) 
            $rf.click(function() { return false; }).attr("href", null).find(".fa").hide();
        else $rf.click(function () {
            $($(this).attr("href")).toggle();
            $(this).find(".fa").toggleClass("fa-chevron-down fa-chevron-up");
            $('img.lazy').trigger('loadphotos');
            return false;
        });
        $("#arei").click(function () {
            $($(this).attr("href")).toggle();
            $(this).find(".fa").toggleClass("fa-chevron-down fa-chevron-up");
            return false;
        });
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

    function addObligatorio(repuesto, sintoma, falla, reparacion) {
        var found = false;
        $(".repuesto").each(function() {
            if ($(this).val() == repuesto) {
                found = true;
                return false;
            }
        });
        if (!found) {
            $(".repuesto").each(function() {
                if ($(this).val() == "") {
                    var $parent=$(this).closest("tr");
                    var $sintoma=$parent.find(".sintoma");
                    if($sintoma.val()=="") {
                        $sintoma.val(sintoma).change();
                        return false;
                    } else if($sintoma.val()==sintoma) {
                        var $falla=$parent.find(".falla");
                        if($falla.length!=0) {
                            if($falla.val()=="") 
                                $falla.val(falla);
                            else if($falla.val()!=falla) 
                                return true;
                        }
                        var $reparacion= $parent.find(".reparacion");
                        if($reparacion.val()=="") {
                            $reparacion.val(reparacion).change();
                            return false;
                        } else if($reparacion.val()==reparacion) {
                            $(this).val(repuesto);
                            return false;
                        }
                    }
                }
            });
        }
    }

    $inicio(function () {
        $("#<%= DEstado.ClientID %>,.sintoma").change(fixValidatorPostBack); // fix para algun validador que falla, ASP y Mono.
        $("#parametro").toggle($("#<%= DParametro.ClientID %>").length == 1);
        $(".nmodelo").toggle($("#<%= UCModelo.ClientID %>_TModelo").length == 1);
        $("#parametroEstadoI").toggle($("#<%= DMotivo.ClientID %>").length == 1);
        $("#tdalcatel").toggle($("#<%= DCF.ClientID %>").length==1);
        $("#<%= BRepuestos.ClientID %>").click(function() {
            addDialog("#<%= PRepuestos.ClientID %>", "#dRepuestos", true);
            $("#<%= BCancelarR.ClientID %>").click(function() {
                $("#dRepuestos").dialog('close');
                return false;
            });
            return false;
        });
        $("#<%=BDevolver.ClientID %>").click(function() {
            addDialog("#<%= PDevolver.ClientID %>", "#dDevolucion", true);
            $("#<%=BCerrar.ClientID %>").click(function() {
                $("#dDevolucion").dialog("close");
                return false;
            });
            return false;
        });
        $("#<%= GR.ClientID %> input:checkbox").change(updatTotal);
        $(".reparacion").change(function() {
            enableValidator($(this).closest("tr").find(".vrsintoma")[0], $(this).val() != "");
            enableValidator($(this).closest("tr").find(".vrfalla")[0], $(this).val() != "");
            /*for (var i in obcr) {
                if (obcr[i].repuesto == $(this).val()) {
                    addObligatorio(obcr[i].obligatorio, false);
                }
            }*/
        });//.change();

        $(".repuesto").change(function() {
            var valor = 0;
            if ($(this).val() != "")
                valor = repuestos[$(this).val()];
            var $parent=$(this).closest("tr");
            $parent.find(".lv").text(currencyFormatted(valor));
            updatTotal();
            enableValidator($parent.find(".vreparacion")[0], $parent.find(".repuesto").val() != "" || ($(this).val() != "" && estadoFinal));
            $parent.find(".vcodigo").enableValidator($parent.find(".repuesto").val() != "");
            for (var i in ob) {
                if (ob[i].repuesto == $(this).val()) {
                    addObligatorio(ob[i].obligatorio, $parent.find(".sintoma").val(), $parent.find(".falla").val(), $parent.find(".reparacion").val());
                }
            }
        }).change();

        /*$("#trDoa").toggle(estadoFinal);
        $("#<%= RD.ClientID%>").enableValidator(estadoFinal);*/

        $("#<%= RDOA.ClientID %>_0,#<%= RDOA.ClientID %>_1").change(function() {
            var checked=$("#<%= RDOA.ClientID %>_1").is(":checked"); // no
            $("#<%= RD2.ClientID %>").enableValidator(checked);
            $("#mdoa,#<%= TDOA.ClientID %>").toggle(checked);
        }).change();
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <uc1:Alerta runat="server" ID="UCAlerta" Visible="false" />
    <uc1:Warnings runat="server" ID="UW" />
    <uc1:Correccion runat="server" ID="UCorreccionTop" Visible="false"></uc1:Correccion>
    <uc1:CommentsVerify runat="server" ID="UCV" />
    <Debug:WatchTime runat="server" ID="DWT" />
    <asp:TextBox runat="server" ID="TCU" CssClass="hide"></asp:TextBox>
    <table class="tabla">
    <tr>
        <td width=1>ODS<asp:RequiredFieldValidator ControlToValidate="TODS" ErrorMessage="Por favor ingrese una ODS." 
	        ID="RODS" runat="server" Display="Dynamic" ValidationGroup="ods">*</asp:RequiredFieldValidator></td>
        <td width=1 style="white-space:nowrap">
            <asp:TextBox runat="server" ID="TODS" CssClass="entero"></asp:TextBox>
            <asp:LinkButton runat="server" ID="BBuscar" CssClass="btn btn-xs btn-default" OnClick="BBuscar_Clicked" ValidationGroup="ods"><i class="fa fa-search"></i></asp:LinkButton>
        </td>
        <td width=1><asp:Label runat="server" ID="LEstadoEnvio" style="position:absolute; margin-top:-0.8em"></asp:Label></td>
        <td colspan="2" align="right">
            <asp:Label runat="server" Font-Bold="true" ID="LModelo"></asp:Label>
            <uc1:Modelo ID="UCForceModelo" runat="server" Visible="false" CssClass="modelo" />
            <asp:CheckBox runat="server" ID="CUpdatePrices" Visible="false" Text="Actualizar precios" />
        </td>
    </tr>
    <asp:PlaceHolder runat="server" ID="PD" Visible="false">
    <tr>
        <td colspan="5">&nbsp;
            <asp:UpdatePanel runat="server" ID="UReparacion" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:CustomValidator ID="CReparacion" runat="server" ControlToValidate="" ErrorMessage="Por favor ingrese por lo menos un síntoma." 
                        ClientValidationFunction="onValidate_Reparacion" OnServerValidate="OnValidate_Reparacion"
                        Display="Dynamic" SetFocusOnError="true">*</asp:CustomValidator>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="DEstado" />
                </Triggers>
            </asp:UpdatePanel>
            <asp:HiddenField runat="server" ID="HMarca" /><asp:HiddenField runat="server" ID="HModelo" /></td>
    </tr>
    <tr>
        <td colspan="5">
            <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UP">
                <ContentTemplate>
                    <asp:GridView ID="GR" runat="server" AutoGenerateColumns="False" EmptyDataText="No se encontró reparación" DataKeyNames="Id" 
                        Width="100%" OnRowDeleting="GR_RowDeleting">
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
                            <asp:TemplateField HeaderText="Aut">
                                <ItemTemplate>
                                    <asp:CheckBox runat="server" ID="CA" Checked='<%# Eval("Autoriza") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Síntoma" ItemStyle-Wrap="false">
                                <ItemTemplate>
                                    <asp:DropDownList ID="DS" runat="server" DataSourceID="" sd="SSintoma" CssClass="sintoma" AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="DS_SelectedIndexChanged"
                                        DataTextField="nombre" DataValueField="id">
                                        <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                                    </asp:DropDownList><asp:RequiredFieldValidator ControlToValidate="DS" ErrorMessage="Por favor seleccione un síntoma." Enabled="false"
	                                        ID="RSintoma" CssClass="vrsintoma" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                    <asp:SqlDataSource ID="SSintoma" runat="server" 
                                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                        SelectCommand="SELECT id,CONCAT(nombre, ' - ', descripcion) AS nombre FROM shared WHERE nReservado=7 AND szReservado=@marca ORDER BY nombre">
                                        <SelectParameters>
                                            <asp:ControlParameter ControlID="HMarca" PropertyName="Value" Name="marca" />
                                        </SelectParameters>
                                    </asp:SqlDataSource>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Falla" ItemStyle-Wrap="false">
                                <ItemTemplate>
                                    <asp:DropDownList ID="DF" runat="server" DataSourceID="" sd="SFalla" CssClass="falla"
                                        DataTextField="nombre" DataValueField="id">
                                        <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                                    </asp:DropDownList><asp:RequiredFieldValidator ControlToValidate="DF" ErrorMessage="Por favor seleccione una falla." Enabled="false"
	                                        ID="RF" CssClass="vrfalla" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                    <asp:SqlDataSource ID="SFalla" runat="server" 
                                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                        SelectCommand="(SELECT '' AS id,'(Ninguno)' AS nombre) UNION (SELECT shared.id,CONCAT(shared.nombre, ' - ', shared.descripcion) AS nombre FROM shared AS sintoma
                                                    LEFT JOIN shared ON (shared.nReservado=39 AND shared.parametro1=@marca AND FIND_IN_SET(shared.id, sintoma.szParametro2)!=0)
                                                    WHERE 
                                                    (@matriz=0 OR sintoma.id=@sintoma)
                                                    AND shared.id IS NOT NULL) ORDER BY nombre">
                                        <SelectParameters>
                                            <asp:ControlParameter ControlID="HMarca" PropertyName="Value" Name="marca" />
                                            <asp:ControlParameter ControlID="DS" PropertyName="SelectedValue" Name="sintoma" DefaultValue="-7" />
                                            <asp:ControlParameter ControlID="CM" PropertyName="Checked" Name="matriz" />
                                        </SelectParameters>
                                    </asp:SqlDataSource>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Reparación" ItemStyle-Wrap="false">
                                <ItemTemplate>
                                    <asp:DropDownList ID="DR" runat="server" DataSourceID="" sd="SReparacion" CssClass="reparacion"
                                        DataTextField="nombre" DataValueField="id" OnSelectedIndexChanged="DR_SelectedIndexChanged" AutoPostBack="true">
                                        <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                                    </asp:DropDownList><asp:RequiredFieldValidator ControlToValidate="DR" ErrorMessage="Por favor seleccione una reparación." ID="RR" CssClass="vreparacion" Enabled="false"
	                                    runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                    <asp:SqlDataSource ID="SReparacion" runat="server" 
                                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                        SelectCommand="(SELECT '' AS id,'(Ninguno)' AS nombre) UNION (SELECT shared.id,IFNULL(CONCAT(shared.nombre, ' - ',SUBSTRING_INDEX(shared.descripcion,'?', 1)),'') AS nombre 
                                                        FROM shared AS sintoma
                                                        LEFT JOIN shared ON (shared.nReservado=8 AND shared.szReservado=@marca AND FIND_IN_SET(shared.id, sintoma.szParametro1)!=0)
                                                        WHERE 
                                                        (@matriz=0 OR sintoma.id=@sintoma)
                                                        AND shared.id IS NOT NULL) ORDER BY nombre">
                                        <SelectParameters>
                                            <asp:ControlParameter ControlID="HMarca" PropertyName="Value" Name="marca" />
                                            <asp:ControlParameter ControlID="DS" PropertyName="SelectedValue" Name="sintoma" DefaultValue="-7" />
                                            <asp:ControlParameter ControlID="CM" PropertyName="Checked" Name="matriz" />
                                        </SelectParameters>
                                    </asp:SqlDataSource>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Número parte">
                                <ItemTemplate>
                                    <asp:UpdatePanel runat="server" ID="U" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="DI" runat="server" DataSourceID="" sd="SRepuesto" CssClass="repuesto" AppendDataBoundItems="true" 
                                                DataTextField="nombre" DataValueField="id">
                                                <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:SqlDataSource ID="SRepuesto" runat="server" 
                                                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                                SelectCommand="SELECT id,CONCAT(nombre, ' - ', descripcion) AS nombre
                                                                FROM items 
                                                                WHERE 
                                                                @reparacion!=-7 
                                                                AND (costo IS NULL OR costo!=1) 
                                                                AND nReservado=@marca 
                                                                AND FIND_IN_SET(@modelo,szReservado)!=0
                                                                AND (@reparacionc='0' OR FIND_IN_SET(id,@reparacionc)!=0)
                                                                ORDER BY nombre">
                                                <SelectParameters>
                                                    <asp:ControlParameter ControlID="HMarca" PropertyName="Value" Name="marca" />
                                                    <asp:ControlParameter ControlID="HModelo" PropertyName="Value" Name="modelo" />
                                                    <asp:ControlParameter ControlID="DR" PropertyName="SelectedValue" Name="reparacion" DefaultValue="-7" />
                                                    <asp:Parameter Name="reparacionc" />
                                                </SelectParameters>
                                            </asp:SqlDataSource>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="DR" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Código Repuesto" ItemStyle-CssClass="nw">
                                <ItemTemplate>
                                    <asp:TextBox runat="server" ID="TC"></asp:TextBox>
                                    <asp:RequiredFieldValidator ControlToValidate="TC" ErrorMessage="Por favor ingrese el código del repuesto." ID="RC" CssClass="vcodigo" Enabled="false"
	                                    runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Valor" HeaderText="Valor" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="100%" ItemStyle-CssClass="lv" DataFormatString="{0:C0}" />
                        </Columns>
                    </asp:GridView>
                </ContentTemplate>
            </asp:UpdatePanel>
        </td>
    </tr>
    <tr>
        <td colspan="5" align="right">Total: <asp:Label runat="server" ID="LTotal"></asp:Label></td>
    </tr>
    <tr>
        <td>Revisión
        <asp:UpdatePanel runat="server" ID="URevision" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:RequiredFieldValidator ControlToValidate="TRevision" ErrorMessage="Por favor ingrese una fecha de revisión." ID="RRevision" 
	                    runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="DEstado" />
                </Triggers>
            </asp:UpdatePanel><sdg:DateTimeValidator runat="server" ID="DTVRevision" ControlToValidate="TRevision" ErrorMessage="Por favor ingrese una fecha valida." 
                    Display="Dynamic" SetFocusOnError="true">*</sdg:DateTimeValidator></td>
        <td>Autorización<sdg:DateTimeValidator runat="server" ID="DTVAutorizacion" ControlToValidate="TAutorizacion" ErrorMessage="Por favor ingrese una fecha valida." 
                    Display="Dynamic" SetFocusOnError="true">*</sdg:DateTimeValidator></td>
        <td>Técnico<asp:RequiredFieldValidator ControlToValidate="DTecnico" ErrorMessage="Por favor seleccione un técnico." ID="RTecnico" 
	runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
	<asp:RequiredFieldValidator ControlToValidate="DTecnico" ErrorMessage="Por favor seleccione un técnico valido." ID="RTecnicoValido" 
	    runat="server" Display="Dynamic" SetFocusOnError="true" InitialValue="">*</asp:RequiredFieldValidator>
	</td>
        <td>Reparación<asp:RequiredFieldValidator ControlToValidate="TReparacion" ErrorMessage="Por favor ingrese una fecha de reparación." ID="RReparacion" 
	runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><sdg:DateTimeValidator runat="server" ID="DTVReparacion" ControlToValidate="TReparacion" ErrorMessage="Por favor ingrese una fecha valida." 
                    Display="Dynamic" SetFocusOnError="true">*</sdg:DateTimeValidator></td>
        <td><asp:Label runat="server" ID="LTicket" Text="Ticket Samsung"></asp:Label></td>
    </tr>
    <tr>
        <td><asp:TextBox runat="server" ID="TRevision" CssClass="fecha"></asp:TextBox></td>
        <td><asp:TextBox runat="server" ID="TAutorizacion" CssClass="fecha"></asp:TextBox></td>
        <td><uc1:Tecnico runat="server" ID="UCTecnico" Visible="false" />
        <asp:DropDownList ID="DTecnico" runat="server" DataSourceID="STecnico" CssClass="amc" AppendDataBoundItems="true"
                    DataTextField="nombre" DataValueField="id">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="STecnico" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="(SELECT id,CONCAT(RIGHT(documento,4),' - ',nombre) AS nombre 
                                        FROM usuarios 
                                        WHERE (@usuario=0 OR @usuario=id) AND grupo IN (2,3,4229,4231) AND estado IS NULL
                                    ) UNION (SELECT id,CONCAT(RIGHT(documento,4),' - ',nombre) FROM usuarios WHERE @usuario=0 AND id=16602) -- agregamos al fabricante
                                    ORDER BY nombre;">
                                    <SelectParameters>
                                        <asp:Parameter Name="usuario" />
                                    </SelectParameters>
                </asp:SqlDataSource></td>
        <td><asp:TextBox runat="server" ID="TReparacion" CssClass="fechahora"></asp:TextBox></td>
        <td><asp:TextBox runat="server" ID="TTicket"></asp:TextBox></td>
    </tr>
    <asp:PlaceHolder runat="server" ID="PEstadoI" Visible="false">
    <tr>
        <td colspan="5" class="tdHeader"><div>Estado intermedio</div></td>
    </tr>
    <asp:PlaceHolder runat="server" ID="PEstadoIHistorial" Visible="false">
    <tr class="altrow">
        <td colspan="5" class="tdr tdl">
            <asp:GridView ID="GEI" runat="server" AutoGenerateColumns="False" DataSourceID="SEI" EmptyDataText="No se encontraron estados" DataKeyNames="id" Width="100%" OnRowDeleting="GEI_RowDeleting">
                <RowStyle CssClass="GridRow" Font-Size="9px"></RowStyle>
                <FooterStyle CssClass="GridFooter"></FooterStyle>
                <PagerStyle CssClass="GridPager"></PagerStyle>
                <SelectedRowStyle CssClass="GridSelRow" Font-Size="9px"></SelectedRowStyle>
                <HeaderStyle CssClass="GridHeader" Font-Size="9px"></HeaderStyle>
                <AlternatingRowStyle CssClass="GridAltRow" Font-Size="9px"></AlternatingRowStyle>
                <Columns>
                    <asp:TemplateField ItemStyle-CssClass="px">
	                    <ItemTemplate><asp:LinkButton runat="server" ID="D" CssClass="btn btn-danger btn-xs" CausesValidation="False" CommandName="Delete" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton></ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="fecha" HeaderText="Fecha" SortExpression="fecha" ItemStyle-HorizontalAlign="Right" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="estado" HeaderText="Estado" SortExpression="estado" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="parametro" HeaderText="Parametro" SortExpression="parametro" ItemStyle-CssClass="td200ww w50" />
                    <asp:BoundField DataField="digitador" HeaderText="Digitador" SortExpression="digitador" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="motivo" HeaderText="Motivo" SortExpression="motivo" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="observaciones" HeaderText="Obseravaciones" SortExpression="observaciones" ItemStyle-CssClass="w50" />
                </Columns>
            </asp:GridView>
            <asp:SqlDataSource ID="SEI" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT 
                        estado_ods.id,estado.nombre AS estado
                        ,estado_ods.parametro,estado_ods.fecha
                        ,usuarios.nombre AS digitador,motivo.nombre AS motivo
                        ,estado_ods.observaciones 
                        FROM estado_ods
                        LEFT JOIN usuarios ON (usuarios.id=estado_ods.digitador)
                        LEFT JOIN shared AS estado ON (estado.id=estado_ods.estado)
                        LEFT JOIN shared AS motivo ON (motivo.id=estado_ods.motivo)
                        WHERE estado_ods.ods=@ods
                        ORDER BY id;">
                <SelectParameters>
                    <asp:ControlParameter Name="ods" ControlID="TODS" PropertyName="Text" />
                </SelectParameters>
            </asp:SqlDataSource>
        </td>
    </tr>
    </asp:PlaceHolder>
    <asp:PlaceHolder runat="server" ID="PEstadoIAntiguo" Visible="false">
    <tr>
        <td class="tdl va"><asp:Label runat="server" ID="LEstadoI"></asp:Label></td>
        <td class="tdr td200ww" colspan="4"><asp:Literal runat="server" ID="LPropiedades"></asp:Literal></td>
    </tr>
    <tr class="altrow">
        <td colspan="5" class="tdl tdr tdb"><asp:Label runat="server" ID="LDigitadoPor"></asp:Label></td>
    </tr>
    </asp:PlaceHolder>
    </asp:PlaceHolder>
    <tr>
        <td colspan="5" class="tdHeader"><div>Estado<asp:CustomValidator ID="CVEstado" runat="server" ControlToValidate="DEstado" ErrorMessage="Por favor seleccione un estado final." 
                    ClientValidationFunction="onValidate_DEstado" OnServerValidate="OnValidate_DEstado"
                    Display="Dynamic" SetFocusOnError="true">*</asp:CustomValidator><asp:RequiredFieldValidator ControlToValidate="DEstado" ErrorMessage="Por favor seleccione un estado." ID="REstado" 
	                            runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><asp:UpdatePanel runat="server" ID="UVIMEI" UpdateMode="Conditional">
            <ContentTemplate><asp:RegularExpressionValidator 
                                ID="RFormatoPropiedades" ControlToValidate="TPropiedades" ErrorMessage="Por favor ingrese un valor valido." Display="Dynamic" SetFocusOnError="true" 
                                ValidationExpression="^ $" runat="server" >*</asp:RegularExpressionValidator><asp:RequiredFieldValidator ControlToValidate="TPropiedades" ErrorMessage="Por favor ingrese una propiedad." 
                                        ID="RPropiedades" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><asp:CustomValidator ID="CIMEI" runat="server" ControlToValidate="TPropiedades" ErrorMessage="Por favor ingrese un IMEI valido." 
                                        ClientValidationFunction="onValidate_IMEI" OnServerValidate="OnValidate_IMEI"
                    Display="Dynamic" SetFocusOnError="true">*</asp:CustomValidator>
                <asp:RequiredFieldValidator ControlToValidate="DMotivo" ErrorMessage="Por favor seleccione un motivo." ID="RMotivo" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                <asp:RequiredFieldValidator ControlToValidate="TObsEstadoI" ErrorMessage="Por favor ingrese unas observaciones." ID="RObsMotivo" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                <asp:RequiredFieldValidator ControlToValidate="DCF" ErrorMessage="Por favor seleccione un código de falla de Alcatel." ID="R1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="DEstado" />
            </Triggers>
        </asp:UpdatePanel>
        <asp:Label runat="server" ID="LDOA" CssClass="doa"></asp:Label></div>
        </td>
    </tr>
    <asp:PlaceHolder runat="server" ID="PEntregados" Visible="false">
    <tr>
        <td class="tdl va">Repuestos entregados</td>
        <td colspan="4" class="tdr td200ww"><asp:Label runat="server" CssClass="lentregados" ID="LEntregados"></asp:Label><asp:Button runat="server" ID="BDevolver" Text="Devolver" style="float:right;" CausesValidation="false" />

                    <asp:Panel runat="server" ID="PDevolver" Visible="false">
                        <div id="dDevolucion" title="Devolución" class="hidet">
                            <div style="overflow: scroll; max-height: 400px; max-width: 650px;">
                            <table>
                                <tr>
                                    <td>
                                        <asp:GridView ID="GDevolucion" runat="server" AutoGenerateColumns="False" DataSourceID="SDevolucion" DataKeyNames="repuesto,entregadopor"
                                                EmptyDataText="No se encontraron repuestos" ShowHeader="true">
                                            <RowStyle CssClass="GridRow"></RowStyle>
                                            <FooterStyle CssClass="GridFooter"></FooterStyle>
                                            <PagerStyle CssClass="GridPager"></PagerStyle>
                                            <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                            <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                            <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                            <Columns>
                                                <asp:TemplateField HeaderText="Repuesto" ItemStyle-Wrap="false">
                                                    <ItemTemplate>
                                                        <asp:CheckBox runat="server" ID="CR" Enabled='<%# Eval("enabled").ToString()=="1" %>' Text='<%# Eval("nombre") %>' Checked="false" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Entrega" DataField="entrega" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                            </div>
                            <div style="text-align: right;">
                                <asp:Button runat="server" ID="BCerrar" CausesValidation="false" Text="Cerrar"  />
                            </div>
                            <asp:SqlDataSource ID="SDevolucion" runat="server" 
                                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                SelectCommand="SELECT solicitud_items.repuesto,CONCAT(items.nombre, ' - ', items.descripcion) AS nombre,solicitud_items.entrega
                                        ,solicitud_items.entregadopor,IF(@cacuser=0 OR @cacuser=usuarios.descripcion, 1, 0) AS enabled
                                        FROM solicitud_items 
                                        LEFT JOIN items ON (items.id=solicitud_items.repuesto)
                                        LEFT JOIN usuarios ON (usuarios.id=solicitud_items.entregadopor)
                                        WHERE ods=@ods
                                        AND removido='0000-00-00 00:00:00'
                                        AND entrega IS NOT NULL
                                        AND devuelto IS NULL
                                        AND solicitud_devolucion IS NULL
                                        ">
                                <SelectParameters>
                                    <asp:ControlParameter ControlID="TODS" PropertyName="Text" Name="ods" />
                                    <asp:Parameter Name="cacuser" DefaultValue="-1" />
                                </SelectParameters>
                            </asp:SqlDataSource>
                        </div>
                    </asp:Panel>


        </td>
    </tr>
    </asp:PlaceHolder>
    <tr>
        <td class="tdl" valign="top" style="padding-top: 3px;"><asp:DropDownList ID="DEstado" runat="server" DataSourceID="SEstado" CssClass="amc" AutoPostBack="true" AppendDataBoundItems="true"
                    DataTextField="nombre" DataValueField="id" onselectedindexchanged="DEstado_SelectedIndexChanged">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SEstado" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT nombre,id FROM shared WHERE (nReservado=14 OR nReservado=25) 
                            AND (szReservado NOT LIKE -1 OR szReservado IS NULL) 
                            AND (@fabricante=1 OR nombre!='Escalado al fabricante')
                            AND (@fabricante=1 OR nReservado=14 OR szReservado IS NULL OR FIND_IN_SET(@modelo, szReservado)!=0)
                            AND (@fabricante=1 OR parametro3&@cingreso)
                            ORDER BY nombre">
                            <SelectParameters>
                                <asp:Parameter Name="fabricante" DefaultValue="0" />
                                <asp:Parameter Name="cingreso" DefaultValue="0" />
                                <asp:ControlParameter Name="modelo" ControlID="HModelo" PropertyName="Value" />
                            </SelectParameters>
                </asp:SqlDataSource></td>
        <td class="tdr" colspan="4" valign="top">
            <asp:UpdatePanel runat="server" ID="UPropiedades" UpdateMode="Conditional">
                <ContentTemplate>
                    <table width="100%" cellpadding=1 cellspacing=1>
                        <tr>
                            <td class="td200ww">
                                <asp:TextBox runat="server" ID="TPropiedades" Width="99%" TextMode="MultiLine" Rows="1" CssClass="autogrow"></asp:TextBox>
                                <asp:Label runat="server" ID="LTotalP" Visible="false" CssClass="ltotal"></asp:Label>
                                <asp:Literal runat="server" ID="LRepuestos" Visible="false"></asp:Literal>
                            </td>
                            <td width=1><asp:Button runat="server" ID="BRepuestos" Text="..." CausesValidation="false" Visible="false" /></td>
                        </tr>
                    </table>
                    <asp:Panel runat="server" ID="PRepuestos" Visible="false">
                        <div id="dRepuestos" title="Repuestos" class="hidet">
                            <div style="overflow: scroll; max-height: 400px; max-width: 600px;">
                            <table>
                                <tr>
                                    <td>
                                        <asp:GridView ID="GRepuestos" runat="server" AutoGenerateColumns="False" DataSourceID="SRepuestos" DataKeyNames="id,referencia"
                                                EmptyDataText="No se encontraron repuestos" ShowHeader="false" OnRowDataBound="GRepuestos_RowDataBound">
                                            <RowStyle CssClass="GridRow"></RowStyle>
                                            <FooterStyle CssClass="GridFooter"></FooterStyle>
                                            <PagerStyle CssClass="GridPager"></PagerStyle>
                                            <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                            <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                            <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                            <Columns>
                                                <asp:TemplateField HeaderText="Repuesto" ItemStyle-Wrap="false">
                                                    <ItemTemplate>
                                                        <asp:CheckBox CssClass="cr" runat="server" ID="CR" Text='<%# Eval("nombre") %>' Checked="false" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="D" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate><%# GetRepuestosDisponibles(Eval("id")) %></ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                                <tr>
                                    <td><asp:CustomValidator ID="CVPendientes" runat="server" ErrorMessage="Por favor seleccione por lo menos un repuesto." 
                                        ClientValidationFunction="onValidate_Pendientes" OnServerValidate="OnValidate_Pendientes" ValidationGroup="pendientes"
                                        Display="Dynamic" SetFocusOnError="true"></asp:CustomValidator></td>
                                </tr>
                            </table>
                            </div>
                            <div style="text-align: right; max-width: 600px;">
                                <asp:Button runat="server" ID="BAgregar" Text="Agregar" ValidationGroup="pendientes" OnClick="BAgregar_OnClicked" />
                                <asp:Button runat="server" ID="BCancelarR" Text="Cancelar" CausesValidation="false" />
                            </div>
                            <asp:SqlDataSource ID="SRepuestos" runat="server" 
                                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                SelectCommand="SELECT id,CONCAT(nombre, ' - ', descripcion) AS nombre 
                                                ,nombre AS referencia
                                                FROM items 
                                                WHERE (costo IS NULL OR costo!=1) 
                                                AND nReservado=@marca 
                                                AND FIND_IN_SET(@modelo,szReservado)!=0
                                                ORDER BY nombre">
                                <SelectParameters>
                                    <asp:ControlParameter ControlID="HMarca" PropertyName="Value" Name="marca" />
                                    <asp:ControlParameter ControlID="HModelo" PropertyName="Value" Name="modelo" />
                                </SelectParameters>
                            </asp:SqlDataSource>
                        </div>
                    </asp:Panel>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="DEstado" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
    </tr>
    <tr class="hidet altrow" id="parametro">
        <td class="tdl">
        <asp:UpdatePanel runat="server" ID="ULP" UpdateMode="Conditional">
                <ContentTemplate><asp:Label runat="server" Text="Parámetro" ID="LParametro"></asp:Label><asp:RequiredFieldValidator ControlToValidate="DParametro" ErrorMessage="Por favor seleccione un parámetro." ID="RParametro" 
	runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></ContentTemplate>
                <Triggers><asp:AsyncPostBackTrigger ControlID="DEstado" /></Triggers>
        </asp:UpdatePanel>
        </td>
        <td>
            <asp:UpdatePanel runat="server" ID="UParametro" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:DropDownList ID="DParametro" runat="server" DataSourceID="SParametro" CssClass="amc" 
                        DataTextField="nombre" DataValueField="id">
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SParametro" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        SelectCommand="(SELECT '' AS id,'(Ninguno)' AS nombre) UNION (SELECT CAST(id AS CHAR), nombre FROM shared WHERE nReservado=@nReservado AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre)">
                        <SelectParameters>
                            <asp:Parameter Name="nReservado" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="DEstado" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
        <td><span class="nmodelo">Nuevo modelo</span><asp:RequiredFieldValidator ControlToValidate="UCModelo$TModeloID" ErrorMessage="Por favor ingrese un nuevo modelo." ID="RModelo" 
	            runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td>
            <asp:UpdatePanel runat="server" ID="UModelo" UpdateMode="Conditional">
                <ContentTemplate>
                    <uc1:Modelo ID="UCModelo" runat="server" CssClass="modelo" />
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="DEstado" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
        <td class="tdr"></td>
    </tr>
    <asp:PlaceHolder runat="server" ID="PAlcatel" Visible="false">
    <tr class="hidet" id="tdalcatel">
        <td class="tdl">Alcatel Código de falla</td>
        <td>
            <asp:UpdatePanel runat="server" ID="UPAF" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:DropDownList ID="DCF" ClientIDMode="Static" runat="server" DataSourceID="SCF" CssClass="anchomaxcombo" 
                        DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                        <asp:ListItem Text="(Seleccione)" Value=""></asp:ListItem>
                        <asp:ListItem Text="(Ninguno)" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SCF" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=68 AND szReservado IS NULL ORDER BY nombre">
                    </asp:SqlDataSource>
                </ContentTemplate>
                <Triggers><asp:AsyncPostBackTrigger ControlID="DEstado" /></Triggers>
            </asp:UpdatePanel>
        </td>
        <td colspan="4" class="tdr"></td>
    </tr>
    </asp:PlaceHolder>
    <tr class="hidet altrow" id="parametroEstadoI">
        <td class="tdl"">
            <asp:UpdatePanel runat="server" ID="UPEI" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:DropDownList ID="DMotivo" runat="server" DataSourceID="SMotivo" CssClass="amc" Width="100%"
                        DataTextField="nombre" DataValueField="id">
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SMotivo" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        SelectCommand="(SELECT '' AS id,'(Ninguno)' AS nombre) UNION (SELECT CAST(id AS CHAR), nombre FROM shared WHERE nReservado=42 AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre)">
                    </asp:SqlDataSource>
                </ContentTemplate>
                <Triggers><asp:AsyncPostBackTrigger ControlID="DEstado" /></Triggers>
            </asp:UpdatePanel>
        </td>
        <td colspan="4" class="tdr"">
            <asp:TextBox runat="server" ID="TObsEstadoI" Width="99%"></asp:TextBox>
        </td>
    </tr>
    <asp:PlaceHolder runat="server" ID="PIMEI" Visible="false">
    <tr>
        <td class="tdl">Cambios en reparación</td>
        <td class="tdr" colspan="5"><asp:Repeater runat="server" ID="RIMEI" DataSourceID="SIMEI">
                            <ItemTemplate>&nbsp;<span title="<%# Eval("fecha") %>"><%# Eval("imei") %></span>&nbsp;</ItemTemplate>
                        </asp:Repeater>
            <asp:SqlDataSource ID="SIMEI" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT imei,fecha FROM reparacion_imei WHERE ods=@ods ORDER BY fecha">
                <SelectParameters>
                    <asp:ControlParameter Name="ods" ControlID="TODS" PropertyName="Text" />
                </SelectParameters>
            </asp:SqlDataSource>
        </td>
    </tr>
    </asp:PlaceHolder>
    <asp:PlaceHolder runat="server" ID="PDOA" Visible="false">
    <tr id="trDoa">
        <td class="tdl">Aplica DOA<asp:RequiredFieldValidator ControlToValidate="RDOA" ErrorMessage="Por favor seleccione un resultado de DOA." 
	            ID="RD" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td><asp:RadioButtonList runat="server" ID="RDOA" RepeatColumns="2">
            <asp:ListItem Text="Si" Value="1"></asp:ListItem>
            <asp:ListItem Text="No" Value="0"></asp:ListItem>
            </asp:RadioButtonList></td>
        <td><span id="mdoa">Motivo</span><asp:RequiredFieldValidator ControlToValidate="TDOA" ErrorMessage="Por favor ingrese un motivo para DOA." 
	        ID="RD2" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td class="tdr" colspan="3"><asp:TextBox runat="server" ID="TDOA" Width="100%"></asp:TextBox></td>
    </tr>
    </asp:PlaceHolder>
    <tr>
        <td colspan="5" class="tdHeader">
            <div>
            <a data-toggle="collapse" id="rf" class="rfa" href="#collapse1"><i class="fa fa-file-image-o"></i> Registro fotográfico <asp:Label runat="server" ID="LF"></asp:Label>
                <span class="pull-right">
                    <i class="fa fa-chevron-down"></i>
                </span>
            </a></div>
        </td>
    </tr>
    <tr>
        <td colspan="5" class="tdr tdl">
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
                    <asp:UpdatePanel runat="server" ID="UF" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:Repeater runat="server" ID="RFotos">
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
    <asp:PlaceHolder runat="server" ID="PSubirImagenes">
    <tr>
        <td class="tdl">Archivo
            <asp:UpdatePanel runat="server" ID="UI" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:RequiredFieldValidator ControlToValidate="FFoto" ErrorMessage="Por favor seleccione un archivo." ID="RFoto" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                    <asp:CustomValidator runat="server" ID="CVFoto" ErrorMessage="Por favor seleccione por lo menos 2 archivos." 
                        ClientValidationFunction="cvFoto_ServerValidate" OnServerValidate="CVFoto_ServerValidate"
                        Display="Dynamic" SetFocusOnError="true" ControlToValidate="FFoto">*</asp:CustomValidator>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="DEstado" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
        <td colspan="4" class="tdr nowrap">
            <asp:FileUpload runat="server" ID="FFoto" AllowMultiple="true" />
        </td>
    </tr>
    </asp:PlaceHolder>
    <tr>
        <td colspan="5" class="tdHeader"><div>Observaciones</div></td>
    </tr>
    <tr>
        <td colspan="5" class="tdl tdr tdb">
            <table width="100%">
                <tr>
                    <td valign="top">Consolidadas usuario</td>
                    <td style="max-width:500px"><asp:Label runat="server" ID="LConsolidadasUsuario"></asp:Label></td>
                </tr>
                <tr class="altrow">
                    <td valign="top" width=1 class="nowrap">Consolidadas centro de servicio</td>
                    <td style="max-width:500px"><asp:Label runat="server" ID="LConsolidadasCentro"></asp:Label></td>
                </tr>
                <tr>
                    <td valign="top">Usuario
                        <span id="ous" style="float:right; margin-top: 3px;"><i class="fa"></i><span></span></span>
                        <asp:UpdatePanel runat="server" ID="UO" UpdateMode="Conditional" ClientIDMode="Static">
                            <ContentTemplate>
                                <asp:CustomValidator ID="CVU" runat="server" ControlToValidate="TUsuario" ErrorMessage="Por favor ingrese unas observaciones validas mayor a 200 carácteres." 
                                    ClientValidationFunction="onValidate_Observaciones" OnServerValidate="OnValidate_Observaciones"
                                    Display="Dynamic" SetFocusOnError="true">*</asp:CustomValidator>
                                <asp:RequiredFieldValidator ControlToValidate="TUsuario" ErrorMessage="Por favor ingrese unas observaciones" 
                                    ID="RU" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="EU" ControlToValidate="TUsuario" ErrorMessage="Por favor ingrese unas observaciones mayor a 200 carácteres" Display="Dynamic" SetFocusOnError="true" 
                                    ValidationExpression=".{200,}" runat="server" >*</asp:RegularExpressionValidator>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="DEstado" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                    <td><asp:TextBox runat="server" ID="TUsuario" TextMode="MultiLine" Rows="1" Width="100%" CssClass="autogrow"></asp:TextBox></td>
                </tr>
                <tr class="altrow">
                    <td valign="top">Centro de servicio</td>
                    <td><asp:TextBox runat="server" ID="TCentro" TextMode="MultiLine" Rows="1" Width="100%" CssClass="autogrow"></asp:TextBox></td>
                </tr>
                <asp:PlaceHolder runat="server" ID="PR" Visible="false">
                <tr>
                    <td>Reclamaciones</td>
                    <td>
                        <table width="100%">
                            <tr>
                                <td width="100%"><asp:TextBox runat="server" ID="TReclamacion" TextMode="MultiLine" Rows="1" Width="100%" CssClass="autogrow"></asp:TextBox></td>
                                <td style="vertical-align: top;"><asp:Button runat="server" ID="BReclamacion" Text="Actualizar" CausesValidation="false" OnClick="BReclamacion_Click" /></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                </asp:PlaceHolder>
            </table>
        </td>
    </tr>
    <tr>
        <td colspan="5">
            <asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label>
            <asp:ValidationSummary runat="server" />
        </td>
    </tr>
    <tr>
        <td colspan="3">
            <uc1:NuevaCorreccion runat="server" ID="UCNuevaCorreccion" Seccion="2" Visible="false" />
            <asp:CheckBox runat="server" Text="Usar matriz de sintomas" Visible="false" ID="CM" AutoPostBack="true" Checked="true" OnCheckedChanged="CM_CheckedChanged" /><br />
            <asp:CheckBox runat="server" Text="Máximo dos repuestos" Visible="false" ID="C2R" Checked="true" />
        </td>
        <td style="vertical-align: top;">
            <asp:PlaceHolder runat="server" ID="PH" Visible="false">
            Integración Acción <asp:DropDownList runat="server" ID="DAccion">
                        <asp:ListItem Text="Actualizar" Value="0"></asp:ListItem>
                        <asp:ListItem Text="Nuevo" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Ninguna" Value="2"></asp:ListItem>
                   </asp:DropDownList>
            </asp:PlaceHolder>
            <asp:UpdatePanel runat="server" ID="ULV" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:LinkButton runat="server" ID="LVerifacion" Text="Verificación" Visible="false" OnClientClick="return showVerificationDialog();"></asp:LinkButton>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="DEstado" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
        <td align="right">
            <asp:Button runat="server" ID="BAceptar" CssClass="corregir" 
                Text="Aceptar" onclick="BAceptar_Click" />&nbsp;<asp:Button runat="server" 
                ID="BCancelar" Text="Cancelar" CausesValidation="false" 
                onclick="BCancelar_Click" />
        </td>
    </tr>
    </asp:PlaceHolder>
</table>
<uc1:correcciones runat="server" ID="UCCorreccion" Visible="false" />
<asp:UpdatePanel runat="server" ID="UV" UpdateMode="Conditional">
    <ContentTemplate>
        <uc1:Verificacion runat="server" ID="UCVerificacion" />
    </ContentTemplate>
    <Triggers>
        <asp:AsyncPostBackTrigger ControlID="DEstado" />
    </Triggers>
</asp:UpdatePanel>
</asp:Content>