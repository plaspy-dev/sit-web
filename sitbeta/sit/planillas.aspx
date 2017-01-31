<%@ Page Title="Planillas" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="planillas.aspx.cs" Inherits="sit_planillas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<%: Styles.Render("~/css/jms") %>
<%: Scripts.Render("~/js/jms") %>
<style>
    .fa-green {
        color: green;
    }
</style>
<script type="text/javascript">
    function enable(elemento, enable) {
        elemento.prop("disabled", !enable);
        if (elemento.is("select") && elemento.attr("multiple")) {
            elemento.next().toggle(enable);
        } else elemento.toggle(enable);
        $("label[for='" + $(elemento).attr('id') + "']").toggle(enable);
    }
    $(function () {
        $("#<%=LBEstadoFinal.ClientID %>,#<%= LBCIngreso.ClientID %>").multiselect({
            noneSelectedText: "(Ninguno)",
            checkAllText: "Todos",
            uncheckAllText: "Ninguno",
            selectedText: "# seleccionados"
        });
        var guiadevol = typeof (cacs) !== "undefined" && !$("#<%= TGuia.ClientID %>").val();
        $("#<%= DCAC.ClientID %>").change(function() {
            if (guiadevol) {
                var formato = cacs[$(this).val()];
                if (typeof (formato) !== "undefined")
                    formato += $.datepicker.formatDate('ymmdd', new Date());
                else formato = "";
                $("#<%= TGuia.ClientID %>").val(formato);
            }
        });
        
        $("#<%= DConsulta.ClientID %>").change(function() {
            var parametros = $(this).val().split(',');
            var enabled = parseInt(parametros[1]);
            $("#<%= TInicio.ClientID %>").prop("disabled", (enabled & 2) != 2);
            $("#<%= TFin.ClientID %>").prop("disabled", (enabled & 8) != 8);
            enable($("#<%= DCAC.ClientID %>"), (enabled & 1) == 1);
            enable($("#<%= DDigitador.ClientID %>"), (enabled & 16) == 16);
            enable($("#<%= TGuia.ClientID %>"), (enabled & 4) == 4);
            enable($("#<%= DMarca.ClientID %>"), (enabled & 64) == 64);
            enable($("#<%= LBCIngreso.ClientID %>"), (enabled & 512) == 512);
            enable($("#<%= LBEstadoFinal.ClientID %>"), (enabled & 1024) == 1024);

            enableValidator($("#<%= RInicio.ClientID %>")[0], (enabled & 2) == 2);
            enableValidator($("#<%= RFin.ClientID %>")[0], (enabled & 8) == 8);
            enableValidator($("#<%= RCAC.ClientID %>")[0], (enabled & 1) == 1);
            enableValidator($("#<%= RDigitador.ClientID %>")[0], (enabled & 16) == 16);
            enableValidator($("#<%= RGuia.ClientID %>")[0], (enabled & 4) == 4);
            enableValidator($("#<%= RMarca.ClientID %>")[0], (enabled & 64) == 64);
            enableValidator($("#<%= RCIngreso.ClientID %>")[0], (enabled & 512) == 512);
            enableValidator($("#<%= REstadoFinal.ClientID %>")[0], (enabled & 1024) == 1024);
        }).change();
    });
