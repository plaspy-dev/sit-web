<%@ Control Language="C#" AutoEventWireup="true" CodeFile="chat.ascx.cs" Inherits="chat_chat" %>
<link rel="Stylesheet" type="text/css" href="<%= ResolveUrl("~/chat/jquery.ui.chatbox.css") %>" />
<script type="text/javascript" src="<%= ResolveUrl("~/chat/DateFormat.js") %>"></script>
<script type="text/javascript" src="<%= ResolveUrl("~/chat/jquery.ui.chatbox.js") %>"></script>
<script type="text/javascript" src="<%= ResolveUrl("~/chat/chat.js") %>"></script>
<script type="text/javascript">
    var chat_url = '<%= ResolveUrl("~/chat/chat.asmx") %>';
    var chat_usuario = '<%= CUsuario.GetInstance().Nombre %>';
    var chat_main = null;
    $(function() {
        chatboxManager.init({ messageSent: broadcastMessageCallback });
        chat_main = chatboxManager.addBox("Chat", {
            title: "Chat",
            first_name: "Chat",
            last_name: ""
        });
        var chats = sessionStorage.chats == null ? new Array() : JSON.parse(sessionStorage.chats);
        for (var i in chats) {
            chat_main.chatbox("option", "boxManager").addMsg(chats[i].u, chats[i].m);
        }
        /*$("#chat_div").chatbox({ id: "chat_div",
        title: "Chat",
        user: "can be anything",
        offset: 20,
        hidden: true,
        messageSent: broadcastMessageCallback

            /*function(id, user, msg) {
        temp++;
        this.boxManager.addMsg("Prueba" + temp, user + ": " + msg + "algo");
        // aqui tenemos que llamar al webservice con el chat.
        }
        });*/
        // .chatbox("option", "hidden", true);
        // .chatbox("option", "minimize", true);

        setTimeout(function() {
            getChat();
            /*for (var i = 0; i < 10; i++) {

                chat_main.chatbox("option", "boxManager").addMsg("Lucía Ejemplo Prado", "texto de prueba exageradamente largo porque no tenemos nada mas que poner aqui tambien es muy largo y nada mas");
                chat_main.chatbox("option", "boxManager").addMsg("Tomás Ejemplo Prado", "texto de prueba exageradamente largo porque no tenemos nada mas que poner aqui tambien es muy largo y nada mas");
            }
            chat_main.chatbox("option", "title", "Chat (1)");*/
        }, 1000);
    });
</script>