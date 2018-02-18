<%@ Page Title="Traslado" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="traslado.aspx.cs" Inherits="laboratorio_traslado" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script type="text/javascript">
    $inicio(function () {
        $("#<%=TODS.ClientID %>").keydown(function (event) {
            if (event.which == 13) {
                eval($("#<%=BAdd.ClientID %>").attr("href"));
                event.preventDefault();
                return false;
            }
        });
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <asp:UpdatePanel runat="server" ID="U" UpdateMode="Conditional">
        <ContentTemplate>
    <table class="table table-condensed table-striped table-striped">
        <tr>
            <td>ODS<asp:RequiredFieldValidator ControlToValidate="TODS" ErrorMessage="Por favor ingrese una ODS." ValidationGroup="add" 
	            ID="R1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
            </td>
            <td class="nw">
                <asp:TextBox runat="server" ID="TODS" CssClass="entero"></asp:TextBox>
                <asp:LinkButton runat="server" ID="BAdd" CssClass="btn btn-success" ValidationGroup="add" OnClick="BAdd_Click">
                    <i class="fa fa-plus"></i>
                </asp:LinkButton>
            </td>
            <td></td>
            <td></td>
            <td class="w100 r"><asp:Label runat="server" ID="LTotal"></asp:Label></td>
        </tr>
        <tr>
            <td>Desde<asp:RequiredFieldValidator ControlToValidate="DAlmacen" ErrorMessage="Por favor seleccione un almacen." 
	            ID="R2" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
            <td>
                <asp:DropDownList ID="DAlmacen" runat="server" DataSourceID="SAlmacen" CssClass="anchomaxcombo" 
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SAlmacen" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT extra id, nombre FROM shared WHERE nReservado=66 AND (@almacen=0 OR @almacen=id) AND szReservado IS NULL ORDER BY nombre">
                    <SelectParameters>
                        <asp:Parameter Name="almacen" />
                    </SelectParameters>
                </asp:SqlDataSource>
            </td>
            <td>Para<asp:RequiredFieldValidator ControlToValidate="DAlmacenP" ErrorMessage="Por favor seleccione un almacen." 
	            ID="R3" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                <asp:CompareValidator ControlToValidate="DAlmacen" ControlToCompare="DAlmacenP" Operator="NotEqual" ErrorMessage="Por favor seleccione un almacén diferente"
                    ID="R4" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:CompareValidator>
            </td>
            <td>
                <asp:DropDownList ID="DAlmacenP" runat="server" DataSourceID="SAlmacenP" CssClass="anchomaxcombo" 
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SAlmacenP" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT extra id, nombre FROM shared WHERE nReservado=66 AND szReservado IS NULL ORDER BY nombre">
                </asp:SqlDataSource>
            </td>
            <td></td>
        </tr>
        <tr>
            <td colspan="5">
                <asp:GridView ID="GPhones" runat="server" AutoGenerateColumns="False" CssClass="table table-condensed table-striped table-bordered table-hover" DataKeyNames="ODS" OnRowDeleting="GPhones_RowDeleting">
                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                <Columns>
                    <asp:TemplateField ItemStyle-CssClass="px">
	                    <ItemTemplate><asp:LinkButton runat="server" ID="D" CssClass="btn btn-danger btn-xs" CausesValidation="False" CommandName="Delete" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton></ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="ODS" HeaderText="ODS" SortExpression="ODS" />
                    <asp:BoundField DataField="Marca" HeaderText="Marca" SortExpression="Marca" />
                    <asp:BoundField DataField="Modelo" HeaderText="Modelo" SortExpression="Modelo" />
                    <asp:BoundField DataField="Grupo" HeaderText="Grupo" SortExpression="Grupo" />
                </Columns>
            </asp:GridView>
            </td>
        </tr>
        <tr>
            <td>Observaciones</td>
            <td colspan="3"><asp:TextBox runat="server"  ID="TObservaciones" TextMode="MultiLine" Width="100%"></asp:TextBox></td>
        </tr>
        <tr>
            <td colspan="4">
                <asp:Label runat="server" ID="LMessage" ForeColor="Red"></asp:Label>
                <asp:ValidationSummary runat="server" ID="V" />
            </td>
        </tr>
        <tr>
            <td colspan="4" class="r">
                <asp:Button runat="server" ID="BOK" Text="Aceptar" CssClass="btn btn-submit" OnClick="BOK_Click" />
                <asp:Button runat="server" ID="BCancel" Text="Cancelar" CssClass="btn btn-default" CausesValidation="false" OnClick="BCancel_Click" />
            </td>
        </tr>
    </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:PlaceHolder runat="server" ID="PPrint" Visible="false">
    <div id="dPrint" title="Imprimir Documento" class="hidet">
        <table>
            <tr>
                <td>
                    Se ha generado el documento <asp:HyperLink runat="server" ID="LDocumento" ClientIDMode="Static" Font-Bold="true" Target="_blank"></asp:HyperLink><br />
                    ¿Desea imprimir el documento?
                </td>
            </tr>
            <tr>
                <td class="r">
                    <button onclick="return false;" id="dimpok">Imprimir</button>
                    <button onclick="$('#dPrint').dialog('close');return false;">Cancelar</button>
                </td>
            </tr>
        </table>
    </div>
    <script type="text/javascript">
        $(function () {
            $("#dimpok").click(function () {
                $('#dPrint').dialog('close');
                window.open($("#<%= LDocumento.ClientID %>").attr("href"));
                return false;
            });
            addDialog("form", "#dPrint", true);
        });
    </script>
</asp:PlaceHolder>
</asp:Content>

