<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CommentsVerify.ascx.cs" Inherits="sit_reparacionh_CommentsVerify" %>
<asp:PlaceHolder runat="server" ID="P" Visible="false">
    <div id="duc" title="Comentarios de usuario" class="hidet">
        <div class="panel panel-default">
          <div class="panel-heading"><i class="fa fa-comment-o"></i> <asp:Label runat="server" ID="LC"></asp:Label></div>
          <div class="panel-body">
              <h4>Por favor seleccione el problema del usuario</h4>
              <asp:RadioButtonList CssClass="table table-striped table-condensed table-radio" ClientIDMode="Static" runat="server" ID="cv_RC" DataTextField="Nombre" DataValueField="Id"></asp:RadioButtonList>
          </div>
          <div class="panel-footer r">
              <button class="btn btn-submit" onclick="return cv_ok();">Aceptar</button>
              <asp:HyperLink runat="server" ID="H" NavigateUrl="~/ODS/Reparacion" Text="Cancelar" CssClass="btn btn-default"></asp:HyperLink>
          </div>
        </div>
    </div>
</asp:PlaceHolder>