<%@ Control Language="C#" AutoEventWireup="true" CodeFile="chat.ascx.cs" Inherits="chat_chat" %>
<link rel="Stylesheet" type="text/css" href="<%= ResolveUrl("~/chat/jquery.ui.chatbox.css") %>" />
<link rel="Stylesheet" type="text/css" href="<%= ResolveUrl("~/chat/jquery.pageslide.css") %>" />
<script type="text/javascript" src="<%= ResolveUrl("~/chat/jquery.pageslide.min.js") %>"></script>
<script type="text/javascript" src="<%= ResolveUrl("~/chat/DateFormat.js") %>"></script>
<script type="text/javascript" src="<%= ResolveUrl("~/chat/WindowController.js") %>"></script>
<script type="text/javascript" src="<%= ResolveUrl("~/chat/jquery.ui.chatbox.js") %>"></script>
<script type="text/javascript" src="<%= ResolveUrl("~/chat/chat1.js") %>"></script>
<script type="text/javascript">
    var chat_url = '<%= ResolveUrl("~/chat/chat.asmx") %>';
    var chat_usuario = '<%= CUsuario.GetInstance().Nombre %>';
</script>
<asp:HyperLink runat="server" NavigateUrl="~/chat/usuarios.aspx"><asp:Image runat="server" ImageUrl="~/chat/icon.png" Width="20" Height="20" CssClass="ichat" /></asp:HyperLink>
    