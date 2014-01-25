<%@ Control Language="C#" AutoEventWireup="true" CodeFile="chat.ascx.cs" Inherits="chat_chat" %>
<link rel="Stylesheet" type="text/css" href="<%= ResolveUrl("~/chat/jquery.ui.chatbox.css") %>" />
<script type="text/javascript" src="<%= ResolveUrl("~/chat/DateFormat.js") %>"></script>
<script type="text/javascript" src="<%= ResolveUrl("~/chat/WindowController.js") %>"></script>
<script type="text/javascript" src="<%= ResolveUrl("~/chat/jquery.ui.chatbox.js") %>"></script>
<script type="text/javascript" src="<%= ResolveUrl("~/chat/chat.js") %>"></script>
<script type="text/javascript">
    var chat_url = '<%= ResolveUrl("~/chat/chat.asmx") %>';
    var chat_usuario = '<%= CUsuario.GetInstance().Nombre %>';
</script>