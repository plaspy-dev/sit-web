<%@ Page Title="Marcas" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="marca.aspx.cs" Inherits="administrador_marca" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<style type="text/css">
    #tmarcas 
    {
    }
    #tmarcas>ul 
    {
        font-size: 11px;
        min-width: 1020px;
     }
     .chklist 
     {
         max-height: 500px;
         max-width: 500px;
         overflow: auto;
     }
     .chklist label {
	    display: inline;
    }
</style>
<%= SDG.Componentes.HtmlUtil.RenderScript("~/js/angular-1.5.3.min.js") %>
<script type="text/javascript">
    $(function () {
        $("body").attr("onkeydown", "");
        $("#tmarcas").tabs();
        CheckBoxList.init("#<%= CCodigos.ClientID %>");
        CheckBoxList.init("#<%= CRepuestos.ClientID %>");
        CheckBoxList.init("#<%= CEstadosFinales.ClientID %>");
    });
    $inicio(function() {
        $("#<%= TIMEI2.ClientID %>,#<%= TProbarIMEI2.ClientID %>").change(function() {
            var patt = new RegExp("^" + $("#<%= TIMEI2.ClientID %>").val().split("*").join(".*") + "$", "gi");
            $("#resultado").text(patt.exec($("#<%= TProbarIMEI2.ClientID %>").val())==null ? "No valido" : "Valido");
        }).change();
        try { angular.bootstrap(document.getElementById("dtags"), ['SIT']); } catch (e) { }
        var $checklist = $("#<%= CRepuestos.ClientID %> tr td input:checkbox");
        var $checkNone = $("#<%= CRepuestos.ClientID %> tr td:first input:checkbox");
        $checkNone.change(function () {
            if ($(this).is(":checked")) {
                $checklist.prop("checked", false);
                $(this).prop("checked", true);
            }
        });
        $checklist.change(function () {
            if ($(this).is(":checked") && this != $checkNone[0]) {
                $checkNone.prop("checked", false);
            }
        });
        var $tablerows = $("#<%= CRepuestos.ClientID %> > tbody > tr");
        // $("#<%= CRepuestos.ClientID %> > tbody > tr:first").before('<tr><td><div style="margin-left: 270px">Filtro<input type="text" id="ivariable" /></div></td></tr>');

        $("#ivariable").keyup(function () {
            if ($(this).val()) {
                $tablerows.hide();
                var data = this.value.split(" ");
                var _rows = $();//an empty jQuery collection
                _rows = $tablerows.filter("tr");
                $.each(data, function (i, v) {
                    _rows = _rows.filter(":Contains('" + v + "')");
                });
                _rows = _rows.add($(this).parent().parent());
                _rows = _rows.show();
            } else {
                $tablerows.show();
            }
            return false;
        });
    });


    var myApp = angular.module('SIT', []);
    myApp.controller('Tags', ['$scope', function ($scope) {
        $scope.tags = [];

        $scope.init = function (jsonctrl) {
            $scope.tags = [];
            $scope.TJSON = $("#" + jsonctrl).val();
            try {
                var elements = JSON.parse($scope.TJSON);
                for (var i in elements) {
                    $scope.tags.push({ key: elements[i].i, value: elements[i].n });
                }
            } catch (e) { }
            $scope.onChangeKey();
        }

        $scope.onDelete = function (row) {
            if (confirm('¿Esta seguro de eliminar este elemento?')) {
                var index = $scope.tags.indexOf(row);
                if (index > -1)
                    $scope.tags.splice(index, 1);
                $scope.onChangeKey();
            }
        }

        $scope.onDown = function (index) {
            var temp = $scope.tags[index];
            $scope.tags[index] = $scope.tags[index + 1];
            $scope.tags[index + 1] = temp;
            $scope.onChangeKey();
        }

        $scope.onUp = function (index) {

            var temp = $scope.tags[index];
            $scope.tags[index] = $scope.tags[index - 1];
            $scope.tags[index - 1] = temp;
            $scope.onChangeKey();
        }

        $scope.onChangeKey = function () {
            var elements = [];
            var emptyRow = -1;
            for (var i = 0; i < $scope.tags.length; i++) { // get empty
                if ($scope.tags[i].key && $scope.tags[i].value) {
                    var info = { i: $scope.tags[i].key, n: $scope.tags[i].value };
                    if ($scope.tags[i].repuesto)
                        info.r = true;
                    elements.push(info);
                } else {
                    if (emptyRow == -1) {
                        emptyRow = i;
                    } else {
                        $scope.tags.splice(i, 1);
                        i--;
                    }
                }
            }
            if (emptyRow == -1)
                $scope.tags.push({ key: '', value: '' });
            $scope.TJSON = $.isEmptyObject(elements) ? "" : JSON.stringify(elements);
        }

        $scope.onChangeKey();
    }]);
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<table>
    <tr>
        <td valign="top">
            <asp:ListBox ID="LMarcas" runat="server" DataSourceID="SMarcas" 
                DataTextField="nombre" DataValueField="id" Height="420px" AutoPostBack="true" 
                onselectedindexchanged="LMarcas_SelectedIndexChanged">
            </asp:ListBox>
            <asp:SqlDataSource ID="SMarcas" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=6 AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre">
            </asp:SqlDataSource>
        </td>
        <td valign="top">
            <div id="tmarcas">
                <asp:PlaceHolder runat="server" ID="PTab" Visible="false">
                <ul>
                    <li><a href="#tmarca">Marca</a></li>    
                    <li><a href="#tmodelo">Modelos</a></li>
                    <li><a href="#tsintoma">Sintomas</a></li>
                    <li><a href="#tfallas">Código de falla</a></li>
                    <li><a href="#tcodigos">Códigos de reparación</a></li>
                    <li><a href="#testadosf">Estados finales</a></li>
                    <li><a href="#trepuestos">Repuestos obligatorios</a></li>
                    <li><a href="#trepuestos2">Repuestos obligatorios CR</a></li>
                    <li><a href="#tcolores">Colores</a></li>
                    <li><a href="#timeis">IMEIs</a></li>
                </ul>
                </asp:PlaceHolder>
                <div id="tmarca">
                    <asp:UpdatePanel runat="server" ID="m" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td width=1>Nombre<asp:RequiredFieldValidator ControlToValidate="TNombre" ErrorMessage="Por favor ingrese un nombre." 
	ID="R4" runat="server" Display="Dynamic" SetFocusOnError="true" ValidationGroup="marca">*</asp:RequiredFieldValidator></td>
                                    <td><asp:TextBox runat="server" ID="TNombre"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>IMEI</td>
                                    <td><asp:TextBox runat="server" ID="TIMEI" AutoPostBack="true"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Probar</td>
                                    <td><asp:TextBox runat="server" ID="TProbarIMEI"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Estado final</td>
                                    <td><asp:TextBox runat="server" ID="TEstadoFinal" AutoPostBack="true"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Probar</td>
                                    <td><asp:TextBox runat="server" ID="TProbarEstadoFinal"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Propiedades</td>
                                    <td><asp:TextBox runat="server" ID="TPropiedades" AutoPostBack="true"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Probar</td>
                                    <td><asp:TextBox runat="server" ID="TProbarPropiedades"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td class="nw">Nombre CRC</td>
                                    <td><asp:TextBox runat="server" ID="TNombreCRC"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td class="tdvt"><asp:HyperLink runat="server" ID="HPoliticas" Text="Políticas"></asp:HyperLink></td>
                                    <td>
                                        <asp:FileUpload runat="server" ID="FPoliticas" />
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td><asp:CheckBox runat="server" ID="CFactura" Text="Factura obligatoria" /></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td><asp:CheckBox runat="server" ID="CRepuesto" Text="Requiere código repuesto" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2"><asp:ValidationSummary runat="server" ValidationGroup="marca" /></td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Button runat="server" ID="BEliminar" Visible="false" CausesValidation="false" Text="Eliminar" OnClick="BEliminar_Click" OnClientClick="return confirm('¿Esta seguro de eliminar esta marca?');" />
                                    </td>
                                    <td align="right"><asp:Button runat="server" ID="BAceptar" 
                                            Text="Aceptar" ValidationGroup="marca" onclick="BAceptar_Click" /> 
                                        <asp:Button runat="server" ID="BCancelar" CausesValidation="false" 
                                            Text="Cancelar" onclick="BCancelar_Click" /></td>
                                </tr>
                            </table>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="BAceptar" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
                <asp:PlaceHolder runat="server" ID="PTabsContenido" Visible="false">
                <div class="hidet" id="tmodelo">
                    <asp:UpdatePanel runat="server" ID="o" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td>Nombre<asp:RequiredFieldValidator ControlToValidate="TModelo" ValidationGroup="modelo" ErrorMessage="Por favor ingrese un nombre." 
	ID="RModelo" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:TextBox runat="server" ID="TModelo"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Referencia comercial</td>
                                    <td><asp:TextBox runat="server" ID="TReferencia"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Referencia prestamo</td>
                                    <td><asp:TextBox runat="server" ID="TRPrestamo"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Referencia Fabricante</td>
                                    <td><asp:TextBox runat="server" ID="TReferencia2"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Referencia CRC</td>
                                    <td><asp:TextBox runat="server" ID="TReferenciaCRC"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Numero parte</td>
                                    <td><asp:TextBox runat="server" ID="TNumeroParte"></asp:TextBox><span>Para SIT Web usar formato <b>DEVICE_CODE;BOARD_CODE;HOST_CODE</b></span></td>
                                </tr>
                                <tr>
                                    <td>Grupo</td>
                                    <td><asp:DropDownList ID="DGrupo" runat="server" DataSourceID="SGrupo" CssClass="anchomaxcombo" 
                                            DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                                            <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:SqlDataSource ID="SGrupo" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=45 AND szReservado IS NULL ORDER BY nombre">
                                        </asp:SqlDataSource></td>
                                </tr>
                                <tr>
                                    <td>Valor<asp:RegularExpressionValidator ControlToValidate="TValor" ValidationExpression="^\$[+-]?[0-9]{1,3}(?:,?[0-9]{3})*(?:\.[0-9]{2})?$" ID="RDecimal" runat="server" 
	                                    ErrorMessage="Por favor ingrese un numero decimal." ValidationGroup="modelo" Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator></td>
                                    <td><asp:TextBox runat="server" ID="TValor" CssClass="dinero"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td><asp:CheckBox runat="server" ID="COculto" Text="Oculto" /></td>
                                </tr>
                                  <tr>
                                      <td colspan="2" class="GridHeader">UNOE</td>
                                  </tr>
                                  <tr>
                                      <td colspan="2" class="tdr tdl tdb">
                                          <div class="panel-body" id="dtags" ng-app="SIT" ng-controller="Tags as tags" ng-init="init('<%= TIdUNOE.ClientID %>', false)">
                                                <asp:TextBox runat="server" ID="TIdUNOE" CssClass="hide" ng-model="TJSON"></asp:TextBox>
                                                <table id="tTags" class="GridView">
                                                    <tr>
                                                        <th></th>
                                                        <th></th>
                                                        <th class="px">ID</th>
                                                        <th style="width: 100%;">Nombre</th>
                                                        <th></th>
                                                    </tr>
                                                    <tr ng-repeat="row in tags">
                                                        <td style="text-align: center"><a class="btn btn-default btn-xs" href="javascript:void(0)" ng-show="$index!=0 && tags[$index].value" ng-click="onUp($index)"><i class="fa fa-arrow-circle-up"></i></a></td>
                                                        <td style="text-align: center"><a class="btn btn-default btn-xs" href="javascript:void(0)" ng-show="$index!=tags.length-1 && tags[$index+1].value" ng-click="onDown($index)"><i class="fa fa-arrow-circle-down"></i></a></td>
                                                        <td><input type="text" ng-change="onChangeKey()" ng-model="row.key" /></td>
                                                        <td><input type="text" ng-change="onChangeKey()" ng-disabled="row.key.length==0" ng-model="row.value" /></td>
                                                        <td style="text-align: center"><a class="btn btn-xs btn-danger" href="javascript:void(0)" dc="1" ng-show="row.key" ng-click="onDelete(row)"><i class="fa fa-trash-o"></i></a></td>
                                                    </tr>
                                                </table>
                                            </div>
                                      </td>
                                  </tr>

                                <tr>
                                    <td colspan="2"><asp:ValidationSummary runat="server" ValidationGroup="modelo" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="right"><asp:Button runat="server" ID="BAceptarM" 
                                            Text="Aceptar" ValidationGroup="modelo" onclick="BAceptarM_Click" /> 
                                        <asp:Button runat="server" ID="BCancelarM" CausesValidation="false" 
                                            Text="Cancelar" onclick="BCancelarM_Click" /></td>
                                </tr>
                            </table>
                            <asp:GridView ID="GModelos" runat="server" AutoGenerateColumns="False" 
                                DataSourceID="SModelos" EmptyDataText="No se encontraron modelos" 
                                DataKeyNames="id" AllowSorting="true" Width="100%"
                                onselectedindexchanged="GModelos_SelectedIndexChanged">
                                <RowStyle CssClass="GridRow"></RowStyle>
                                <FooterStyle CssClass="GridFooter"></FooterStyle>
                                <PagerStyle CssClass="GridPager"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:TemplateField ItemStyle-CssClass="px">
	                                    <ItemTemplate><asp:LinkButton runat="server" ID="S" CssClass="btn btn-success btn-xs" CausesValidation="False" CommandName="Select" ToolTip="Editar"><i class="fa fa-edit"></i></asp:LinkButton></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-CssClass="px">
	                                    <ItemTemplate><asp:LinkButton runat="server" ID="D" CssClass="btn btn-danger btn-xs" CausesValidation="False" CommandName="Delete" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Modelo" DataField="nombre" SortExpression="nombre" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Referencia comercial" DataField="descripcion" SortExpression="descripcion" ItemStyle-Wrap="false" ItemStyle-Width="100%" />
                                    <asp:BoundField HeaderText="Referencia prestamo" DataField="prestamo" SortExpression="prestamo" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Referencia fabricante" DataField="szParametro2" SortExpression="szParametro2" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Grupo" DataField="grupo" SortExpression="grupo" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Valor" DataField="valor" SortExpression="valor" DataFormatString="{0:C0}" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
                                    <asp:TemplateField HeaderText="Oculto" SortExpression="oculto" ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:CheckBox runat="server" ID="C" Checked='<%# Eval("oculto").ToString()=="1" %>' Enabled="false" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                                <asp:SqlDataSource ID="SModelos" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id"
                                    SelectCommand="SELECT shared.id, shared.nombre,shared.descripcion 
                                        ,CAST(shared.extra AS UNSIGNED) AS valor
                                        ,shared.szReservado='-2' AS oculto
                                        ,shared.szParametro1 AS prestamo
                                        ,shared.szParametro2
                                        ,grupo.nombre AS grupo
                                        FROM shared 
                                        LEFT JOIN shared AS grupo ON (grupo.id=shared.parametro2)
                                        WHERE shared.nReservado=13 AND shared.parametro1=@marca AND shared.szReservado!=-1 ORDER BY nombre">
                                    <SelectParameters>
                                        <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <div class="hidet" id="tsintoma">
                    <asp:UpdatePanel runat="server" ID="s" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table style="border-collapse: collapse;">
                                <tr>
                                    <td>Sintoma<asp:RequiredFieldValidator ControlToValidate="TSintoma" ErrorMessage="Por favor ingrese un sintoma." ValidationGroup="sintoma"
	    ID="R2" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:TextBox runat="server" ID="TSintoma"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Descripcion</td>
                                    <td><asp:TextBox runat="server" ID="TDescripcion"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Descripcion 2</td>
                                    <td><asp:TextBox runat="server" ID="TDescripcion2"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Codigo fabricante</td>
                                    <td><asp:TextBox runat="server" ID="TSintomaFabricante"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td><asp:CheckBox runat="server" ID="CSintomaBarra" Text="Usar en Barra" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" class="GridHeader">Códigos de reparación</td>
                                </tr>
                                <tr>
                                    <td colspan="2" class="tda">
                                        <div class="chklist">
                                            <asp:CheckBoxList runat="server" ID="CCodigos" DataSourceID="SCodigos" DataTextField="completo" DataValueField="id">
                                            </asp:CheckBoxList>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" class="GridHeader">Códigos de falla</td>
                                </tr>
                                <tr>
                                    <td colspan="2" class="tda">
                                        <div class="chklist">
                                            <asp:CheckBoxList runat="server" ID="CFallas" DataSourceID="SFalla" DataTextField="completo" DataValueField="id">
                                            </asp:CheckBoxList>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2"><asp:ValidationSummary runat="server" ValidationGroup="sintoma" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="right"><asp:Button runat="server" ID="BAceptarS" Text="Aceptar" ValidationGroup="sintoma" onclick="BAceptarS_Click" /> 
                                        <asp:Button runat="server" ID="BCancelarS" CausesValidation="false" 
                                            Text="Cancelar" onclick="BCancelarS_Click" /></td>
                                </tr>
                            </table>
                            <asp:GridView ID="GSintomas" runat="server" AutoGenerateColumns="False" 
                                DataSourceID="SSintomas" EmptyDataText="No se encontraron sintomas" 
                                DataKeyNames="id" AllowSorting="true" 
                                onselectedindexchanged="GSintomas_SelectedIndexChanged">
                                <RowStyle CssClass="GridRow"></RowStyle>
                                <FooterStyle CssClass="GridFooter"></FooterStyle>
                                <PagerStyle CssClass="GridPager"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:TemplateField ItemStyle-CssClass="px">
	                                    <ItemTemplate><asp:LinkButton runat="server" ID="S" CssClass="btn btn-success btn-xs" CausesValidation="False" CommandName="Select" ToolTip="Editar"><i class="fa fa-edit"></i></asp:LinkButton></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-CssClass="px">
	                                    <ItemTemplate><asp:LinkButton runat="server" ID="D" CssClass="btn btn-danger btn-xs" CausesValidation="False" CommandName="Delete" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Sintoma" DataField="nombre" SortExpression="nombre" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Descripción" DataField="descripcion" SortExpression="descripcion" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Descripción 2" DataField="extra" SortExpression="extra" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Código Fabricante" DataField="szParametro3" SortExpression="szParametro3" ItemStyle-Wrap="false" />
                                    <asp:TemplateField HeaderText="Barra" SortExpression="parametro2">
                                        <ItemTemplate>
                                            <asp:CheckBox runat="server" ID="C" Checked='<%# Eval("parametro2")!=DBNull.Value %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                                <asp:SqlDataSource ID="SSintomas" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id"
                                    SelectCommand="SELECT id, nombre,descripcion 
                                        ,extra,szParametro3,parametro2
                                        FROM shared WHERE nReservado=7 AND szReservado=@marca AND (szReservado!=-1 OR szReservado IS NULL) ORDER BY nombre">
                                    <SelectParameters>
                                        <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                
                <div class="hidet" id="tfallas">
                    <asp:UpdatePanel runat="server" ID="UF" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td>Código falla<asp:RequiredFieldValidator ControlToValidate="TFalla" ValidationGroup="falla" ErrorMessage="Por favor ingrese un código de falla." 
	                                    ID="R13" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:TextBox runat="server" ID="TFalla"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Descripción</td>
                                    <td><asp:TextBox runat="server" ID="TDFalla"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td><asp:CheckBox runat="server" ID="CFallaBarra" Text="Usar en Barra" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2"><asp:ValidationSummary ID="V5" runat="server" ValidationGroup="falla" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="right"><asp:Button runat="server" ID="BAceptarF" 
                                            Text="Aceptar" ValidationGroup="falla" onclick="BAceptarF_Click" /> 
                                        <asp:Button runat="server" ID="BCancelarF" CausesValidation="false" 
                                            Text="Cancelar" onclick="BCancelarF_Click" /></td>
                                </tr>
                            </table>
                            <asp:GridView ID="GFalla" runat="server" AutoGenerateColumns="False" 
                                DataSourceID="SFalla" EmptyDataText="No se encontraron códigos de falla" 
                                DataKeyNames="id" AllowSorting="true" Width="100%"
                                onselectedindexchanged="GFalla_SelectedIndexChanged">
                                <RowStyle CssClass="GridRow"></RowStyle>
                                <FooterStyle CssClass="GridFooter"></FooterStyle>
                                <PagerStyle CssClass="GridPager"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:TemplateField ItemStyle-CssClass="px">
	                                    <ItemTemplate><asp:LinkButton runat="server" ID="S" CssClass="btn btn-success btn-xs" CausesValidation="False" CommandName="Select" ToolTip="Editar"><i class="fa fa-edit"></i></asp:LinkButton></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-CssClass="px">
	                                    <ItemTemplate><asp:LinkButton runat="server" ID="D" CssClass="btn btn-danger btn-xs" CausesValidation="False" CommandName="Delete" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Código" DataField="nombre" SortExpression="nombre" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Descripción" DataField="descripcion" SortExpression="descripcion" ItemStyle-Wrap="false" ItemStyle-Width="100%" />
                                    <asp:TemplateField HeaderText="Barra" SortExpression="parametro2">
                                        <ItemTemplate>
                                            <asp:CheckBox runat="server" ID="C" Checked='<%# Eval("parametro2")!=DBNull.Value %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                                <asp:SqlDataSource ID="SFalla" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id"
                                    SelectCommand="SELECT id, nombre,descripcion
                                        ,CONCAT(shared.nombre, ' - ', shared.descripcion) AS completo,parametro2
                                        FROM shared WHERE nReservado=39 AND parametro1=@marca AND (szReservado!=-1 OR szReservado IS NULL) ORDER BY nombre">
                                    <SelectParameters>
                                        <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                
                <div class="hidet" id="tcodigos">
                    <asp:UpdatePanel runat="server" ID="c" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table style="border-collapse: collapse;">
                                <tr>
                                    <td>Código<asp:RequiredFieldValidator ControlToValidate="TCodigo" ErrorMessage="Por favor ingrese un código." ValidationGroup="codigo"
	        ID="R3" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:TextBox runat="server" ID="TCodigo"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Descripción</td>
                                    <td><asp:TextBox runat="server" ID="TCDescripcion"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Código de servicio</td>
                                    <td class="nw"><asp:TextBox runat="server" ID="TCCodigo"></asp:TextBox></td>
                                    <td>failure_code Alcatel</td>
                                </tr>
                                <tr>
                                    <td>Código de falla</td>
                                    <td><asp:TextBox runat="server" ID="TCodigoFalla"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Nivel</td>
                                    <td><asp:TextBox runat="server" ID="TCNivel" CssClass="entero"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td><asp:CheckBox runat="server" ID="CReparacionBarra" Text="Usar en Barra" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" class="GridHeader">Estados finales</td>
                                </tr>
                                <tr>
                                    <td colspan="2" class="tda">
                                        <asp:CheckBoxList runat="server" ID="CEstadosFinales" DataSourceID="SEstado" DataTextField="nombre" DataValueField="id">
                                        </asp:CheckBoxList>
                                        <asp:SqlDataSource ID="SEstado" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT nombre,id FROM shared WHERE 
                                                    nReservado=14  
                                                    AND (szReservado NOT LIKE -1 OR szReservado IS NULL) 
                                                    ORDER BY nombre">
                                        </asp:SqlDataSource>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" class="GridHeader">Repuestos <input type="text" id="ivariable" placeholder="Filtro" style="float:right" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" class="tda">
                                        <div class="chklist">
                                            <asp:CheckBoxList runat="server" ID="CRepuestos" DataSourceID="STRepuestos" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                                                <asp:ListItem Text="(Ninguno)" Value="-1"></asp:ListItem>
                                            </asp:CheckBoxList>
                                        </div>
                                        <asp:SqlDataSource ID="STRepuestos" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT id,CONCAT(nombre, ' - ', descripcion) AS nombre 
                                                            FROM items 
                                                            WHERE (costo IS NULL OR costo!=1) 
                                                            AND nReservado=@marca 
                                                            AND (szReservado IS NULL OR szReservado!=-1)
                                                            ORDER BY nombre">
                                            <SelectParameters>
                                                <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                            </SelectParameters>
                                        </asp:SqlDataSource>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2"><asp:ValidationSummary runat="server" ValidationGroup="codigo" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="right"><asp:Button runat="server" ID="BAceptarC" Text="Aceptar" ValidationGroup="codigo" onclick="BAceptarC_Click" /> 
                                        <asp:Button runat="server" ID="BCancelarC" CausesValidation="false" Text="Cancelar" onclick="BCancelarC_Click" /></td>
                                </tr>
                            </table>
                            <asp:GridView ID="GCodigos" runat="server" AutoGenerateColumns="False" 
                                DataSourceID="SCodigos" EmptyDataText="No se encontraron codigos" 
                                DataKeyNames="id" AllowSorting="true" Width="100%"
                                onselectedindexchanged="GCodigos_SelectedIndexChanged">
                                <RowStyle CssClass="GridRow"></RowStyle>
                                <FooterStyle CssClass="GridFooter"></FooterStyle>
                                <PagerStyle CssClass="GridPager"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:TemplateField ItemStyle-CssClass="px">
	                                    <ItemTemplate><asp:LinkButton runat="server" ID="S" CssClass="btn btn-success btn-xs" CausesValidation="False" CommandName="Select" ToolTip="Editar"><i class="fa fa-edit"></i></asp:LinkButton></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-CssClass="px">
	                                    <ItemTemplate><asp:LinkButton runat="server" ID="D" CssClass="btn btn-danger btn-xs" CausesValidation="False" CommandName="Delete" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Código" DataField="nombre" SortExpression="nombre" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Descripción" DataField="descripcion" SortExpression="descripcion" ItemStyle-Wrap="false" ItemStyle-Width="100%" />
                                    <asp:BoundField HeaderText="Nivel de reparación" DataField="nivel" SortExpression="nivel" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
                                    <asp:BoundField HeaderText="Código de servicio" DataField="extra" SortExpression="extra" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Código de falla" DataField="szParametro3" SortExpression="szParametro3" ItemStyle-Wrap="false" />
                                    <asp:TemplateField HeaderText="Barra" SortExpression="parametro2">
                                        <ItemTemplate>
                                            <asp:CheckBox runat="server" ID="C" Checked='<%# Eval("parametro2")!=DBNull.Value %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                                <asp:SqlDataSource ID="SCodigos" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id"
                                    SelectCommand="SELECT shared.id
                                        ,SUBSTRING_INDEX(shared.descripcion, '?', 1) AS descripcion
                                        ,IF(LOCATE('?',shared.descripcion)=0, '', SUBSTRING_INDEX(shared.descripcion, '?', -1)) AS nivel
                                        ,CONCAT(shared.nombre, ' - ',SUBSTRING_INDEX(shared.descripcion, '?', 1)) AS completo
                                        ,shared.nombre
                                        ,shared.extra
                                        ,shared.szParametro3
                                        ,estadof.nombre AS estadof
                                        ,shared.parametro2
                                        FROM shared 
                                        LEFT JOIN shared AS estadof ON (estadof.id=shared.parametro2)
                                        WHERE shared.nReservado=8 AND shared.szReservado=@marca AND (shared.szReservado!=-1 OR shared.szReservado IS NULL) ORDER BY nombre">
                                    <SelectParameters>
                                        <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <div class="hidet" id="testadosf">
                    <asp:UpdatePanel runat="server" ID="e" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td>Estado final<asp:RequiredFieldValidator ControlToValidate="DEEstadoF" ErrorMessage="Por favor seleccione un estado."  ValidationGroup="estado"
	ID="R5" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:DropDownList ID="DEEstadoF" runat="server" DataSourceID="SEstado" CssClass="amc" AppendDataBoundItems="true"
                                            DataTextField="nombre" DataValueField="id">
                                            <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                                        </asp:DropDownList></td>
                                </tr>
                                <tr>
                                    <td>Parametros</td>
                                    <td><asp:TextBox runat="server" ID="TEParametros" AutoPostBack="true"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Probar</td>
                                    <td><asp:TextBox runat="server" ID="TEPruebaParametros"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Fotos obligatorias<asp:RegularExpressionValidator ControlToValidate="TFotos" ValidationGroup="estado" ValidationExpression="^[0-9]+$" ID="REntero" runat="server" 
	                                    ErrorMessage="Por favor ingrese un numero entero." Display="Dynamic" SetFocusOnError="True">*</asp:RegularExpressionValidator></td>
                                    <td><asp:TextBox runat="server" ID="TFotos" CssClass="entero"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td><asp:CheckBox runat="server" ID="CEFactura" Text="Requiere factura" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2"><asp:ValidationSummary runat="server" ValidationGroup="estado" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="right"><asp:Button runat="server" ID="BAceptarE" Text="Aceptar" ValidationGroup="estado" onclick="BAceptarE_Click" /> 
                                        <asp:Button runat="server" ID="BCancelarE" CausesValidation="false" Text="Cancelar" onclick="BCancelarE_Click" /></td>
                                </tr>
                            </table>
                            <asp:GridView ID="GEstados" runat="server" AutoGenerateColumns="False" 
                                DataSourceID="SEstados" EmptyDataText="No se encontraron codigos" 
                                DataKeyNames="id" AllowSorting="true" 
                                onselectedindexchanged="GEstados_SelectedIndexChanged">
                                <RowStyle CssClass="GridRow"></RowStyle>
                                <FooterStyle CssClass="GridFooter"></FooterStyle>
                                <PagerStyle CssClass="GridPager"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:TemplateField ItemStyle-CssClass="px">
	                                    <ItemTemplate><asp:LinkButton runat="server" ID="S" CssClass="btn btn-success btn-xs" CausesValidation="False" CommandName="Select" ToolTip="Editar"><i class="fa fa-edit"></i></asp:LinkButton></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-CssClass="px">
	                                    <ItemTemplate><asp:LinkButton runat="server" ID="D" CssClass="btn btn-danger btn-xs" CausesValidation="False" CommandName="Delete" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Estado final" DataField="nombre" SortExpression="nombre" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Parametros" DataField="descripcion" SortExpression="descripcion" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Fotos" DataField="fotos" SortExpression="fotos" ItemStyle-HorizontalAlign="Right" />
                                    <asp:TemplateField HeaderText="Requiere factura" SortExpression="oculto">
                                        <ItemTemplate>
                                            <asp:CheckBox runat="server" ID="C" Checked='<%# Eval("factura").ToString()=="1" %>' Enabled="false" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                                <asp:SqlDataSource ID="SEstados" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id"
                                    SelectCommand="SELECT shared.id
                                        ,shared.descripcion
                                        ,shared.parametro2 AS fotos
                                        ,estadof.nombre AS nombre
                                        ,shared.parametro1 AS factura
                                        FROM shared 
                                        LEFT JOIN shared AS estadof ON (estadof.id=shared.nombre)
                                        WHERE shared.nReservado=21 AND shared.szReservado=@marca AND (shared.szReservado!=-1 OR shared.szReservado IS NULL) ORDER BY nombre">
                                    <SelectParameters>
                                        <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <div class="hidet" id="trepuestos">
                    <asp:UpdatePanel runat="server" ID="r" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td>Modelo<asp:RequiredFieldValidator ControlToValidate="DModelos" ErrorMessage="Por favor seleccione un modelo." ValidationGroup="repuestos"
	ID="R6" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:DropDownList ID="DModelos" runat="server" DataSourceID="SModelo" CssClass="amc" 
                                            DataTextField="nombre" DataValueField="id" AutoPostBack="true">
                                        </asp:DropDownList>
                                        <asp:SqlDataSource ID="SModelo" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=13 AND parametro1=@marca AND (szReservado IS NULL OR szReservado NOT IN ('-1','-2')) ORDER BY nombre">
                                            <SelectParameters>
                                                <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                            </SelectParameters>
                                        </asp:SqlDataSource></td>
                                </tr>
                                <tr>
                                    <td>Repuesto<asp:RequiredFieldValidator ControlToValidate="DRepuesto" ErrorMessage="Por favor seleccione un modelo."  ValidationGroup="repuestos"
	ID="R7" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:DropDownList ID="DRepuesto" runat="server" DataSourceID="SRepuesto" CssClass="amc" 
                                            DataTextField="nombre" DataValueField="id">
                                        </asp:DropDownList>
                                        <asp:SqlDataSource ID="SRepuesto" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT id,CONCAT(nombre, ' - ', descripcion) AS nombre 
                                                            FROM items 
                                                            WHERE (costo IS NULL OR costo!=1) 
                                                            AND nReservado=@marca 
                                                            AND FIND_IN_SET(@modelo,szReservado)!=0
                                                            ORDER BY nombre">
                                            <SelectParameters>
                                                <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                                <asp:ControlParameter ControlID="DModelos" Name="modelo" PropertyName="SelectedValue" />
                                            </SelectParameters>
                                        </asp:SqlDataSource></td>
                                </tr>
                                <tr>
                                    <td>Obligatorio<asp:RequiredFieldValidator ControlToValidate="DObligatorio" ErrorMessage="Por favor seleccione un repuesto."  ValidationGroup="repuestos"
	ID="R8" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:DropDownList ID="DObligatorio" runat="server" DataSourceID="SRepuesto" CssClass="amc" 
                                            DataTextField="nombre" DataValueField="id">
                                        </asp:DropDownList>
                                        <asp:SqlDataSource ID="SObligatorio" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT id,CONCAT(nombre, ' - ', descripcion) AS nombre 
                                                            FROM items 
                                                            WHERE (costo IS NULL OR costo!=1) 
                                                            AND nReservado=@marca 
                                                            AND FIND_IN_SET(@modelo,szReservado)!=0
                                                            ORDER BY nombre">
                                            <SelectParameters>
                                                <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                                <asp:ControlParameter ControlID="DModelos" Name="modelo" PropertyName="SelectedValue" />
                                            </SelectParameters>
                                        </asp:SqlDataSource></td>
                                </tr>
                                <tr>
                                    <td colspan="2"><asp:ValidationSummary runat="server" ValidationGroup="repuestos" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="right"><asp:Button runat="server" ID="BAceptarR" Text="Aceptar" ValidationGroup="repuestos" onclick="BAceptarR_Click" /> 
                                        <asp:Button runat="server" ID="BCancelarR" CausesValidation="false" Text="Cancelar" onclick="BCancelarR_Click" /></td>
                                </tr>
                            </table>
                            <asp:GridView ID="GRepuestos" runat="server" AutoGenerateColumns="False" 
                                DataSourceID="SRepuestos" EmptyDataText="No se encontraron repuestos" 
                                DataKeyNames="id" AllowSorting="true" 
                                onselectedindexchanged="GRepuestos_SelectedIndexChanged">
                                <RowStyle CssClass="GridRow"></RowStyle>
                                <FooterStyle CssClass="GridFooter"></FooterStyle>
                                <PagerStyle CssClass="GridPager"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:TemplateField ItemStyle-CssClass="px">
	                                    <ItemTemplate><asp:LinkButton runat="server" ID="S" CssClass="btn btn-success btn-xs" CausesValidation="False" CommandName="Select" ToolTip="Editar"><i class="fa fa-edit"></i></asp:LinkButton></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-CssClass="px">
	                                    <ItemTemplate><asp:LinkButton runat="server" ID="D" CssClass="btn btn-danger btn-xs" CausesValidation="False" CommandName="Delete" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Modelo" DataField="modelo" SortExpression="modelo" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Repuesto" DataField="repuesto" SortExpression="repuesto" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Obligatorio" DataField="obligatorio" SortExpression="obligatorio" ItemStyle-Wrap="false" />
                                </Columns>
                            </asp:GridView>
                                <asp:SqlDataSource ID="SRepuestos" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id"
                                    SelectCommand="SELECT shared.id
                                        ,modelo.nombre AS modelo
                                        ,repuesto.nombre AS repuesto
                                        ,obligatorio.nombre AS obligatorio
                                        FROM shared 
                                        LEFT JOIN shared AS modelo ON (modelo.id=shared.nombre)
                                        LEFT JOIN items AS repuesto ON (repuesto.id=shared.descripcion)
                                        LEFT JOIN items AS obligatorio ON (obligatorio.id=shared.extra)
                                        WHERE shared.nReservado=29 AND shared.parametro1=@marca AND (shared.szReservado!=-1 OR shared.szReservado IS NULL) ORDER BY modelo">
                                    <SelectParameters>
                                        <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <div class="hidet" id="trepuestos2">
                    <asp:UpdatePanel runat="server" ID="U2" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td>Modelo<asp:RequiredFieldValidator ControlToValidate="DModelos2" ErrorMessage="Por favor seleccione un modelo." ValidationGroup="repuestos2"
	ID="R21" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:DropDownList ID="DModelos2" runat="server" DataSourceID="SModelo2" CssClass="amc" 
                                            DataTextField="nombre" DataValueField="id" AutoPostBack="true">
                                        </asp:DropDownList>
                                        <asp:SqlDataSource ID="SModelo2" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=13 AND parametro1=@marca AND (szReservado IS NULL OR szReservado NOT IN ('-1','-2')) ORDER BY nombre">
                                            <SelectParameters>
                                                <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                            </SelectParameters>
                                        </asp:SqlDataSource></td>
                                </tr>
                                <tr>
                                    <td>Código de reparación<asp:RequiredFieldValidator ControlToValidate="DCReparacion2" ErrorMessage="Por favor seleccione un estado final."  ValidationGroup="repuestos2"
	ID="R22" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:DropDownList ID="DCReparacion2" runat="server" DataSourceID="SCodigos" CssClass="amc" 
                                            DataTextField="completo" DataValueField="id" AppendDataBoundItems="true">
                                            <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                                        </asp:DropDownList></td>
                                </tr>
                                <tr>
                                    <td>Repuesto obligatorio<asp:RequiredFieldValidator ControlToValidate="DObligatorio2" ErrorMessage="Por favor seleccione un repuesto."  ValidationGroup="repuestos2"
	ID="R23" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:DropDownList ID="DObligatorio2" runat="server" DataSourceID="SRepuesto3" CssClass="amc" 
                                            DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                                            <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:SqlDataSource ID="SRepuesto3" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                            SelectCommand="SELECT id,CONCAT(nombre, ' - ', descripcion) AS nombre 
                                                            FROM items 
                                                            WHERE (costo IS NULL OR costo!=1) 
                                                            AND nReservado=@marca 
                                                            AND FIND_IN_SET(@modelo,szReservado)!=0
                                                            ORDER BY nombre">
                                            <SelectParameters>
                                                <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                                <asp:ControlParameter ControlID="DModelos2" Name="modelo" PropertyName="SelectedValue" />
                                            </SelectParameters>
                                        </asp:SqlDataSource></td>
                                </tr>
                                <tr>
                                    <td colspan="2"><asp:ValidationSummary runat="server" ValidationGroup="repuestos2" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="right"><asp:Button runat="server" ID="BAceptarR2" Text="Aceptar" ValidationGroup="repuestos2" onclick="BAceptarR2_Click" /> 
                                        <asp:Button runat="server" ID="BCancelarR2" CausesValidation="false" Text="Cancelar" onclick="BCancelarR2_Click" /></td>
                                </tr>
                            </table>
                            <asp:GridView ID="GRepuestos2" runat="server" AutoGenerateColumns="False" 
                                DataSourceID="SRepuestos2" EmptyDataText="No se encontraron repuestos" 
                                DataKeyNames="id" AllowSorting="true"  Width="100%"
                                onselectedindexchanged="GRepuestos2_SelectedIndexChanged">
                                <RowStyle CssClass="GridRow"></RowStyle>
                                <FooterStyle CssClass="GridFooter"></FooterStyle>
                                <PagerStyle CssClass="GridPager"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:TemplateField ItemStyle-CssClass="px">
	                                    <ItemTemplate><asp:LinkButton runat="server" ID="S" CssClass="btn btn-success btn-xs" CausesValidation="False" CommandName="Select" ToolTip="Editar"><i class="fa fa-edit"></i></asp:LinkButton></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-CssClass="px">
	                                    <ItemTemplate><asp:LinkButton runat="server" ID="D" CssClass="btn btn-danger btn-xs" CausesValidation="False" CommandName="Delete" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Modelo" DataField="modelo" SortExpression="modelo" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Código" DataField="codigo" SortExpression="codigo" ItemStyle-Width="100%" />
                                    <asp:BoundField HeaderText="Obligatorio" DataField="obligatorio" SortExpression="obligatorio" ItemStyle-Wrap="false" />
                                </Columns>
                            </asp:GridView>
                                <asp:SqlDataSource ID="SRepuestos2" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id"
                                    SelectCommand="SELECT shared.id
                                        ,modelo.nombre AS modelo
                                        ,CONCAT(codigo.nombre, ' - ',SUBSTRING_INDEX(codigo.descripcion, '?', 1)) AS codigo
                                        ,obligatorio.nombre AS obligatorio
                                        FROM shared 
                                        LEFT JOIN shared AS modelo ON (modelo.id=shared.nombre)
                                        LEFT JOIN shared AS codigo ON (codigo.id=shared.descripcion)
                                        LEFT JOIN items AS obligatorio ON (obligatorio.id=shared.extra)
                                        WHERE shared.nReservado=47 AND shared.parametro1=@marca AND (shared.szReservado!=-1 OR shared.szReservado IS NULL) ORDER BY modelo">
                                    <SelectParameters>
                                        <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <div class="hidet" id="tcolores">
                    <asp:UpdatePanel runat="server" ID="l" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td>Modelo<asp:RequiredFieldValidator ControlToValidate="DCModelo" ErrorMessage="Por favor seleccione un modelo." ValidationGroup="colores"
	ID="R9" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:DropDownList ID="DCModelo" runat="server" DataSourceID="SModelo" CssClass="amc" 
                                            DataTextField="nombre" DataValueField="id">
                                        </asp:DropDownList></td>
                                </tr>
                                <tr>
                                    <td>Color<asp:RequiredFieldValidator ControlToValidate="TColor" ErrorMessage="Por favor ingrese un color." ValidationGroup="colores"
	ID="R10" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:TextBox runat="server" ID="TColor"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Referencia fabricante</td>
                                    <td><asp:TextBox runat="server" ID="TReferenciaColor"></asp:TextBox></td>
                                    <td>Para SIT Web usar formato DEVICE_CODE;HOST_CODE</td>
                                </tr>
                                <tr>
                                    <td colspan="2"><asp:ValidationSummary runat="server" ValidationGroup="colores" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="right"><asp:Button runat="server" ID="BAceptarL" Text="Aceptar" ValidationGroup="colores" onclick="BAceptarL_Click" /> 
                                        <asp:Button runat="server" ID="BCancelarL" CausesValidation="false" Text="Cancelar" onclick="BCancelarL_Click" /></td>
                                </tr>
                            </table>
                            <asp:GridView ID="GColores" runat="server" AutoGenerateColumns="False" 
                                DataSourceID="SColores" EmptyDataText="No se encontraron colores" 
                                DataKeyNames="id" AllowSorting="true" 
                                onselectedindexchanged="GColores_SelectedIndexChanged">
                                <RowStyle CssClass="GridRow"></RowStyle>
                                <FooterStyle CssClass="GridFooter"></FooterStyle>
                                <PagerStyle CssClass="GridPager"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:TemplateField ItemStyle-CssClass="px">
	                                    <ItemTemplate><asp:LinkButton runat="server" ID="S" CssClass="btn btn-success btn-xs" CausesValidation="False" CommandName="Select" ToolTip="Editar"><i class="fa fa-edit"></i></asp:LinkButton></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-CssClass="px">
	                                    <ItemTemplate><asp:LinkButton runat="server" ID="D" CssClass="btn btn-danger btn-xs" CausesValidation="False" CommandName="Delete" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Modelo" DataField="modelo" SortExpression="modelo" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Color" DataField="color" SortExpression="color" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Referencia" DataField="szParametro1" SortExpression="szParametro1" ItemStyle-Wrap="false" />
                                </Columns>
                            </asp:GridView>
                                <asp:SqlDataSource ID="SColores" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id"
                                    SelectCommand="SELECT shared.id
                                        ,modelo.nombre AS modelo
                                        ,shared.descripcion AS color
                                        ,shared.szParametro1
                                        FROM shared 
                                        LEFT JOIN shared AS modelo ON (modelo.id=shared.nombre)
                                        WHERE shared.nReservado=30 AND shared.parametro1=@marca AND (shared.szReservado!=-1 OR shared.szReservado IS NULL) ORDER BY modelo">
                                    <SelectParameters>
                                        <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <div class="hidet" id="timeis">
                    <asp:UpdatePanel runat="server" ID="i" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td>Modelo<asp:RequiredFieldValidator ControlToValidate="DIModelo" ErrorMessage="Por favor seleccione un modelo." ValidationGroup="imei"
	ID="R11" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:DropDownList ID="DIModelo" runat="server" DataSourceID="SModelo" CssClass="amc" DataTextField="nombre" DataValueField="id">
                                        </asp:DropDownList></td>
                                </tr>
                                <tr>
                                    <td>Patrón IMEI<asp:RequiredFieldValidator ControlToValidate="TIMEI2" ErrorMessage="Por favor ingrese un patrón." ValidationGroup="imei"
	ID="R12" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                    <td><asp:TextBox runat="server" ID="TIMEI2"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Probar</td>
                                    <td><asp:TextBox runat="server" ID="TProbarIMEI2"></asp:TextBox></td>
                                    <td id="resultado"></td>
                                </tr>
                                <tr>
                                    <td colspan="2"><asp:ValidationSummary runat="server" ValidationGroup="imei" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="right"><asp:Button runat="server" ID="BAceptarI" Text="Aceptar" ValidationGroup="imei" onclick="BAceptarI_Click" /> 
                                        <asp:Button runat="server" ID="BCancelarI" CausesValidation="false" Text="Cancelar" onclick="BCancelarI_Click" /></td>
                                </tr>
                            </table>
                            <asp:GridView ID="GIMEIs" runat="server" AutoGenerateColumns="False" 
                                DataSourceID="SIMEIs" EmptyDataText="No se encontraron imeis" 
                                DataKeyNames="id" AllowSorting="true" AllowPaging="true" PageSize="50"
                                onselectedindexchanged="GIMEIs_SelectedIndexChanged">
                                <RowStyle CssClass="GridRow"></RowStyle>
                                <FooterStyle CssClass="GridFooter"></FooterStyle>
                                <PagerStyle CssClass="GridPager"></PagerStyle>
                                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                                <Columns>
		                            <asp:TemplateField ItemStyle-CssClass="px">
	                                    <ItemTemplate><asp:LinkButton runat="server" ID="S" CssClass="btn btn-success btn-xs" CausesValidation="False" CommandName="Select" ToolTip="Editar"><i class="fa fa-edit"></i></asp:LinkButton></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-CssClass="px">
	                                    <ItemTemplate><asp:LinkButton runat="server" ID="D" CssClass="btn btn-danger btn-xs" CausesValidation="False" CommandName="Delete" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Modelo" DataField="modelo" SortExpression="modelo" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Patrón" DataField="patron" SortExpression="patron" ItemStyle-Wrap="false" />
                                </Columns>
                            </asp:GridView>
                                <asp:SqlDataSource ID="SIMEIs" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                    DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id"
                                    SelectCommand="SELECT shared.id
                                        ,modelo.nombre AS modelo
                                        ,shared.nombre AS patron
                                        FROM shared 
                                        LEFT JOIN shared AS modelo ON (modelo.id=shared.parametro1)
                                        WHERE shared.nReservado=28 AND modelo.parametro1=@marca AND (shared.szReservado!=-1 OR shared.szReservado IS NULL) ORDER BY modelo">
                                    <SelectParameters>
                                        <asp:ControlParameter ControlID="LMarcas" Name="marca" PropertyName="SelectedValue" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                </asp:PlaceHolder>
            </div>
            <asp:UpdatePanel runat="server" UpdateMode="Always">
                <ContentTemplate>
                    <asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label>
                </ContentTemplate>
            </asp:UpdatePanel>
        </td>
    </tr>
</table>
</asp:Content>