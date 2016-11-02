<%@ Page Title="Resultado" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="cobro.aspx.cs" Inherits="claims_cobro" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <asp:Panel ID="Panel1" runat="server" DefaultButton="Buscar">
    <table width="100%" border="0">
      <tr>
        <td align="right" class="px">ODS</td>
        <td align="left">
            <asp:TextBox ID="TODS" CssClass="entero" runat="server" AutoPostBack="true" OnTextChanged="TODS_TextChanged"></asp:TextBox>
            <asp:RequiredFieldValidator ValidationGroup="ods" ControlToValidate="TODS" ErrorMessage="Por favor ingrese una ods." ID="RequiredFieldValidator1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
            <asp:RangeValidator ID="RangeValidator1" Type="Integer" ControlToValidate="TODS" MinimumValue="0" MaximumValue="999999999" ErrorMessage="Por favor ingrese un número entero." Display="Dynamic" SetFocusOnError="true" runat="server" ValidationGroup="ods">*</asp:RangeValidator>
            <asp:Button ID="Buscar" runat="server" onclick="Buscar_Click" Text="Buscar" ValidationGroup="ods" />
          </td>
      </tr>
    </table>
    </asp:Panel>
    <div><asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label></div>
    <asp:Panel ID="Panel2" runat="server" Visible="false">
        <table cellspacing="0" class="GridView">
            <tr>
                <td colspan="4" align="right">
                    <asp:HyperLink runat="server" ID="HI" NavigateUrl="~/ODS/Ingreso" Target="_blank" Text="Ingreso"></asp:HyperLink>
                    <asp:HyperLink runat="server" ID="HR" NavigateUrl="~/ODS/Reparacion" Target="_blank" Text="Reparación"></asp:HyperLink>
                    <asp:HyperLink runat="server" ID="HE" NavigateUrl="~/ODS/Envio" Target="_blank" Text="Envío"></asp:HyperLink>
                </td>
            </tr>
            <tr>
                <td colspan="4" class="tdHeader" align="center"><div>Usuario</div></td>
            </tr>
            <tr>
                <td class="tdl" width="1">Nombre</td>
                <td width="50%">
                    <asp:Label ID="LNombre" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td width="1" class="tdl">MIN</td>
                <td class="tdr" width="50%">
                    <asp:Label ID="LMIN" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl">Dirección</td>
                <td>
                    <asp:Label ID="LDireccion" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">Teléfono</td>
                <td class="tdr">
                    <asp:Label ID="LTelefono" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl">Ciudad</td>
                <td>
                    <asp:Label ID="LCiudad" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl">Email</td>
                <td class="tdr">
                    <asp:Label ID="LEMail" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2" class="tdHeader" width="50%" align="center"><div>Ingreso</div></td>
                <td colspan="2" class="tdHeader" width="50%" align="center"><div>Teléfono</div></td>
            </tr>
            <tr>
                <td class="tdl nowrap">Fecha de ingreso</td>
                <td>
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
                <td class="tdl">CAC Actual</td>
                <td><asp:Label runat="server" ID="LCACActual" Font-Bold="true"></asp:Label></td>
                <td class="tdl">IMEI</td>
                <td class="tdr">
                    <asp:Label ID="LIMEI" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td nowrap="nowrap" class="tdl">Condición de ingreso</td>
                <td>
                    <asp:Label ID="LCondicionIngreso" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdl nw">Fecha de compra</td>
                <td class="tdr">
                    <asp:Label ID="LFCompra" runat="server" Text="" Font-Bold="True"></asp:Label>
                </td>
            </tr>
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
                <td class="tdl">Comentarios adicionales</td>
                <td class="tdr" colspan="3">
                    <asp:Label ID="LComentariosUsuario" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="tdl">Diagnostico técnico</td>
                <td class="tdr" colspan="3"><b>
                    <asp:Literal ID="LSintomas" runat="server"></asp:Literal>
                    </b></td>
            </tr>
            <tr>
                <td class="tdl" nowrap="nowrap">Descripción de la reparación</td>
                <td class="tdr" colspan="3"><b>
                    <asp:Literal ID="LReparacion" runat="server"></asp:Literal>
                    </b></td>
            </tr>
            <tr>
                <td class="tdl">Repuestos</td>
                <td colspan="3" class="tdr">
                    <asp:Repeater ID="RRepuestos" runat="server">
                        <HeaderTemplate><table class="repuesto" width="100%" cellpadding=0 cellspacing=0></HeaderTemplate>
                        <ItemTemplate>
                            <tr class="a">
                                <td nowrap="nowrap"><%# Eval("NombreCompleto") %></td>
                                <td width="1" align="right" nowrap="nowrap"><%# Eval("Precio", "{0:C0}") %></td>
                            </tr>
                        </ItemTemplate>
                        <AlternatingItemTemplate>
                            <tr class="c">
                                <td nowrap="nowrap"><%# Eval("NombreCompleto") %></td>
                                <td width="1" align="right" nowrap="nowrap"><%# Eval("Precio", "{0:C0}") %></td>
                            </tr>
                        </AlternatingItemTemplate>
                        <FooterTemplate></table></FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td class="tdl">Observaciones</td>
                <td class="tdr" colspan="3"><b>
                    <asp:Literal ID="LObservacionesReparacion" runat="server"></asp:Literal>
                    </b></td>
            </tr>
            <tr>
                <td class="tdl">Estado final</td>
                <td><b>
                    <asp:Literal ID="LEstadoFinal" runat="server"></asp:Literal>
                    </b></td>
                <td class="nw">Valor reparación</td>
                <td class="tdr" align="right"><asp:Label runat="server" id="LTotal" Font-Bold="true"></asp:Label></td>
            </tr>
            <tr>
                <td class="tdl tdb">Nuevo Modelo</td>
                <td class="tdb">
                    <asp:Label ID="LNModelo" runat="server" Font-Bold="True"></asp:Label>
                </td>
                <td class="tdb">Nuevo IMEI</td>
                <td class="tdr tdb">
                    <asp:Label ID="LNIMEI" runat="server" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="4" class="tdHeader"><div>Resultados</div></td>
            </tr>
            <tr>
                <td colspan="4" class="tdr tdl">
                    <asp:GridView ID="GSeguimiento" runat="server" AutoGenerateColumns="False" 
                        DataSourceID="SSeguimiento" EmptyDataText="No se encontraron resultados" 
                        Width="100%" DataKeyNames="id" 
                        onselectedindexchanged="GSeguimiento_SelectedIndexChanged" >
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
                            <asp:BoundField HeaderText="Fecha" DataField="fecha" ItemStyle-Wrap="false" />
                            <asp:BoundField HeaderText="Resultado" DataField="resultado" ItemStyle-Wrap="false" />
                            <asp:BoundField HeaderText="Observaciones" DataField="observaciones" ItemStyle-Width="100%" />
                        </Columns>
                    </asp:GridView>
                        <asp:SqlDataSource ID="SSeguimiento" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                            ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                            DeleteCommand="DELETE FROM claim_cobro WHERE id=@id;"
                            SelectCommand="SELECT claim_cobro.id,claim_cobro.fecha, resultado.nombre AS resultado,claim_cobro.observaciones
                                FROM claim_cobro
                                LEFT JOIN shared AS resultado ON (claim_cobro.resultado=resultado.id)
                                WHERE ods=@ods
                                ORDER BY claim_cobro.fecha DESC">
                              <SelectParameters>
                                <asp:Parameter Name="ods" DefaultValue="0" />
                              </SelectParameters>
                        </asp:SqlDataSource>
                </td>
            </tr>
            <tr>
                <td class="tdl">Resultado<asp:RequiredFieldValidator ControlToValidate="DEstado" ErrorMessage="Por favor seleccione un estado." ID="RequiredFieldValidator4" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                <td>
                   <asp:DropDownList ID="DEstado" runat="server" DataSourceID="SEstado"
                        DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                        <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SEstado" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=54 AND szReservado IS NULL ORDER BY nombre">
                    </asp:SqlDataSource>
                </td>
                <td class="nowrap"></td>
                <td class="tdr"></td>
            </tr>
            <tr>
                <td class="tdl">Observaciones</td>
                <td  colspan="3" class="tdr"><asp:TextBox CssClass="mayus" runat="server" ID="TObservaciones" Width="99%"></asp:TextBox></td>
            </tr>
            <tr>
                <td colspan="4" class="tdl tdr">
                    <asp:ValidationSummary runat="server" />
                </td>
            </tr>
            <tr>
                <td class="tdl tdb"></td>
                <td class="tdb"></td>
                <td class="tdr tdb" colspan="2" align="right">
                    <asp:Button runat="server" ID="BAceptar" Text="Aceptar" onclick="BAceptar_Click" />
                    <asp:Button runat="server" ID="BCancelar" Text="Cancelar" CausesValidation="false" onclick="BCancelar_Click" />
                </td>
            </tr>
        </table>
</asp:Panel>
</asp:Content>

