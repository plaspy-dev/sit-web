<%@ Page Title="Consultor" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="consultor.aspx.cs" Inherits="sit_consultor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <%= SDG.Componentes.HtmlUtil.RenderStyle("~/css/patternLock.css") %>
    <%= SDG.Componentes.HtmlUtil.RenderStyle("~/css/consultor.css") %>
    <script type="text/javascript">
        $(function () {
            var patterLock = new PatternLock("#patternContainer", {
                enableSetPattern : true,
                onDraw: function (pattern) {
                    $("#<%=TPatron.ClientID %>").val(pattern);
                }
            });
            var $counter = $(".counter");
            var totalc= <%= TFalla.MaxLength %>;
            $("#<%= RReingreso.ClientID %>_0,#<%= RReingreso.ClientID %>_1").change(function() {
                var checked=$("#<%= RReingreso.ClientID %>_1").is(":checked");
                $("#<%= RReingreso.ClientID %>_1").closest("table").parent().next().toggle(checked).next().toggle(checked);
                $("#<%= RSol.ClientID %>").enableValidator(checked);
            }).change();
            $("#<%= RGarantia.ClientID %>_0,#<%= RGarantia.ClientID %>_1").change(function() {
                $("#<%= RSop.ClientID %>").enableValidator($("#<%= RGarantia.ClientID %>_0").is(":checked"));
            }).change();
            $('#<%= TFalla.ClientID %>').keyup(function() {
                var $this = $(this);
                var maxlength = totalc; // $this.attr('maxlength');
                var text = $this.val();
                if (text.length > maxlength) {
                    // truncate excess text (in the case of a paste)
                    $this.val(text.substring(0,maxlength));
                    e.preventDefault();
                }
                
                var remaining= totalc-$this.val().length;
                $counter.text("Quedan " + remaining + " caracteres");
            }).attr("maxlength", totalc);
            patterLock.setPattern($("#<%=TPatron.ClientID %>").val());
            <% if (!BAceptar.Enabled) {%>patterLock.disable();<%} %>
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <table>
        <tr>
            <td style="vertical-align:top;">
                <table style="border-collapse: collapse;" class="GridC">
                    <tr>
                        <td>CAV</td>
                        <td><asp:DropDownList ID="DCAC" runat="server" DataSourceID="SCAC" CssClass="amc"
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
                        <td colspan="4" class="tdHeader">Datos de Usuario</td>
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
                        <td></td>
                        <td class="tdr"></td>
                    </tr>
                    <tr>
                        <td class="tdl">Servicio<asp:RequiredFieldValidator ControlToValidate="DServicio" ErrorMessage="Por favor seleccione un servicio."
	                    ID="RS" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                        <td>
                            <asp:DropDownList ID="DServicio" runat="server" DataSourceID="SServicio" CssClass="amc" Width="100%" 
                                DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                                <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                            </asp:DropDownList>
                            <asp:SqlDataSource ID="SServicio" runat="server" 
                                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=43 AND nombre NOT LIKE '%infor%' AND szReservado IS NULL ORDER BY nombre">
                            </asp:SqlDataSource>
                        </td>
                        <td>Tipo<asp:RequiredFieldValidator ControlToValidate="DTipo" ErrorMessage="Por favor seleccione un tipo de cliente." 
	                        ID="R9" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                        <td class="tdr"><asp:DropDownList ID="DTipo" runat="server" DataSourceID="STipo" CssClass="anchomaxcombo" 
                                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                                </asp:DropDownList>
                            <asp:SqlDataSource ID="STipo" runat="server" 
                                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=44 AND szReservado IS NULL ORDER BY nombre">
                            </asp:SqlDataSource></td>
                    </tr>
                    <tr>
                        <td class="tdl">Nombres<asp:RequiredFieldValidator ControlToValidate="TNombres" ErrorMessage="Por favor ingrese un nombre." 
	                        ID="R6" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                        <td><asp:TextBox runat="server" ID="TNombres"></asp:TextBox></td>
                        <td>Apellidos</td>
                        <td class="tdr"><asp:TextBox runat="server" ID="TApellidos"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td class="tdl">MIN<asp:RegularExpressionValidator ControlToValidate="TMIN" ValidationExpression="^[0-9]+$" ID="R1" runat="server" 
	                                                ErrorMessage="Por favor ingrese un numero entero." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ControlToValidate="TMIN" ErrorMessage="Por favor ingrese un número de MIN." 
	                            ID="R10" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                        </td>
                        <td><asp:TextBox runat="server" ID="TMIN"></asp:TextBox></td>
                        <td>Dirección</td>
                        <td class="tdr"><asp:TextBox runat="server" ID="TDireccion"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td colspan="4" class="tdHeader">Información de Contacto</td>
                    </tr>
                    <tr>
                        <td class="tdl">Teléfono de contacto<asp:RegularExpressionValidator ControlToValidate="TTelefono" ValidationExpression="^[0-9]+$" ID="R2" runat="server" 
	                                                ErrorMessage="Por favor ingrese un numero entero." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator></td>
                        <td><asp:TextBox runat="server" CssClass="likenumero" ID="TTelefono"></asp:TextBox></td>
                        <td>Teléfono de contacto 2<asp:RegularExpressionValidator ControlToValidate="TMovil" ValidationExpression="^[0-9]+$" ID="R3" runat="server" 
	                                                 ErrorMessage="Por favor ingrese un numero entero." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator></td>
                        <td class="tdr"><asp:TextBox runat="server" CssClass="likenumero" ID="TMovil"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td class="tdl">Correo Electrónico<asp:RegularExpressionValidator ID="R4" ControlToValidate="TCorreo" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" runat="server" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Por favor ingrese una dirección de correo electrónico valida.">*</asp:RegularExpressionValidator></td>
                        <td class="tdr" colspan="3"><asp:TextBox runat="server" Width="99%" ID="TCorreo"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td colspan="4" class="tdHeader" style="position: relative"><span class="counter">Quedan 500 caracteres</span>Falla Relacionada</td>
                    </tr>
                    <tr>
                        <td colspan="4" class="tdl tdr"><asp:TextBox runat="server" skey="1" MaxLength="500" Height="95px" placeholder="Comentarios adicionales de usuario, indique si este equipo o IMEI ha ingresado en más de una ocasión a Servicio Técnico." ID="TFalla" Width="99%" TextMode="MultiLine"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td class="tdHeader sol" colspan="4">Indique si este equipo (IMEI) ha ingresado por la misma falla en más de una ocasión a Servicio Técnico
                            <asp:RequiredFieldValidator ControlToValidate="RReingreso" ErrorMessage="Por favor selecione una respuesta." 
	                            ID="R12" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" class="tdl">
                            <asp:RadioButtonList runat="server" ID="RReingreso" RepeatColumns="2" CssClass="rreingreso">
                                <asp:ListItem Text="No" Value="0"></asp:ListItem>
                                <asp:ListItem Text="Si" Value="1"></asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td>Solicitud
                            <asp:RequiredFieldValidator ControlToValidate="DSolicitud" ErrorMessage="Por favor selecione una solicitud." 
	                            ID="RSol" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                        </td>
                        <td class="tdr" colspan="3">
                            <asp:DropDownList ID="DSolicitud" runat="server" DataSourceID="SSolicitud" CssClass="anchomaxcombo" AppendDataBoundItems="true" 
                                DataTextField="nombre" DataValueField="id">
                                <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                            </asp:DropDownList>
                            <asp:SqlDataSource ID="SSolicitud" runat="server" 
                                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=57 AND szReservado IS NULL ORDER BY nombre">
                            </asp:SqlDataSource></td>
                    </tr>
                    <tr>
                        <td colspan="4" class="tdHeader sol">Indique si este equipo ingresa para una reparación</td>
                    </tr>
                    <tr>
                        <td class="tdl" colspan="2">
                            <asp:RadioButtonList runat="server" ID="RGarantia" RepeatColumns="2" CssClass="rreingreso">
                                <asp:ListItem Text="En Garantía" Value="1" Selected="True"></asp:ListItem>
                                <asp:ListItem Text="Fuera de garantía" Value="0"></asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td>
                            <asp:HyperLink runat="server" ID="HArchivo" Text="Soporte"></asp:HyperLink>
                            <asp:RequiredFieldValidator ControlToValidate="FArchivo" ErrorMessage="Por favor ingrese un soporte."  ID="RSop" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ControlToValidate="FArchivo" ID="RA" SetFocusOnError="true" ValidationExpression="^.+\.((jpg)|(JPG)|(jpeg)|(JPEG))$" Display="Dynamic" runat="server" ErrorMessage="Por favor seleccione un archivo de imagen con formato jpg.">*</asp:RegularExpressionValidator>
                        </td>
                        <td class="tdr"><asp:FileUpload runat="server" ID="FArchivo" /></td>
                    </tr>
                    <tr>
                        <td colspan="4" class="tdHeader sol">Prestamo</td>
                    </tr>
                    <tr>
                        <td colspan="4" class="tdr tdl">
                            Se informa que si la tarjeta SIM es utilizada en otro equipo no se le generará compensación, si no la utiliza CLARO le generará compensación al cliente
                            <asp:RequiredFieldValidator ControlToValidate="DPrestamo" ErrorMessage="Por favor seleccione un tipo de prestamo." 
	                                ID="RP" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                            <br />
                            <asp:DropDownList runat="server" ID="DPrestamo" DataSourceID="SPrestamo" CssClass="amc" Width="100%" 
                                DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                                <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                            </asp:DropDownList>
                            <asp:SqlDataSource ID="SPrestamo" runat="server" 
                                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=64 AND szReservado IS NULL ORDER BY nombre">
                            </asp:SqlDataSource>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdb tdr tdl" colspan="4" style="height: 2.9em"><asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label> <asp:ValidationSummary runat="server" ID="V" />&nbsp;</td>
                    </tr>
                </table>
            </td>
            <td style="vertical-align:top;">
                <table class="GridC">
                    <tr style="border: none; height: 1.9em;">
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td colspan="2" class="tdHeader">Seguridad</td>
                    </tr>
                    <tr>
                        <td class="tdl">Código de seguridad</td>
                        <td class="tdr"><asp:TextBox runat="server" ID="TContrasena"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td colspan="2" class="tdHeader">Patrón de Bloqueo</td>
                    </tr>
                    <tr>
                        <td colspan="2" class="tdl tdr tdb"><div id="patternContainer"></div><asp:TextBox runat="server" ID="TPatron" CssClass="hide"></asp:TextBox></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td align="right">
                <asp:Button runat="server" ID="BAceptar" Text="Aceptar" OnClick="BAceptar_Click" />
                <asp:Button runat="server" ID="BCancelar" Text="Cancelar" CausesValidation="false" OnClick="BCancelar_Click" />
            </td>
            <td></td>
        </tr>
    </table>
    <%= SDG.Componentes.HtmlUtil.RenderScript("~/js/patternLock.js") %>
</asp:Content>

