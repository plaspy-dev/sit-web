<%@ Page Title="Envío al laboratorio" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="pdv.aspx.cs" Inherits="sit_pdv" %>
<%@ Register Src="~/sit/Modelo.ascx" TagName="Modelo" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<style type="text/css">
    input[type="text"],textarea
    {
        text-transform: uppercase;
    }
</style>
<script type="text/javascript">
    function onValidate_Problemas(sender, args) {
        args.IsValid = false;
        $("#<%= CP.ClientID %> input").each(function() {
            if($(this).is(":checked"))
                args.IsValid = true;
        });
    }
    $inicio(function () {
        CheckBoxList.init("#<%= CP.ClientID %>");
        CheckBoxList.init("#<%= CI.ClientID %>");
        if (typeof (maskIMEI) === "function")
            maskIMEI();
        $("#<%= TFecha.ClientID %>").datepicker({ onSelect: function () { $(this).change(); } })
            .inputmask('date', {
                "onincomplete": function () { if ($(this).val() != "") { var $This = $(this); setTimeout(function () { $This.val(onIncompleteDateFormat($This.val())); }, 0); } }
            }).addClass("rfecha");
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<asp:UpdatePanel runat="server" ID="UD" UpdateMode="Conditional">
    <ContentTemplate>
        <table class="table table-striped table-hover table-condensed" style="width: inherit">
            <tr>
                <td>Fecha</td>
                <td><asp:TextBox runat="server" CssClass="likefecha" ID="TFecha" AutoPostBack="true" OnTextChanged="TFecha_TextChanged"></asp:TextBox></td>
                <td>Origen<asp:RequiredFieldValidator ControlToValidate="DCAC" ErrorMessage="Por favor seleccione un origen." 
	            ID="RC" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                <td>
                    <asp:DropDownList ID="DCAC" runat="server" DataSourceID="SCAC" CssClass="amc"
                            DataTextField="nombre" DataValueField="id" AutoPostBack="True" 
                        onselectedindexchanged="DCAC_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:SqlDataSource ID="SCAC" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                            SelectCommand="SELECT id, nombre FROM shared 
                            WHERE nReservado=5 AND szReservado IS NULL AND parametro1 IS NULL AND (extra IS NULL OR extra!=-1) 
                            AND (@all=1 OR FIND_IN_SET(id, '@cacs')!=0)
                            ORDER BY nombre">
                            <SelectParameters>
                                <asp:Parameter Name="all" DefaultValue="0" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                </td>
            </tr>
            <asp:PlaceHolder runat="server" ID="PUser" Visible="false">
            <tr>
                <td>Usuario</td>
                <td><asp:DropDownList runat="server" ID="DUsuario" DataSourceID="SUsers" CssClass="amc"
                    DataTextField="nombre" DataValueField="id" AutoPostBack="True" 
                        onselectedindexchanged="DUsuario_SelectedIndexChanged">
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SUsers" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        SelectCommand="SELECT id, nombre FROM usuarios
                        WHERE (@currentUser=id OR (@all!=0 AND FIND_IN_SET(@cac,descripcion)!=0)) AND estado IS NULL
                        ORDER BY nombre">
                        <SelectParameters>
                            <asp:Parameter Name="all" DefaultValue="0" />
                            <asp:Parameter Name="currentUser" DefaultValue="0" />
                            <asp:ControlParameter ControlID="DCAC" Name="cac" PropertyName="SelectedValue" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                </td>
                <td></td>
                <td></td>
            </tr>
            </asp:PlaceHolder>
            <tr>
                <td>Guía</td>
                <td><asp:HyperLink runat="server" ID="HGuia" NavigateUrl="~/Guia/"></asp:HyperLink></td>
                <td>Llegada</td>
                <td><asp:Label runat="server" ID="LLlegada"></asp:Label></td>
            </tr>
            <tr>
                <td colspan="4" class="tdHeader">Teléfonos</td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:GridView ID="GTelefonos" runat="server" AutoGenerateColumns="False" EmptyDataText="No se encontraron teléfonos" CssClass="table table-condensed table-hover table-bordered"
                        OnSelectedIndexChanged="GTelefonos_SelectedIndexChanged" OnRowDeleting="GTelefonos_RowDeleting" DataKeyNames="Id">
                    <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                    <Columns>
		        <asp:TemplateField ItemStyle-CssClass="px">
	    <ItemTemplate><asp:LinkButton runat="server" ID="S" CssClass="btn btn-success btn-xs" CausesValidation="False" CommandName="Select" ToolTip="Editar"><i class="fa fa-edit"></i></asp:LinkButton></ItemTemplate>
    </asp:TemplateField>
    <asp:TemplateField ItemStyle-CssClass="px">
	    <ItemTemplate><asp:LinkButton runat="server" ID="D" CssClass="btn btn-danger btn-xs" CausesValidation="False" CommandName="Delete" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton></ItemTemplate>
    </asp:TemplateField>
                        <asp:BoundField DataField="Modelo" HeaderText="Modelo" SortExpression="Modelo" />
                        <asp:BoundField DataField="MIN" HeaderText="MIN" SortExpression="MIN" />
                        <asp:BoundField DataField="IMEI" HeaderText="IMEI" SortExpression="IMEI" />
                        <asp:BoundField DataField="AccesoriosNames" HeaderText="Accesorios" SortExpression="AccesoriosNames" />
                        <asp:BoundField DataField="ProblemaNames" HeaderText="Problema" SortExpression="ProblemaNames" />
                        <asp:BoundField DataField="Falla" HeaderText="Falla Reportada" Visible="false" SortExpression="Falla" />
                    </Columns>
                </asp:GridView>
                </td>
            </tr>
            <tr>
                <td colspan="4" class="tar">
                    <asp:LinkButton runat="server" CausesValidation="false" ID="BNew" CssClass="btn btn-submit btn-circle btn-lg pull-right" OnClick="BNew_Click" style="padding-top: 15px; padding-left: 18px">
                        <i class="fa fa-plus"></i>
                    </asp:LinkButton>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label>
                    <asp:ValidationSummary runat="server" ID="V" /></td>
            </tr>
            <tr>
                <td class="tar" colspan="4">
                    <asp:Button runat="server" ID="BAceptar" Text="Aceptar" CssClass="btn btn-submit" OnClick="BAceptar_Click" />
                    <asp:Button runat="server" ID="BCancelar" Text="Cancelar" CssClass="btn btn-default" CausesValidation="false" OnClick="BCancelar_Click" />
                </td>
            </tr>
        </table>
    </ContentTemplate>
    <Triggers>
        <asp:AsyncPostBackTrigger ControlID="BAgregar" />
        <asp:AsyncPostBackTrigger ControlID="BCancelarA" />
    </Triggers>
</asp:UpdatePanel>

<asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UGE">
    <ContentTemplate>
        <asp:Panel runat="server" ID="PGE" ClientIDMode="Static" style="display: none;" CssClass="bkdlg modal fade" role="dialog">
            <div class="modal-dialog modal-lg">
            <!-- Modal content-->
                <asp:UpdatePanel runat="server" ID="UGEI" UpdateMode="Conditional">
                    <ContentTemplate>
                <div class="modal-content">
                    <div class="modal-header">
				        <button type="button" class="close" onclick="$('#PGE').modal('hide'); return false;">&times;</button>
                        <h4 class="modal-title">Teléfono</h4>
                    </div>
                    <div class="modal-body">
                        <table class="table table-striped table-hover table-condensed">
                            <tr>
                                <td>Modelo<asp:RequiredFieldValidator ControlToValidate="UCModelo$TModeloID" ValidationGroup="tel" ErrorMessage="Por favor ingrese un modelo." 
                                                        ID="RModelo" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                <td><uc1:Modelo ID="UCModelo" runat="server" CssClass="modelo" AutoPostBack="true" OnTextChanged="UCModelo_TextChanged" /></td>
                                <td colspan="2">
                                    <asp:UpdatePanel runat="server" ID="UM" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Label runat="server" ID="LMarca" Font-Bold="true"></asp:Label>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="UCModelo$TModelo" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                            <tr>
                                <td>MIN
                                    <asp:RequiredFieldValidator ControlToValidate="TMin" ValidationGroup="tel" ErrorMessage="Por favor ingrese un número de MIN." 
	                                    ID="RM" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="RMIN" ControlToValidate="TMin" ValidationGroup="tel" ErrorMessage="Por favor ingrese un MIN valido" 
		                        Display="Dynamic" SetFocusOnError="true" ValidationExpression="^$" runat="server" >*</asp:RegularExpressionValidator><asp:RegularExpressionValidator ControlToValidate="TMin" ValidationGroup="tel" ValidationExpression="^[0-9]+$" ID="REMin" runat="server" 
	                                                            ErrorMessage="Por favor ingrese un numero entero." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator></td>
                                <td><asp:TextBox runat="server" ID="TMin" Width="145px" CssClass="likenumero amc"></asp:TextBox></td>
                                <td>IMEI<asp:RequiredFieldValidator ControlToValidate="TImei" ValidationGroup="tel" ErrorMessage="Por favor ingrese un imei." ID="RVIMEI" runat="server" 
                                                            Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator><asp:UpdatePanel runat="server" ID="UVIMEI" UpdateMode="Conditional">
                                    <ContentTemplate><asp:RegularExpressionValidator ID="RIMEI" ValidationGroup="tel" ControlToValidate="TImei" ErrorMessage="Por favor ingrese un IMEI valido." 
                                                        Display="Dynamic" SetFocusOnError="true" ValidationExpression="^ $" runat="server" >*</asp:RegularExpressionValidator>
                                        <asp:CustomValidator runat="server" ControlToValidate="TImei" ValidationGroup="tel" ErrorMessage="Por favor ingrese un IMEI valido." 
                                                                ClientValidationFunction="onValidate_IMEI" OnServerValidate="OnValidate_IMEI"
                                            Display="Dynamic" SetFocusOnError="true">*</asp:CustomValidator>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="UCModelo$TModelo" />
                                    </Triggers>
                                </asp:UpdatePanel>
                                </td>
                                <td>
                                    <asp:TextBox runat="server" ID="TImei" AutoPostBack="true"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4" class="tdHeader">Accesorios</td>
                            </tr>
                            <tr class="tdl tdr">
                                <td colspan="4">
                                    <asp:CheckBoxList runat="server" ID="CI" DataSourceID="SInspeccion" DataTextField="nombre" DataValueField="id" RepeatColumns="5" CssClass="tgrid" Width="100%">
                                    </asp:CheckBoxList>
                                    <asp:SqlDataSource ID="SInspeccion" runat="server" 
                                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                        SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=10 AND szReservado IS NULL AND parametro1=1 ORDER BY descripcion">
                                    </asp:SqlDataSource>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4" class="tdHeader">Problema<asp:CustomValidator ValidationGroup="tel" runat="server" ErrorMessage="Por favor seleccione por lo menos un problema." 
                                                                ClientValidationFunction="onValidate_Problemas" OnServerValidate="OnValidate_Problemas" ID="CV2"
                                            Display="Dynamic" SetFocusOnError="true">*</asp:CustomValidator></td>
                            </tr>
                            <tr class="tdl tdr">
                                <td colspan="4">
                                    <asp:CheckBoxList runat="server" ID="CP" DataSourceID="SProblema" DataTextField="nombre" DataValueField="id" RepeatColumns="5" CssClass="tgrid" Width="100%">
                                    </asp:CheckBoxList>
                                    <asp:SqlDataSource ID="SProblema" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=12 AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre">
                                        </asp:SqlDataSource></td>
                            </tr>
                            <tr>
                                <td>Falla reportada</td>
                                <td colspan="3"><asp:TextBox runat="server" ID="TFalla" TextMode="MultiLine" Rows="1" Width="100%"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td colspan="4"><asp:ValidationSummary runat="server" ID="VA" ValidationGroup="tel" /></td>
                            </tr>
                        </table>
                    </div>
                    <div class="modal-footer">
                        <asp:Button runat="server" ValidationGroup="tel" ID="BAgregar" CssClass="btn btn-submit" Text="Agregar" OnClick="BAgregar_Click" />
                        <asp:Button runat="server" ID="BCancelarA" Text="Cancelar" CssClass="btn btn-default" CausesValidation="false" OnClick="BCancelarA_Click"/>
                    </div>
                </div>
                </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </asp:Panel>
    </ContentTemplate>
    <Triggers>
        <asp:AsyncPostBackTrigger ControlID="GTelefonos" />
        <asp:AsyncPostBackTrigger ControlID="BNew" />
    </Triggers>
</asp:UpdatePanel>      
<asp:PlaceHolder runat="server" ID="PDTN" Visible="false">
<script>
    $(function () {
        window.open($("#ctl00_HImprimir").attr("href"));
        setTimeout(function () {
            var $guia = $("#<%= HGuia.ClientID %>");
            if ($guia.text())
                window.open($guia.attr("href") + "?i=1");
        }, 1000);
    });
</script>
</asp:PlaceHolder>
</asp:Content>