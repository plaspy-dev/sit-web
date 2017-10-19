<%@ Page Title="Parámetros" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="administrador_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <%: Styles.Render("~/css/jms") %>
    <%: Scripts.Render("~/js/jms") %>
    <%= SDG.Componentes.HtmlUtil.RenderScript("~/js/angular-1.5.3.min.js") %>
    <script type="text/javascript">
        $(function () {
            $("#<%=LModelos.ClientID %>").multiselect({
                noneSelectedText: "(Ninguno)",
                checkAllText: "Todos",
                uncheckAllText: "Ninguno",
                selectedText: "# seleccionados"
            }).multiselectfilter({ label: "", placeholder: "Buscar", width: "40" });

            $("#<%=TNombre.ClientID %>").autocomplete({
                source: function (request, response) {
                    $.ajax({
                        url: "../webservices/servicios.asmx/GetParametros",
                        data: "{ 'q': '" + request.term + "', 't':<%= HTipo.Value %> }",
                    dataType: "json",
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        dataFilter: function (data) { return data; },
                        success: function (data) {
                        response($.map(data.d, function (item) {
                            return {
                                value: item.value, label: item.item
                                }
                        }))
                        },
                        error: function (XMLHttpRequest, textStatus, errorThrown) {
                        alert(textStatus);
                    }
                });
                },
                minLength: 3,
                select: function (event, ui) {
                    $.goURL("tipo=<%= HTipo.Value %>&id=" + ui.item.value);
                return false;
            }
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
                    if (elements[i].t)
                            $scope.TSolicitante = elements[i].n;
                        else $scope.tags.push({ key: elements[i].i, value: elements[i].n, repuesto: elements[i].r, requisicion: elements[i].re });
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
                if ($scope.tags[i].requisicion)
                    info.re = true;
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
                if ($scope.TSolicitante)
                    elements.push({ n: $scope.TSolicitante, t: 1 });
                if (emptyRow==-1)
                    $scope.tags.push({ key: '', value: '' });
                $scope.TJSON = $.isEmptyObject(elements) ? "" : JSON.stringify(elements);
            }

            $scope.onChangeKey();
        }]);
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <asp:Panel ID="Panel1" runat="server" DefaultButton="BAceptar">
    <table width="100%" border="0">
  <tr>
    <td valign="top" class="px">
        <asp:TreeView ID="TTipo" runat="server"  ImageSet="Arrows" >
            <ParentNodeStyle Font-Bold="False" />
            <HoverNodeStyle Font-Underline="True" ForeColor="#5555DD" />
            <SelectedNodeStyle Font-Underline="True" ForeColor="#5555DD" 
                HorizontalPadding="0px" VerticalPadding="0px" />
            <NodeStyle/>
        </asp:TreeView>
        <br />
      </td>
    <td valign="top"><table width="100%" border="0">
      <tr>
        <td align="left" class="GridHeader">
            <asp:Label ID="LTipo" runat="server"></asp:Label>
          </td>
      </tr>
      <tr>
        <td>
        <table border="0" style="border-collapse: collapse;">
          <tr>
            <td><asp:Label runat="server" Text="Nombre" ID="LNombre"></asp:Label></td>
            <td>
                <asp:TextBox ID="TNombre" runat="server"></asp:TextBox>
                <asp:DropDownList ID="DModelo" runat="server" DataSourceID="SModelo" Visible="false"  DataTextField="nombre" DataValueField="id">
                </asp:DropDownList>
                <asp:SqlDataSource ID="SModelo" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=13 AND (szReservado IS NULL OR szReservado NOT IN ('-1','-2')) ORDER BY nombre">
                </asp:SqlDataSource>
              </td>
            <td>
                <asp:RequiredFieldValidator ID="RNombre" runat="server" 
                    ControlToValidate="TNombre" Display="Dynamic" 
                    ErrorMessage="Por favor ingrese un nombre." SetFocusOnError="True"></asp:RequiredFieldValidator>
              </td>
          </tr>
          <asp:PlaceHolder runat="server" ID="PRegional" Visible="false">
          <tr>
            <td><asp:Label runat="server" ID="LRegional" Text="Regional"></asp:Label></td>
            <td><asp:DropDownList ID="DCAC" runat="server" DataSourceID="SCAC" CssClass="amc" AppendDataBoundItems="true"
                DataTextField="nombre" DataValueField="id">
                <asp:ListItem Value="" Text="(Ninguno)"></asp:ListItem>
            </asp:DropDownList>
            <asp:SqlDataSource ID="SCAC" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=@nReservado AND (szReservado IS NULL OR szReservado LIKE 'R%') AND (extra IS NULL OR extra!=-1) ORDER BY nombre">
                <SelectParameters>
                    <asp:Parameter Name="nReservado" DefaultValue="0" />
                </SelectParameters>
            </asp:SqlDataSource></td>
          </tr>
          </asp:PlaceHolder>
          <tr>
            <td><asp:Label runat="server" Text="Descripción" ID="LDescripcion"></asp:Label></td>
            <td>
                <asp:TextBox ID="TDescripcion" runat="server"></asp:TextBox>
                <asp:DropDownList ID="DCiudad" runat="server" DataSourceID="SCiudad" CssClass="amc" DataTextField="nombre" DataValueField="id" Visible="false"></asp:DropDownList>
                <asp:SqlDataSource ID="SCiudad" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=1 AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre">
                </asp:SqlDataSource>
                <asp:DropDownList ID="DReemplazo" runat="server" DataSourceID="SModelo" Visible="false" DataTextField="nombre" DataValueField="id">
                </asp:DropDownList>
              </td>
            <td align="right">
              </td>
          </tr>
          <asp:PlaceHolder runat="server" ID="PszReservado" Visible="false">
          <tr>
            <td><asp:Label runat="server" ID="LszReservado" Text="Código"></asp:Label></td>
            <td><asp:TextBox runat="server" ID="TszReservado"></asp:TextBox></td>
          </tr>
          </asp:PlaceHolder>
            <asp:PlaceHolder runat="server" ID="PExtra" Visible="false">
                <tr>
                    <td><asp:Label runat="server" ID="LExtra"></asp:Label></td>
                    <td><asp:TextBox runat="server" ID="TExtra"></asp:TextBox></td>
                </tr>
            </asp:PlaceHolder>
          <asp:PlaceHolder runat="server" ID="PParametroAdicional" Visible="false">
          <tr>
            <td>Parámetro adicional</td>
            <td><asp:DropDownList ID="DParametros" runat="server" CssClass="amc">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                    <asp:ListItem Text="Parámetros cambio de servicio" Value="33"></asp:ListItem>
                    <asp:ListItem Text="Parámetros facturados" Value="34"></asp:ListItem>
                    <asp:ListItem Text="Parámetros fuera de garantía" Value="62"></asp:ListItem>
                </asp:DropDownList>
            </td>
            <td></td>
          </tr>
          </asp:PlaceHolder>
          <asp:PlaceHolder runat="server" ID="PEstados" Visible="false">
          <tr>
            <td>Estado SIT Web</td>
            <td><asp:DropDownList runat="server" ID="DAmdocs" AppendDataBoundItems="true">
                <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
            </asp:DropDownList></td>
          </tr>
          <tr>
            <td>Estado Sony</td>
            <td><asp:TextBox runat="server" ID="TESony"></asp:TextBox></td>
          </tr>
              <tr>
                  <td>Estado SIT Web</td>
                  <td><asp:TextBox runat="server" ID="TEMotorola"></asp:TextBox></td>
              </tr>
              <tr>
                  <td>Transaction Code SIT Web</td>
                  <td><asp:TextBox runat="server" ID="TTransactionCode"></asp:TextBox></td>
              </tr>
          </asp:PlaceHolder>
            <asp:PlaceHolder runat="server" ID="PEstadoSamsung" Visible="false">
                <tr>
                    <td>Estado Samsung</td>
                    <td>
                        <asp:DropDownList ID="DESamgung" runat="server" DataSourceID="SESamsung" CssClass="amc" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                            <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                        </asp:DropDownList>
                        <asp:SqlDataSource ID="SESamsung" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                            SelectCommand="SELECT id, CONCAT(szReservado,'-',nombre,': ', descripcion) AS nombre FROM shared WHERE nReservado=41 AND szReservado!=-1 ORDER BY szReservado,nombre">
                        </asp:SqlDataSource>
                    </td>
                </tr>
            </asp:PlaceHolder>
          <asp:PlaceHolder runat="server" ID="PCAV" Visible="false">
              <tr>
                <td>Id SIT Web</td>
                <td><asp:TextBox runat="server" ID="TIdAmdocs"></asp:TextBox></td>
            </tr>
          <tr>
            <td class="nowrap">MASCCode SIT Web</td>
            <td><asp:TextBox runat="server" ID="TMotorola"></asp:TextBox></td>
          </tr>
              <tr>
                  <td class="nowrap">Contraseña SIT Web</td>
                  <td><asp:TextBox runat="server" ID="TPasswordMotorola"></asp:TextBox></td>
              </tr>
              <tr>
                  <td class="nowrap">CAC Origen</td>
                  <td>
                      <asp:DropDownList ID="DCACOrigen" runat="server" DataSourceID="SCACOrigen" CssClass="anchomaxcombo" 
                        DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                          <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SCACOrigen" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=5 AND szReservado!=-1 AND extra IS NULL AND parametro1 IS NULL ORDER BY nombre">
                    </asp:SqlDataSource>
                  </td>
              </tr>
              <tr>
                  <td>Direccion</td>
                  <td><asp:TextBox runat="server" ID="TDireccion"></asp:TextBox></td>
              </tr>
              <tr>
                  <td>Teléfono</td>
                  <td><asp:TextBox runat="server" ID="TTelefono"></asp:TextBox></td>
              </tr>
              <tr>
                  <td colspan="2" class="GridHeader">UNOE</td>
              </tr>
              <tr>
                  <td colspan="2" class="tdr tdl tdb">
                      <div class="panel-body" id="dtags" ng-app="SIT" ng-controller="Tags as tags" ng-init="init('<%= TCACUNOE.ClientID %>', false)">
                            <asp:TextBox runat="server" ID="TCACUNOE" CssClass="hide" ng-model="TJSON"></asp:TextBox>
                            <table id="tTags" class="GridView">
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td>Solicitante</td>
                                    <td><asp:TextBox runat="server" ng-model="TSolicitante" ng-change="onChangeKey()" ID="TSolicitante"></asp:TextBox></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <th></th>
                                    <th></th>
                                    <th style="font-size: 8px; word-break: break-word; min-width: 28px;">Repuestos</th>
                                    <th style="font-size: 8px; word-break: break-word; min-width: 28px;">Requisiciones</th>
                                    <th class="px">ID</th>
                                    <th class="w100">Nombre</th>
                                    <th></th>
                                </tr>
                                <tr ng-repeat="row in tags">
                                    <td style="text-align: center"><a class="btn btn-default btn-xs" href="javascript:void(0)" ng-show="$index!=0 && tags[$index].value" ng-click="onUp($index)"><i class="fa fa-arrow-circle-up"></i></a></td>
                                    <td style="text-align: center"><a class="btn btn-default btn-xs" href="javascript:void(0)" ng-show="$index!=tags.length-1 && tags[$index+1].value" ng-click="onDown($index)"><i class="fa fa-arrow-circle-down"></i></a></td>
                                    <td style="text-align: center"><input type="checkbox" ng-change="onChangeKey()" ng-model="row.repuesto" /></td>
                                    <td style="text-align: center"><input type="checkbox" ng-change="onChangeKey()" ng-model="row.requisicion" /></td>
                                    <td><input type="text" ng-change="onChangeKey()" ng-model="row.key" /></td>
                                    <td><input type="text" ng-change="onChangeKey()" ng-disabled="row.key.length==0" ng-model="row.value" /></td>
                                    <td style="text-align: center"><a class="btn btn-xs btn-danger" href="javascript:void(0)" dc="1" ng-show="row.key" ng-click="onDelete(row)"><i class="fa fa-trash-o"></i></a></td>
                                </tr>
                            </table>
                        </div>
                  </td>
              </tr>
          </asp:PlaceHolder>
        <asp:PlaceHolder runat="server" ID="PProblemasFabricante" Visible="false">
            <tr>
                <td class="nowrap">Código SIT Web</td>
                <td>
                    <asp:TextBox runat="server" ID="TProblemaMotorola"></asp:TextBox>                    
                </td>
            </tr>
            <tr>
                <td class="nowrap">Código SIT Web</td>
                <td>
                    <asp:TextBox runat="server" ID="TCodigoHuawei"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="nowrap">Código Sony</td>
                <td><asp:TextBox runat="server" ID="TCodigoSony"></asp:TextBox></td>
            </tr>
        </asp:PlaceHolder>
            <asp:PlaceHolder runat="server" ID="PModelos" Visible="false">
            <tr>
                <td>Modelos</td>
                <td>
                    <sdg:ExtendedListBox runat="server" Height="1" SelectionMode="Multiple" ID="LModelos" DataTextField="nombre" DataValueField="id"></sdg:ExtendedListBox>
                </td>
            </tr>
            </asp:PlaceHolder>
            <asp:PlaceHolder runat="server" ID="PParametro2" Visible="false">
                <tr>
                    <td>Fotos requeridas</td>
                    <td><asp:TextBox runat="server" ID="TParametro2" CssClass="entero"></asp:TextBox></td>
                </tr>
            </asp:PlaceHolder>
            <asp:PlaceHolder runat="server" ID="PCIngreso" Visible="false">
            <tr>
                <td style="vertical-align: top">Condición de ingreso</td>
                <td>
                    <asp:CheckBoxList runat="server" ID="CCI" DataSourceID="SCondicionIngreso" RepeatColumns="2" DataTextField="nombre" DataValueField="id" CssClass="tgrid cingreso" Width="100%">
                    </asp:CheckBoxList>
                    <asp:SqlDataSource ID="SCondicionIngreso" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        SelectCommand="SELECT 
