<%@ Page Title="Reparación" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="reparacion.aspx.cs" Inherits="sit_reparacion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script type="text/javascript" src="<%= ResolveUrl("~/js/jquery.autogrowtextarea.min.js") %>"></script>
<script type="text/javascript" src="<%= ResolveUrl("~/js/jquery.inputmask.bundle.min.js") %>"></script>
<style type="text/css">
.tabla 
{
    border-collapse: collapse;
}
.tabla td 
{
    padding: 1px;
}
#<%= UVIMEI.ClientID %> { display: inline; }
</style>
<script type="text/javascript">
    function currencyFormatted(amount) {
        var i = parseFloat(amount);
        if (isNaN(i)) { i = 0.00; }
        var minus = '';
        if (i < 0) { minus = '-'; }
        i = Math.abs(i);
        i = parseInt((i + .005) * 100);
        i = i / 100;
        s = new String(i);
        if (s.indexOf('.') < 0) { s += '.00'; }
        if (s.indexOf('.') == (s.length - 2)) { s += '0'; }
        s = minus + s;
        return '$' + commaFormatted(s);
    }

    function commaFormatted(amount) {

        var delimiter = "."; // replace comma if desired
        var a = amount.split('.', 2)
        var d = a[1];
        var i = parseInt(a[0]);
        if (isNaN(i)) { return ''; }
        var minus = '';
        if (i < 0) { minus = '-'; }
        i = Math.abs(i);
        var n = new String(i);
        var a = [];
        while (n.length > 3) {
            var nn = n.substr(n.length - 3);
            a.unshift(nn);
            n = n.substr(0, n.length - 3);
        }
        if (n.length > 0) { a.unshift(n); }
        n = a.join(delimiter);
        if (d.length < 1) { amount = n; }
        else { amount = n /*+ '.' + d*/; }
        amount = minus + amount;
        return amount;
    }
    function getMaximunDateTime() {
        var maximo = getDateTime(arguments[0]);
        var index = 0;
        for (var i = 0; i < arguments.length; i++) {
            try {
                var temp=getDateTime(arguments[i]);
                if (maximo < temp) {
                    index = i;
                    maximo = temp;
                }
            } catch (e) {}
        }
        return arguments[index];
    }
    function onValidate_IMEI(sender, args) {
        args.IsValid = true;
        var pos = args.Value.indexOf("IMEI:");
        if (pos != -1)
            args.IsValid = luhnChk(args.Value.substring(pos+5).trim().substring(0, 15));
    }
    function onValidate_Reparacion(sender, args) {
        args.IsValid = false;
        $(".sintoma").each(function() {
            if ($(this).val() != "")
                args.IsValid = true;
        });
    }
    function onValidate_Pendientes(sender, args) {
        args.IsValid = $("#<%= GRepuestos.ClientID %> input:checked").length>0;
    }
    function onValidate_DEstado(sender, args) {
        args.IsValid = $("#<%= TReparacion.ClientID %>").datetimepicker('getDate') == null || estadoFinal;
    }
    function updateDateTimeValidators() {
        $("#<%= DTVAutorizacion.ClientID %>")[0].minimunValue = getMaximunDateTime(ingreso, $("#<%= TRevision.ClientID %>").val());
        $("#<%= DTVReparacion.ClientID %>")[0].minimunValue = getMaximunDateTime(ingreso, $("#<%= TRevision.ClientID %>").val(), $("#<%= TAutorizacion.ClientID %>").val());
    }
    function updatTotal() {
        var total = 0;
        $("#<%= GReparacion.ClientID %> input:checkbox:checked").each(function() {    
            total += parseInt($(this).parent().parent().find(".lv").text().replace("$", "").replace(".", ""));
        });
        $("#<%= LTotal.ClientID %>").text(currencyFormatted(total));
    }
    $(function() {
        $(".autogrow")
            .autoGrow();
        $("#<%= TRevision.ClientID %>,#<%= TAutorizacion.ClientID %>").change(updateDateTimeValidators).datepicker({ onSelect: updateDateTimeValidators });
        $("#<%= TReparacion.ClientID %>").change(updateDateTimeValidators).datetimepicker({ onSelect: updateDateTimeValidators });
    });
    $inicio(function() {
        $("#parametro").toggle($("#<%= DParametro.ClientID %>").length == 1);
        $("#<%= BRepuestos.ClientID %>").click(function() {
            addDialog("#<%= PRepuestos.ClientID %>", "#dRepuestos", true);
            $("#<%= BCancelarR.ClientID %>").click(function() {
                $("#dRepuestos").dialog('close');
                return false;
            });
            return false;
        });
        $(".sintoma").change(function() {
            ValidatorEnable($(this).parent().parent().find(".vreparacion")[0], $(this).val() != "" && estadoFinal);
            var showLine = true;
            $("#<%= GReparacion.ClientID %> tr").each(function() {
                if ($(this).find(".sintoma").val() == "") {
                    if (showLine) {
                        $(this).removeClass("hide");
                        showLine = false;
                    } else {
                        if (!$(this).hasClass("hide"))
                            $(this).addClass("hide");
                    }
                }
            });
        }).change();
        $("#<%= GReparacion.ClientID %> input:checkbox").change(updatTotal);
        $(".repuesto").change(function() {
            var valor = 0;
            if ($(this).val() != "")
                valor = repuestos[$(this).val()];
            $(this).parent().parent().find(".lv").text(currencyFormatted(valor));
            updatTotal();
        }).change();
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<table class="tabla">
    <tr>
        <td width=1>ODS</td>
        <td width=1>
            <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:TextBox runat="server" ID="TODS" CssClass="entero" AutoPostBack="true" ontextchanged="TODS_TextChanged"></asp:TextBox>
                </ContentTemplate>
            </asp:UpdatePanel>
        </td>
        <td width=1></td>
        <td align="right"><asp:Label runat="server" ID="LModelo"></asp:Label></td>
    </tr>
    <asp:PlaceHolder runat="server" ID="PDatos" Visible="false">
    <tr>
        <td colspan="4">&nbsp;<asp:CustomValidator ID="CReparacion" runat="server" ControlToValidate="" ErrorMessage="Por favor ingrese por lo menos un sintoma." 
                    ClientValidationFunction="onValidate_Reparacion" OnServerValidate="OnValidate_Reparacion"
                    Display="Dynamic" SetFocusOnError="true">*</asp:CustomValidator><asp:HiddenField runat="server" ID="HMarca" /><asp:HiddenField runat="server" ID="HModelo" /></td>
    </tr>
    <tr>
        <td colspan="4">
            <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:GridView ID="GReparacion" runat="server" AutoGenerateColumns="False" EmptyDataText="No se encontró reparación" DataKeyNames="Id" Width="100%" OnRowDeleting="GReparacion_RowDeleting">
                        <RowStyle CssClass="GridRow"></RowStyle>
                        <FooterStyle CssClass="GridFooter"></FooterStyle>
                        <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
                        <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                        <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
                        <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                        <Columns>
                            <asp:CommandField ButtonType="Image" DeleteImageUrl="~/img/eliminar.gif" ShowDeleteButton="True" />
                            <asp:TemplateField HeaderText="Aut">
                                <ItemTemplate>
                                    <asp:CheckBox runat="server" ID="CA" Checked='<%# Eval("Autoriza") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sintoma">
                                <ItemTemplate>
                                    <asp:DropDownList ID="DSintoma" runat="server" DataSourceID="SSintoma" CssClass="anchomaxcombo sintoma" AppendDataBoundItems="true"
                                        DataTextField="nombre" DataValueField="id" SelectedValue='<%# Eval("IdSintoma") %>'>
                                        <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:SqlDataSource ID="SSintoma" runat="server" 
                                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                        SelectCommand="SELECT id,CONCAT(nombre, ' - ', descripcion) AS nombre FROM shared WHERE nReservado=7 AND parametro1=@marca ORDER BY nombre;">
                                        <SelectParameters>
                                            <asp:ControlParameter ControlID="HMarca" PropertyName="Value" Name="marca" />
                                        </SelectParameters>
                                    </asp:SqlDataSource>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Reparación" ItemStyle-Wrap="false">
                                <ItemTemplate>
                                    <asp:DropDownList ID="DReparacion" runat="server" DataSourceID="SReparacion" CssClass="anchomaxcombo" AppendDataBoundItems="true" 
                                        DataTextField="nombre" DataValueField="id" SelectedValue='<%# Eval("IdReparacion") %>'>
                                        <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                                    </asp:DropDownList><asp:RequiredFieldValidator ControlToValidate="DReparacion" ErrorMessage="Por favor seleccione una reparación." ID="RReparacion" CssClass="vreparacion" Enabled="false"
	                                    runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                    <asp:SqlDataSource ID="SReparacion" runat="server" 
                                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                        SelectCommand="SELECT id,IFNULL(CONCAT(nombre, ' - ',SUBSTRING_INDEX(descripcion,'?', 1)),'') AS nombre FROM shared WHERE nReservado=8 AND szReservado=@marca ORDER BY nombre;">
                                        <SelectParameters>
                                            <asp:ControlParameter ControlID="HMarca" PropertyName="Value" Name="marca" />
                                        </SelectParameters>
                                    </asp:SqlDataSource>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Número parte">
                                <ItemTemplate>
                                    <asp:DropDownList ID="DRepuesto" runat="server" DataSourceID="SRepuesto" CssClass="anchomaxcombo repuesto" AppendDataBoundItems="true" 
                                        DataTextField="nombre" DataValueField="id" SelectedValue='<%# Eval("IdRepuesto") %>'>
                                        <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:SqlDataSource ID="SRepuesto" runat="server" 
                                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                        SelectCommand="SELECT id,CONCAT(nombre, ' - ', descripcion) AS nombre 
                                                        FROM items 
                                                        WHERE (costo IS NULL OR costo!=1) 
                                                        AND nReservado=@marca 
                                                        AND (szReservado=@modelo OR szReservado LIKE CONCAT('%,',@modelo,',%') OR szReservado LIKE CONCAT(@modelo,',%') OR szReservado LIKE CONCAT('%,',@modelo))  
                                                        ORDER BY nombre">
                                        <SelectParameters>
                                            <asp:ControlParameter ControlID="HMarca" PropertyName="Value" Name="marca" />
                                            <asp:ControlParameter ControlID="HModelo" PropertyName="Value" Name="modelo" />
                                        </SelectParameters>
                                    </asp:SqlDataSource>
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
        <td colspan="4" align="right">Total: <asp:Label runat="server" ID="LTotal"></asp:Label></td>
    </tr>
    <tr>
        <td>Revisión<asp:RequiredFieldValidator ControlToValidate="TRevision" ErrorMessage="Por favor ingrese una fecha de revisión." ID="RRevision" 
	runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><sdg:DateTimeValidator runat="server" ID="DTVRevision" ControlToValidate="TRevision" ErrorMessage="Por favor ingrese una fecha valida." 
                    Display="Dynamic" SetFocusOnError="true">*</sdg:DateTimeValidator></td>
        <td>Autorización<sdg:DateTimeValidator runat="server" ID="DTVAutorizacion" ControlToValidate="TAutorizacion" ErrorMessage="Por favor ingrese una fecha valida." 
                    Display="Dynamic" SetFocusOnError="true">*</sdg:DateTimeValidator></td>
        <td>Técnico<asp:RequiredFieldValidator ControlToValidate="DTecnico" ErrorMessage="Por favor seleccione un técnico." ID="RTecnico" 
	runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td>Reparación<asp:RequiredFieldValidator ControlToValidate="TReparacion" ErrorMessage="Por favor ingrese una fecha de reparación." ID="RReparacion" 
	runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><sdg:DateTimeValidator runat="server" ID="DTVReparacion" ControlToValidate="TReparacion" ErrorMessage="Por favor ingrese una fecha valida." 
                    Display="Dynamic" SetFocusOnError="true">*</sdg:DateTimeValidator></td>
    </tr>
    <tr>
        <td><asp:TextBox runat="server" ID="TRevision" CssClass="fecha"></asp:TextBox></td>
        <td><asp:TextBox runat="server" ID="TAutorizacion" CssClass="fecha"></asp:TextBox></td>
        <td><asp:DropDownList ID="DTecnico" runat="server" DataSourceID="STecnico" CssClass="anchomaxcombo" AppendDataBoundItems="true"
                    DataTextField="nombre" DataValueField="id">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="STecnico" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT nombre,id FROM usuarios WHERE grupo=3 AND estado IS NULL ORDER BY nombre;">
                </asp:SqlDataSource></td>
        <td><asp:TextBox runat="server" ID="TReparacion" CssClass="fechahora"></asp:TextBox></td>
    </tr>
    <asp:PlaceHolder runat="server" ID="PEstadoI" Visible="false">
    <tr>
        <td colspan="4" class="GridHeader">Estado intermedio</td>
    </tr>
    <tr>
        <td class="tdl"><asp:Label runat="server" ID="LEstadoI"></asp:Label></td>
        <td class="tdr" colspan="3"><asp:Label runat="server" ID="LPropiedades"></asp:Label></td>
    </tr>
    <tr>
        <td colspan="4" class="tdl tdr tdb"><asp:Label runat="server" ID="LDigitadoPor"></asp:Label></td>
    </tr>
    </asp:PlaceHolder>
    <tr>
        <td colspan="4" class="GridHeader">Estado<asp:CustomValidator ID="CVEstado" runat="server" ControlToValidate="DEstado" ErrorMessage="Por favor seleccione un estado final." 
                    ClientValidationFunction="onValidate_DEstado" OnServerValidate="OnValidate_DEstado"
                    Display="Dynamic" SetFocusOnError="true">*</asp:CustomValidator><asp:RequiredFieldValidator ControlToValidate="DEstado" ErrorMessage="Por favor seleccione un estado." ID="REstado" 
	                            runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><asp:UpdatePanel runat="server" ID="UVIMEI" UpdateMode="Conditional">
            <ContentTemplate><asp:RegularExpressionValidator 
                                ID="RFormatoPropiedades" ControlToValidate="TPropiedades" ErrorMessage="Por favor ingrese un valor valido." Display="Dynamic" SetFocusOnError="true" 
                                ValidationExpression="^ $" runat="server" >*</asp:RegularExpressionValidator><asp:RequiredFieldValidator ControlToValidate="TPropiedades" ErrorMessage="Por favor ingrese una propiedad." 
                                        ID="RPropiedades" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><asp:CustomValidator ID="CIMEI" runat="server" ControlToValidate="TPropiedades" ErrorMessage="Por favor ingrese un IMEI valido." 
                                        ClientValidationFunction="onValidate_IMEI" OnServerValidate="OnValidate_IMEI"
                    Display="Dynamic" SetFocusOnError="true">*</asp:CustomValidator>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="DEstado" />
            </Triggers>
        </asp:UpdatePanel></td>
    </tr>
    <tr>
        <td class="tdl"><asp:DropDownList ID="DEstado" runat="server" DataSourceID="SEstado" CssClass="anchomaxcombo" AutoPostBack="true" AppendDataBoundItems="true"
                    DataTextField="nombre" DataValueField="id" onselectedindexchanged="DEstado_SelectedIndexChanged">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SEstado" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT nombre,id,descripcion,parametro1,szReservado,extra FROM shared WHERE (nReservado=14 OR nReservado=25) 
                            AND (szReservado NOT LIKE -1 OR szReservado IS NULL) 
                            AND (@fabricante=1 OR nombre!='Escalado al fabricante')
                            ORDER BY nombre">
                            <SelectParameters>
                                <asp:Parameter Name="fabricante" DefaultValue="0" />
                            </SelectParameters>
                </asp:SqlDataSource></td>
        <td class="tdr" colspan="3">
            <asp:UpdatePanel runat="server" ID="UPropiedades" UpdateMode="Conditional">
                <ContentTemplate>
                    <table width="100%" cellpadding=1 cellspacing=1>
                        <tr>
                            <td><asp:TextBox runat="server" ID="TPropiedades" Width="99%"></asp:TextBox></td>
                            <td width=1><asp:Button runat="server" ID="BRepuestos" Text="..." CausesValidation="false" Visible="false" /></td>
                        </tr>
                    </table>
                    <asp:Panel runat="server" ID="PRepuestos" Visible="false">
                        <div id="dRepuestos" title="Repuestos" class="hide">
                            <table>
                                <tr>
                                    <td>
                                        <asp:GridView ID="GRepuestos" runat="server" AutoGenerateColumns="False" DataSourceID="SRepuestos" DataKeyNames="referencia"
                                                EmptyDataText="No se encontraron repuestos" ShowHeader="false" OnRowDataBound="GRepuestos_RowDataBound">
                                            <RowStyle CssClass="GridRow"></RowStyle>
                                            <FooterStyle CssClass="GridFooter"></FooterStyle>
                                            <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
                                            <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                            <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
                                            <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                            <Columns>
                                                <asp:TemplateField HeaderText="Repuesto" ItemStyle-Wrap="false">
                                                    <ItemTemplate>
                                                        <asp:CheckBox runat="server" ID="CR" Text='<%# Eval("nombre") %>' Checked="false" />
                                                    </ItemTemplate>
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
                                <tr>
                                    <td align="right">
                                        <asp:Button runat="server" ID="BAgregar" Text="Agregar" ValidationGroup="pendientes" OnClick="BAgregar_OnClicked" />
                                        <asp:Button runat="server" ID="BCancelarR" Text="Cancelar" CausesValidation="false" />
                                    </td>
                                </tr>
                            </table>
                            <asp:SqlDataSource ID="SRepuestos" runat="server" 
                                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                SelectCommand="SELECT id,CONCAT(nombre, ' - ', descripcion) AS nombre 
                                                ,nombre AS referencia
                                                FROM items 
                                                WHERE (costo IS NULL OR costo!=1) 
                                                AND nReservado=@marca 
                                                AND (szReservado=@modelo OR szReservado LIKE CONCAT('%,',@modelo,',%') OR szReservado LIKE CONCAT(@modelo,',%') OR szReservado LIKE CONCAT('%,',@modelo))  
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
    <tr class="hide" id="parametro">
        <td class="tdl"><asp:Label runat="server" Text="Parámetro"></asp:Label><asp:RequiredFieldValidator ControlToValidate="DParametro" ErrorMessage="Por favor seleccione un parámetro." ID="RParametro" 
	runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td>
            <asp:UpdatePanel runat="server" ID="UParametro" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:DropDownList ID="DParametro" runat="server" DataSourceID="SParametro" CssClass="anchomaxcombo" 
                        DataTextField="nombre" DataValueField="id">
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SParametro" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        SelectCommand="(SELECT '' AS id,'(Ninguno)' AS nombre) UNION (SELECT id, nombre FROM shared WHERE nReservado=@nReservado AND szReservado IS NULL ORDER BY nombre)">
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
        <td>Nuevo modelo<asp:RequiredFieldValidator ControlToValidate="DModelo" ErrorMessage="Por favor seleccione un nuevo modelo." ID="RModelo" 
	            runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        <td class="tdr">
            <asp:UpdatePanel runat="server" ID="UModelo" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:DropDownList ID="DModelo" runat="server" DataSourceID="SModelo" CssClass="anchomaxcombo"
                        DataTextField="nombre" DataValueField="id"  AppendDataBoundItems="true">
                        <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SModelo" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=13 AND (szReservado IS NULL OR szReservado!='-1') ORDER BY nombre">
                    </asp:SqlDataSource>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="DEstado" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
    </tr>
    <tr>
        <td colspan="4" class="GridHeader">Observaciones</td>
    </tr>
    <tr>
        <td class="tdl" colspan="2" valign="top">Consolidadas usuario</td>
        <td class="tdr" colspan="2"><asp:TextBox runat="server" ID="TConsolidadasUsuario" TextMode="MultiLine" Rows="1" Width="98%" CssClass="autogrow"></asp:TextBox></td>
    </tr>
    <tr>
        <td class="tdl" colspan="2" valign="top">Consolidadas centro de servicio</td>
        <td class="tdr" colspan="2"><asp:TextBox runat="server" ID="TConsolidadasCentro" TextMode="MultiLine" Rows="1" Width="98%" CssClass="autogrow"></asp:TextBox></td>
    </tr>
    <tr>
        <td class="tdl" colspan="2" valign="top">Usuario</td>
        <td class="tdr" colspan="2"><asp:TextBox runat="server" ID="TUsuario" TextMode="MultiLine" Rows="1" Width="98%" CssClass="autogrow"></asp:TextBox></td>
    </tr>
    <tr>
        <td class="tdl tdb" colspan="2" valign="top">Centro de servicio</td>
        <td class="tdr tdb" colspan="2"><asp:TextBox runat="server" ID="TCentro" TextMode="MultiLine" Rows="1" Width="98%" CssClass="autogrow"></asp:TextBox></td>
    </tr>
    <tr>
        <td colspan="4">
            <asp:Label runat="server" ID="LMensaje"></asp:Label>
            <asp:ValidationSummary runat="server" />
        </td>
    </tr>
    <tr>
        <td colspan="4" align="right">
            <asp:Button runat="server" ID="BAceptar" 
                Text="Aceptar" onclick="BAceptar_Click" />&nbsp;<asp:Button runat="server" 
                ID="BCancelar" Text="Cancelar" CausesValidation="false" 
                onclick="BCancelar_Click" />
        </td>
    </tr>
    </asp:PlaceHolder>
</table>
</asp:Content>

