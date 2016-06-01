<%@ Control Language="C#" AutoEventWireup="true" CodeFile="verificacion.ascx.cs" Inherits="sit_reparacionh_verificacion" %>
<asp:PlaceHolder runat="server" ID="PCheck" Visible="false">
    <div id="dPCheck">
    <div id="dCheck" title="Verificación" class="hidet">
    <div class="header" style="margin: 0; width: 100%">Estándar</div>
    <asp:CheckBoxList runat="server" ID="CCheckM" DataSourceID="SCheckM" DataTextField="nombre" DataValueField="id" RepeatColumns="5" CssClass="tgrid tda tcheckm" Width="100%">
    </asp:CheckBoxList>
    <asp:SqlDataSource ID="SCheckM" runat="server" 
        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
        SelectCommand="SELECT nombre,id FROM shared WHERE nReservado=51 AND szReservado IS NULL ORDER BY nombre;">
    </asp:SqlDataSource>
    <div class="header" style="margin: 0; width: 100%">Especifico</div>
    <asp:CheckBoxList runat="server" ID="CCheckO" DataSourceID="SCheckO" DataTextField="nombre" DataValueField="id" RepeatColumns="5" CssClass="tgrid tda tchecko" Width="100%">
    </asp:CheckBoxList>
    <asp:SqlDataSource ID="SCheckO" runat="server" 
        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
        SelectCommand="SELECT nombre,id FROM shared WHERE nReservado=52 AND szReservado IS NULL ORDER BY nombre;">
    </asp:SqlDataSource>
    <hr />
    <div align="right">
    <button id="BCCAceptar">Aceptar</button>
    <button id="BCCCancelar">Cancelar</button>
    </div>
    </div>
    </div>
</asp:PlaceHolder>