</script>
<%=
@"<!--[if lte IE 8]><style type='text/css'>.amc { width: 150px; }</style><![endif]-->"
%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <asp:Label runat="server" ID="LMensaje" Visible="false"></asp:Label>
<asp:PlaceHolder runat="server" ID="PM">
    <table>
        <tr>
            <td>Consulta</td>            
            <td><asp:Label runat="server" AssociatedControlID="TInicio" Text="Incio"></asp:Label><asp:RequiredFieldValidator ControlToValidate="TInicio" ErrorMessage="Por favor ingrese una fecha de inicio." 
	                ID="RInicio" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="RegularExpressionValidator1" ControlToValidate="TInicio" ErrorMessage="Por favor ingrese una fecha valida" Display="Dynamic" SetFocusOnError="true" 
                    ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((19|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((19|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((19|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)))) (0[0-9]|1\d|2[0-3]):([0-5]\d)$" runat="server" >*</asp:RegularExpressionValidator></td>
            <td><asp:Label runat="server" AssociatedControlID="TFin" Text="Fin"></asp:Label><asp:RequiredFieldValidator ControlToValidate="TFin" ErrorMessage="Por favor ingrese una fecha final." 
	                ID="RFin" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="RegularExpressionValidator2" ControlToValidate="TFin" ErrorMessage="Por favor ingrese una fecha valida" Display="Dynamic" SetFocusOnError="true" 
                    ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((19|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((19|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((19|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)))) (0[0-9]|1\d|2[0-3]):([0-5]\d)$" runat="server" >*</asp:RegularExpressionValidator></td>
            <td><asp:Label runat="server" ID="LCAC" AssociatedControlID="DCAC" Text="CAC" CssClass="hidet"></asp:Label><asp:RequiredFieldValidator ControlToValidate="DCAC" ErrorMessage="Por favor seleccione un CAC." 
	            ID="RCAC" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
            <td><asp:Label runat="server" ID="LMarca" AssociatedControlID="DMarca" Text="Marca" CssClass="hidet"></asp:Label><asp:RequiredFieldValidator ControlToValidate="DMarca" ErrorMessage="Por favor seleccione una marca." 
	            ID="RMarca" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
            <td><asp:Label runat="server" ID="LDigitador" AssociatedControlID="DDigitador" Text="Digitador" CssClass="hidet"></asp:Label><asp:RequiredFieldValidator ControlToValidate="DDigitador" ErrorMessage="Por favor seleccione un digitador." 
	                ID="RDigitador" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
            <td><asp:Label runat="server" ID="LGuia" Text="Guía" AssociatedControlID="TGuia" CssClass="hidet"></asp:Label><asp:RequiredFieldValidator ControlToValidate="TGuia" ErrorMessage="Por favor ingrese una guía." 
	            ID="RGuia" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
            <td><asp:Label runat="server" ID="LCIngreso" AssociatedControlID="LBCIngreso" Text="Condición ingreso"></asp:Label><asp:RequiredFieldValidator ControlToValidate="LBCIngreso" ErrorMessage="Por favor seleccione una condición." 
	            ID="RCIngreso" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
            <td><asp:Label runat="server" ID="LEstadoF" AssociatedControlID="LBEstadoFinal" Text="Estado final"></asp:Label><asp:RequiredFieldValidator ControlToValidate="LBEstadoFinal" ErrorMessage="Por favor ingrese un estado final." 
	            ID="REstadoFinal" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
            <td></td>
            <td><asp:LinkButton runat="server" ID="BDFotos" Visible="false" Text="descargar archivos" CausesValidation="false" OnClick="BDFotos_Click"></asp:LinkButton></td>
            <td><asp:LinkButton runat="server" ID="BHuawei" Visible="false" Text="Subir Claim Huawei" CausesValidation="false" OnClick="BHuawei_Click"></asp:LinkButton></td>
        </tr>
        <tr>
            <td><asp:DropDownList ID="DConsulta" runat="server" CssClass="amc" DataTextField="Nombre" DataValueField="IdEnabled">
                </asp:DropDownList></td>
            <td><asp:TextBox runat="server" ID="TInicio" CssClass="fechahora"></asp:TextBox></td>
            <td><asp:TextBox runat="server" ID="TFin" CssClass="fechahora"></asp:TextBox></td>
            <td><asp:DropDownList ID="DCAC" runat="server" DataSourceID="SCAC" CssClass="amc hidet"
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SCAC" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=5 AND (szReservado IS NULL OR szReservado!=-1) AND (extra IS NULL OR extra!=-1) ORDER BY nombre">
                </asp:SqlDataSource></td>
            <td><asp:DropDownList ID="DMarca" runat="server" DataSourceID="SMarca" CssClass="amc hidet"
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Todas)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SMarca" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=6 AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre">
                </asp:SqlDataSource></td>
            <td><asp:DropDownList ID="DDigitador" runat="server" DataSourceID="SDigitador" CssClass="amc hidet"
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SDigitador" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT nombre,id FROM usuarios WHERE grupo IN (2,150,4236,4238) AND estado IS NULL ORDER BY nombre;">
                </asp:SqlDataSource></td>
            <td><asp:TextBox runat="server" ID="TGuia" CssClass="hidet"></asp:TextBox></td>
            <td><asp:ListBox ID="LBCIngreso" runat="server" DataSourceID="SCIngreso" CssClass="amc" SelectionMode="Multiple" Height="20px"
                DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                </asp:ListBox>
                <asp:SqlDataSource ID="SCIngreso" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT POW(2, @curRow:=@curRow+1) AS id,nombre 
                        FROM shared 
                        JOIN (SELECT @curRow:=-1) r
                        WHERE nReservado=11                         
                        AND (szReservado!='-1' OR szReservado IS NULL) 
                        ORDER BY id">
                </asp:SqlDataSource></td>
            <td><asp:ListBox ID="LBEstadoFinal" runat="server" DataSourceID="SEstado" CssClass="amc" SelectionMode="Multiple" Height="20px"
                DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                </asp:ListBox>
                <asp:SqlDataSource ID="SEstado" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT nombre,id FROM shared WHERE 
                            nReservado=14  
                            AND (szReservado!=-1 OR szReservado IS NULL) 
                            ORDER BY nombre">
                </asp:SqlDataSource>
            </td>
            <td><asp:Button runat="server" ID="BRealizar" Text="Realizar" onclick="BRealizar_Click" /></td>
            <td class="nowrap"><asp:Label runat="server" ID="LTotal"></asp:Label></td>
        </tr>
    </table>
    <asp:Literal runat="server" ID="LResultados"></asp:Literal>
    <asp:GridView ID="GResultados" runat="server" AutoGenerateColumns="False" DataSourceID="SResultados"
        EmptyDataText="No se encontraron resultados" Visible="false" AllowSorting="true" Width="100%"
        AllowPaging="true" PageSize="50">
        <RowStyle CssClass="GridRow"></RowStyle>
        <FooterStyle CssClass="GridFooter"></FooterStyle>
        <PagerStyle CssClass="GridPager"></PagerStyle>
        <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
        <HeaderStyle CssClass="GridHeader"></HeaderStyle>
        <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
        <Columns></Columns>
    </asp:GridView>
    <asp:SqlDataSource ID="SResultados" runat="server" 
        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
        SelectCommand="SELECT id, nombre FROM shared WHERE nReservado= AND szReservado IS NULL ORDER BY nombre">
        <SelectParameters>
            <asp:ControlParameter ControlID="TInicio" PropertyName="Text" Name="desde" DefaultValue="0" />
            <asp:ControlParameter ControlID="TFin" PropertyName="Text" Name="hasta" DefaultValue="0" />
            <asp:ControlParameter ControlID="DCAC" PropertyName="SelectedValue" Name="cac" Type="Int32" />
            <asp:ControlParameter ControlID="DMarca" PropertyName="SelectedValue" Name="marca" Type="Int32" />
            <asp:ControlParameter ControlID="DDigitador" PropertyName="SelectedValue" Name="digitador" Type="Int32" />
            <asp:ControlParameter ControlID="TGuia" PropertyName="Text" Name="guia" DefaultValue="0" />
            <asp:Parameter Name="usuario" DefaultValue="0" />
            <asp:Parameter Name="cacprincipal" DefaultValue="0" />
        </SelectParameters>
    </asp:SqlDataSource>
</asp:PlaceHolder>
<asp:PlaceHolder runat="server" ID="PP" Visible="false">
    <asp:UpdatePanel runat="server" ID="US" UpdateMode="Conditional">
        <ContentTemplate>
        <table>
            <tr>
                <td>Actualizar cada</td>
                <td><asp:TextBox runat="server" ID="TT" ClientIDMode="Static" CssClass="entero" Text="60"></asp:TextBox></td>
                <td>Segundos</td>
                <td><asp:Button runat="server" ID="BNS" Text="Actualizar" ClientIDMode="Static" CssClass="btn btn-submit" OnClick="BNS_Click" /></td>
                <td><asp:Button runat="server" ID="BC" Text="Cancelar" CssClass="btn btn-default" OnClick="BC_Click" OnClientClick="return confirm('¿Esta seguro de cancelar la transmisión?');" /></td>
                <td><asp:Label runat="server" ID="LPercentaje"></asp:Label></td>
            </tr>
        </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:GridView ID="GODS" runat="server" AutoGenerateColumns="False" EmptyDataText="No se encontraron resultados" DataKeyNames="ODS">
        <RowStyle CssClass="GridRow"></RowStyle>
        <FooterStyle CssClass="GridFooter"></FooterStyle>
        <PagerStyle CssClass="GridPager"></PagerStyle>
        <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
        <HeaderStyle CssClass="GridHeader"></HeaderStyle>
        <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
        <Columns>
            <asp:TemplateField ItemStyle-CssClass="nw" HeaderText="ODS">
            <ItemTemplate>
                <div class="p" id="p<%# Eval("ods") %>"><i class="fa fa-spinner fa-pulse"></i> <%# Eval("ODS") %></div>
            </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:PlaceHolder>
</asp:Content>