POW(2,r.i-1) AS id
,nombre 
FROM shared 
LEFT JOIN (
SELECT id, @curRow:=@curRow+1 AS i
FROM shared 
JOIN (SELECT @curRow:=0) r
WHERE nReservado=11 AND (szReservado!='-1' OR szReservado IS NULL) 
ORDER BY id
) AS r ON (r.id=shared.id)
WHERE nReservado=11 AND (szReservado!='-1' OR szReservado IS NULL) ORDER BY IFNULL(szReservado,0)&1=0;">
                    </asp:SqlDataSource>
                </td>
            </tr>
            </asp:PlaceHolder>
          <tr>
            <td></td>
            <td><asp:CheckBox runat="server" ID="CNecesita" Visible="false" Text="Necesita" /></td>
            <td></td>
          </tr>
          <tr>
            <td></td>
            <td><asp:CheckBox runat="server" ID="CNecesita2" Visible="false" Text="Necesita" /></td>
            <td></td>
          </tr>
          <tr>
            <td></td>
            <td><asp:CheckBox runat="server" ID="CNecesita3" Visible="false" Text="Necesita" /></td>
            <td></td>
          </tr>
          <tr>
            <td>&nbsp;</td>
            <td align="right">
                <asp:Button ID="BAceptar" runat="server" Text="Aceptar" 
                    onclick="BAceptar_Click" />
                <asp:Button ID="BCancelar" runat="server" CausesValidation="False" 
                    Text="Cancelar" onclick="BCancelar_Click" />
              </td>
            <td>
                <asp:HiddenField ID="HTipo" runat="server" />
              </td>
          </tr>
        </table></td>
      </tr>
      <tr>
        <td>
            <asp:GridView ID="GResultado" runat="server" AutoGenerateColumns="False" 
                Width="100%" AllowSorting="true" PageSize="100" AllowPaging="true"
                DataKeyNames="id" DataSourceID="SResultados" 
                onselectedindexchanged="GResultado_SelectedIndexChanged" 
                onrowdatabound="GResultado_RowDataBound" Visible="true" >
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
                    <asp:BoundField DataField="nombre" HeaderText="Nombre" SortExpression="nombre" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="parametro1nombre" HeaderText="Parametro1" SortExpression="parametro1nombre" ItemStyle-Wrap="false" Visible="false" />
                    <asp:BoundField DataField="descripcion" HeaderText="Descripción" SortExpression="descripcion" ItemStyle-Width="100%" />
                    <asp:BoundField DataField="parametroadicional" HeaderText="Parámetro Adicional" SortExpression="parametroadicional" Visible="false" ItemStyle-Wrap="false" />
                    <asp:BoundField DataField="szReservado" HeaderText="Código" SortExpression="szReservado" Visible="false" ItemStyle-Wrap="false" />
                    <asp:BoundField HeaderText="Estado Amdocs" SortExpression="szParametro2" DataField="szParametro2" Visible="false" ItemStyle-Wrap="false" />
                    <asp:BoundField HeaderText="Código Huawei" SortExpression="szParametro1" DataField="szParametro1" Visible="false" ItemStyle-Wrap="false" />
                    <asp:BoundField SortExpression="estadosamsung" DataField="estadosamsung" HeaderText="Estado Samsung" Visible="false" />
                    <asp:TemplateField Visible="false" HeaderText="Necesita1" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:CheckBox runat="server" ID="CN1" Enabled="false" Checked='<%# Eval("parametro1")!=DBNull.Value && (TryToInt(Eval("parametro1"))&1)==1 %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField Visible="false" HeaderText="Necesita2" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:CheckBox runat="server" ID="CN2" Enabled="false" Checked='<%# Eval("parametro1")!=DBNull.Value && (TryToInt(Eval("parametro1"))&2)==2 %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField Visible="false" HeaderText="Necesita3" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:CheckBox runat="server" ID="C3" Enabled="false" Checked='<%# Eval("parametro1")!=DBNull.Value && (TryToInt(Eval("parametro1"))&4)==4 %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField Visible="false" HeaderText="Requiere fecha de compra" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:CheckBox runat="server" ID="CR" Enabled="false" Checked='<%# Eval("szReservado")==DBNull.Value ? false : (TryToInt(Eval("szReservado"))&2)==2 %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField Visible="false" HeaderText="Excluyente" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:CheckBox runat="server" ID="CE" Enabled="false" Checked='<%# Eval("szReservado")==DBNull.Value ? false : (TryToInt(Eval("szReservado"))&1)==1 %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField Visible="false" HeaderText="Oculto" SortExpression="extra" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:CheckBox runat="server" ID="CO" Enabled="false" Checked='<%# Eval("extra").ToString()=="-1" %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField SortExpression="extra" DataField="extra" HeaderText="Código Motorola" Visible="false" />
                    <asp:BoundField SortExpression="parametro2" DataField="parametro2" HeaderText="Fotos Requeridas" ItemStyle-HorizontalAlign="Right" Visible="false" />
                </Columns>
            </asp:GridView>
            <asp:SqlDataSource ID="SResultados" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT shared.id, shared.nombre, shared.descripcion 
                        ,shared.parametro1
                        ,shared.szReservado
                        ,shared.extra
                        ,CASE shared.extra WHEN 33 THEN 'Parámetros cambio de servicio' WHEN 34 THEN 'Parámetros facturados' WHEN 62 THEN 'Parámetros fuera de garantía' END AS parametroadicional
                        ,parametro1.nombre AS parametro1nombre
                        ,shared.szParametro2
                        ,shared.szParametro1
                        ,shared.parametro2
                        ,CONCAT(parametro2.szReservado,'-',parametro2.nombre,': ', parametro2.descripcion) AS estadosamsung
                        FROM shared 
                        LEFT JOIN shared AS parametro1 ON (parametro1.id=shared.parametro1)
                        LEFT JOIN shared AS parametro2 ON (parametro2.id=shared.parametro2)
                        WHERE shared.nReservado=@tipo AND (shared.szReservado IS NULL OR shared.szReservado!=-1)
                        ORDER BY nombre" 
                DeleteCommand="UPDATE shared SET szReservado=-1 WHERE id=@id" >
                <SelectParameters>
                    <asp:QueryStringParameter QueryStringField="tipo" Name="tipo" Type="Int32" DefaultValue="1" />
                </SelectParameters>
            </asp:SqlDataSource>
          </td>
      </tr>
    </table></td>
  </tr>
</table>
</asp:Panel>
</asp:Content>

