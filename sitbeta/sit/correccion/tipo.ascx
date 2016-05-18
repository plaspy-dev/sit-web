<%@ Control Language="C#" AutoEventWireup="true" CodeFile="tipo.ascx.cs" Inherits="sit_correcciones_tipo" %>
<div id="dPCorrecciones">
<div id="dCorrecciones" title="Correcciones" class="hidet">
<asp:CheckBoxList runat="server" ID="CCorrecciones" DataSourceID="SCorrecciones" DataTextField="nombre" DataValueField="id" RepeatColumns="5" CssClass="tgrid tcorrecciones" Width="100%">
</asp:CheckBoxList>
<asp:SqlDataSource ID="SCorrecciones" runat="server" 
    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
    SelectCommand="SELECT nombre,id FROM shared WHERE nReservado=35 AND szReservado IS NULL ORDER BY nombre;">
</asp:SqlDataSource>
<div align="right">
<button id="BCAceptar">Aceptar</button>
<button id="BCCancelar">Cancelar</button>
</div>
</div>
</div>