<%@ Page Title="Domicilios" Language="C#" MasterPageFile="~/movil/MasterPage.master" AutoEventWireup="true" CodeFile="domicilios.aspx.cs" Inherits="mensajero_domicilios" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script type="text/javascript">
        $(function () {
            setTimeout(function () {
                $("#<%= PI.ClientID %>").popup("close");
            }, 5000);
            $("#hPI").focus();
            $("#<%= PI.ClientID %>").popup("open", { positionTo: "window", transition: "pop" });
        });
    </script>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="m" Runat="Server">
    <div class="ui-field-contain">
        <asp:Label runat="server" ID="LM" Text="Mensajero" AssociatedControlID="DMensajero"></asp:Label>
        <asp:DropDownList ID="DMensajero" runat="server" DataSourceID="SMensajero" AppendDataBoundItems="true"
                    DataTextField="nombre" DataValueField="id">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SMensajero" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=10002 AND szReservado IS NULL ORDER BY nombre">
                </asp:SqlDataSource>
    </div>
    <div class="ui-field-contain">
        <asp:Label runat="server" ID="LE" AssociatedControlID="DEstado" Text="Estado"></asp:Label>
        <asp:DropDownList runat="server" ID="DEstado">
            <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
            <asp:ListItem Text="Entregado" Value="1"></asp:ListItem>
            <asp:ListItem Text="Sin entregar" Value="2"></asp:ListItem>
        </asp:DropDownList>
    </div>
    <div>
        <asp:Button runat="server" ID="BActualizar" Text="Actualizar" OnClick="BActualizar_Click" />
    </div>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <asp:Repeater runat="server" ID="RR" DataSourceID="SR">
        <HeaderTemplate><ul data-role="listview" data-filter="true" data-filter-placeholder="ODS" data-insert="true"></HeaderTemplate>
        <FooterTemplate></ul></FooterTemplate>
        <ItemTemplate>
            <li><asp:HyperLink runat="server" ID="H" NavigateUrl='<%# Eval("ods","~/Mensajero/ODS?ods={0}") %>'>
                <h2><%# Eval("contato") %></h2>
                <p><%# Eval("direccion") %><br /><%# Eval("barrio") %><br /><%# Eval("observaciones") %></p>
                <p class="ui-li-aside"><strong><%# Eval("ods") %></strong></p>
                </asp:HyperLink></li>
        </ItemTemplate>
    </asp:Repeater>
    <asp:SqlDataSource ID="SR" runat="server" 
        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
        SelectCommand="SELECT seguimiento_telefonico.ods,seguimiento_domicilio.fecha,seguimiento_domicilio.contato
                        ,CONCAT(seguimiento_domicilio.barrio,IFNULL(CONCAT(', ', seguimiento_domicilio.referencia), '')) AS barrio
                        ,seguimiento_domicilio.direccion,seguimiento_domicilio.observaciones
                        FROM seguimiento_domicilio
                        LEFT JOIN seguimiento_telefonico ON (seguimiento_domicilio.seguimiento=seguimiento_telefonico.id)
                        WHERE
                        seguimiento_domicilio.fecha>'2015-01-01' -- este tiene que ser el dia de hoy, seguimiento_domicilio.fecha=DATE(SYSDATE())
                        AND (@mensajero=0 OR seguimiento_domicilio.mensajero=@mensajero)
                        AND (@estado=0 OR  (@estado=1 AND seguimiento_domicilio.status IS NOT NULL) OR (@estado=2 AND seguimiento_domicilio.status IS NULL))
                        ORDER BY seguimiento_domicilio.fecha">
        <SelectParameters>
            <asp:ControlParameter ControlID="m$DMensajero" Name="mensajero" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="m$DEstado" Name="estado" PropertyName="SelectedValue" />
        </SelectParameters>
    </asp:SqlDataSource>
    <a id="hPI" href="#"></a>
    <asp:Panel data-role="popup" runat="server" ID="PI" CssClass="ui-content">
        <a href="#" data-rel="back" class="ui-btn ui-corner-all ui-shadow ui-btn-a ui-icon-delete ui-btn-icon-notext ui-btn-right">Cerrar</a>
        <asp:Label runat="server" ID="LN" Font-Bold="true" Text="Prueba"></asp:Label>
    </asp:Panel>
</asp:Content>