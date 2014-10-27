var mutex_chat = false;
var chat_timeout = 1000;
var mutex_close=false;
var mutex_mini=false;
var chat_Idtimeout=-1;
var mutex_mensaje= Math.random();
var chat_main = null;
var old_ie = false;

/* fix to IE 8*/
if (!Array.prototype.indexOf) {
    old_ie = true;
    Array.prototype.indexOf = function(elt /*, from*/) {
        var len = this.length >>> 0;

        var from = Number(arguments[1]) || 0;
        from = (from < 0)
         ? Math.ceil(from)
         : Math.floor(from);
        if (from < 0)
            from += len;

        for (; from < len; from++) {
            if (from in this &&
          this[from] === elt)
                return from;
        }
        return -1;
    };
}
/**
* @param scope Object :  The scope in which to execute the delegated function.
* @param func Function : The function to execute
* @param data Object or Array : The data to pass to the function. If the function is also passed arguments, the data is appended to the arguments list. If the data is an Array, each item is appended as a new argument.
* @param isTimeout Boolean : Indicates if the delegate is being executed as part of timeout/interval method or not. This is required for Mozilla/Gecko based browsers when you are passing in extra arguments. This is not needed if you are not passing extra data in.
*/
function delegate(scope, func, data, isTimeout) {
    return function() {
        var args = Array.prototype.slice.apply(arguments).concat(data);
        //Mozilla/Gecko passes a extra arg to indicate the "lateness" of the interval
        //this needs to be removed otherwise your handler receives more arguments than you expected.
        //NOTE : This uses jQuery for browser detection, you can add whatever browser detection you like and replace the below.
        if (isTimeout && $.browser.mozilla)
            args.shift();

        func.apply(scope, args);
    }
}

function initialAddChats(chats, i) {
    if (!old_ie) {
        for (i in chats) 
            chat_main.chatbox("option", "boxManager").addMsg(chats[i].u, chats[i].m, chats[i].s);
        return;
    }
    if (i >= chats.length)
        return;
    chat_main.chatbox("option", "boxManager").addMsg(chats[i].u, chats[i].m, chats[i].s);
    setTimeout(delegate(this, initialAddChats, [chats, i + 1]), 10);
}

$(function() {
    // contactos
    $(".ichat").parent().pageslide({ direction: "left" });
    // el chat
    var open_chats = localStorage.chat_open ? jQuery.parseJSON(localStorage.chat_open) : null;
    var minimized_chats = localStorage.chat_minimized ? jQuery.parseJSON(localStorage.chat_minimized) : new Array();

    chatboxManager.init({ messageSent: broadcastMessageCallback });
    chat_main = chatboxManager.addBox("Chat", {
        title: "Chat",
        first_name: "Chat",
        last_name: "",
        minimized: minimized_chats.indexOf("Chat") != -1
    });
    var chats = localStorage.chats == null ? new Array() : jQuery.parseJSON(localStorage.chats);
    initialAddChats(chats, 0);
    for (var i in open_chats) {
        if (i != "indexOf") // estupido bug IE8
            onChatNew(open_chats[i].split("_").join(" "), minimized_chats.indexOf(open_chats[i]) != -1);
    }
});
    
var wc = new WindowController();
wc.masterDidChange = function () {
    clearTimeout(chat_Idtimeout);
    chat_Idtimeout=-1;
    if(this.isMaster)
        chat_Idtimeout= setTimeout(function() { getChat(); }, chat_timeout);
};
wc.masterDidChange();
wc.recivedMessage=function(data) {
    if(data.mutex_mensaje==mutex_mensaje)
        return;
    addMessage(chat_main, data.u, data.m, data.s, false);
    if (data.t == chat_usuario) { // es para este usuario
        addMessage(onChatNew(data.u, false), data.u, data.m,data.s, true);
    } else if (data.u == chat_usuario && data.t != "") {
        onChatNew(data.t, false).chatbox("option", "boxManager").addMsg(data.u, data.m, data.s);
    }
};
wc.openChat=function(data) {
    return onChatNew(data.usuario, false).chatbox("option", "minimize", false);
};
wc.minimizeChat= function(data) {
    mutex_mini=true;
    $("#" + data.id).chatbox("option", "minimize", !data.show);
    mutex_mini=false;
};

wc.closeChat= function(data) {
    mutex_close=true;
    $("#" + data.id).chatbox("option", "close", true);
    mutex_close=false;
};

function addMessage(chatbox, usuario, mensaje, tooltip, bounce) {
    chatbox.chatbox("option", "boxManager").addMsg(usuario, mensaje, tooltip, bounce);
    if (chatbox.chatbox("option", "minimized")) {
        var total = localStorage[chatbox.attr("id")] ? parseInt(localStorage[chatbox.attr("id")]) : 0;
        if (wc.isMaster) {
            total++;
            localStorage[chatbox.attr("id")] = total;
        }
        chatbox.chatbox("option", "title", chatbox.attr("id").split("_").join(" ") + " (" + total + ")");
    }
}

function onChatNew(usuario, minimized) {
    if (usuario == chat_usuario)
        return chat_main;
    var exists = chatboxManager.boxExists(usuario.split(" ").join("_"));
    var chatbox= chatboxManager.addBox(usuario.split(" ").join("_"), {
        title: usuario,
        first_name: usuario,
        last_name: "",
        minimized: minimized
    });
    
    // restauramos el historial de los chats
    if (!exists && chatbox != null) {
        var chats = localStorage.chats == null ? new Array() : jQuery.parseJSON(localStorage.chats);
        for (var i in chats) {
            if (chats[i].u == usuario && chats[i].t == chat_usuario) {
                chatbox.chatbox("option", "boxManager").addMsg(chats[i].u, chats[i].m, chats[i].s);
            } else if (chats[i].u == chat_usuario && chats[i].t==usuario) {
                chatbox.chatbox("option", "boxManager").addMsg(chats[i].u, chats[i].m, chats[i].s);
            }
        }
    }
    return chatbox;
}

function onChatUser(a) {
    var $chatwindow = wc.openChat({ usuario: $(a).text() });
    $chatwindow.parent().find("textarea").focus();
    wc.broadcast( 'openChat', {usuario: $(a).text()});
    return false;
}

function getChat() {

    if (mutex_chat)
        return;
    mutex_chat = true;
    var numero = localStorage.chat_numero;
    if (numero == null || typeof(numero)==="undefined")
        numero = 0;
    chat_timeout += 1000; // aumenta un segundo con cada chat en blanco.
    $.ajax({
        url: chat_url + '/gm',
        data: "{ i: '" + numero + "' }",
        dataType: "json",
        dataFilter: function(data) { return data; },
        success: function(data) {
        var chats = localStorage.chats == null ? new Array() : jQuery.parseJSON(localStorage.chats);
            for (var i in data.d) {
                if (i != "indexOf") { // corregimos el bug de IE8
                    if (data.d[i].u != null) {
                        chats.push(data.d[i]);
                        wc.recivedMessage(data.d[i]);
                        data.d[i].mutex_mensaje= mutex_mensaje;
                        wc.broadcast( 'recivedMessage', data.d[i]);
                    }
                    localStorage.chat_numero = data.d[i].i;
                    chat_timeout = 1000;
                }
            }
            localStorage.chats = JSON.stringify(chats);
            mutex_chat = false;
            clearTimeout(chat_Idtimeout);
            chat_Idtimeout=-1;
            if(wc.isMaster) 
                chat_Idtimeout= setTimeout(function() { getChat(); }, chat_timeout);
        },
        type: "POST",
        contentType: "application/json; charset=utf-8",
        error: function(XMLHttpRequest, textStatus, errorThrown) { /*alert(textStatus);*/ }
    });
}

var broadcastMessageCallback = function(from, msg) {

    /*var chats = localStorage.chats == null ? new Array() : jQuery.parseJSON(localStorage.chats);
    chats.push({ m: msg, u: chat_usuario, t: from });
    localStorage.chats = JSON.stringify(chats);*/
    // alert(from);
    // $("#" + dest).chatbox("option", "boxManager").addMsg(dest, msg);
    $.ajax({
        url: chat_url + '/sm',
        data: "{ msg: '" + msg + "', t: '" + from + "'}",
        dataType: "json",
        type: "POST",
        contentType: "application/json; charset=utf-8",
        success: function(data) {
            getChat();
        },
        error: function(XMLHttpRequest, textStatus, errorThrown) { /*alert(textStatus);*/ }
    });
}

// Need this to make IE happy
// see http://soledadpenades.com/2007/05/17/arrayindexof-in-internet-explorer/
if (!Array.indexOf) {
    Array.prototype.indexOf = function(obj) {
        for (var i = 0; i < this.length; i++) {
            if (this[i] == obj) {
                return i;
            }
        }
        return -1;
    }
}


var chatboxManager = function() {

    // list of all opened boxes
    var boxList = new Array();
    // list of boxes shown on the page
    var showList = new Array();
    // list of first names, for in-page demo
    var nameList = new Array();
    // list of boxes minimized
    var minimizedList = new Array();

    var config = {
        width: 250, //px
        gap: 15,
        maxBoxes: 5,
        padRigth: 20,
        messageSent: function(dest, msg) {
            // override this
            $("#" + dest).chatbox("option", "boxManager").addMsg(dest, msg);
        }
    };

    var init = function(options) {
        $.extend(config, options)
    };


    var delBox = function(id) {
        // TODO
    };

    var getNextOffset = function() {
        return ((config.width + config.gap) * showList.length) + config.padRigth;
    };

    var boxMinimizedCallback = function(id, show) {
        var idx = showList.indexOf(id);
        if (idx != -1) {
            if (show) {
                minimizedList.splice(idx, 1);
                $("#" + id).chatbox("option", "title", id.split("_").join(" "));
                localStorage.removeItem("id");
            } else {
                minimizedList.push(id);
            }
            localStorage.chat_minimized = JSON.stringify(minimizedList);
        }
        if (!mutex_mini)
            wc.broadcast('minimizeChat', { id: id, show: show });
    };
    var boxClosedCallback = function(id) {
        // close button in the titlebar is clicked
        var idx = showList.indexOf(id);
        if (idx != -1) {
            showList.splice(idx, 1);
            diff = config.width + config.gap;
            for (var i = idx; i < showList.length; i++) {
                offset = $("#" + showList[i]).chatbox("option", "offset");
                $("#" + showList[i]).chatbox("option", "offset", offset - diff);
            }
        } else {
            // alert("should not happen: " + id);
        }
        if (id == "Chat")
            onChatNew("Chat", true);
        localStorage.chat_open = JSON.stringify(showList);
        if (!mutex_close)
            wc.broadcast('closeChat', { id: id });
    };

    var boxExists = function(id) {
        return boxList.indexOf(id) != -1;
    }
    // caller should guarantee the uniqueness of id
    var addBox = function(id, user, name) {
        var idx1 = showList.indexOf(id);
        var idx2 = boxList.indexOf(id);
        if (idx1 != -1) {
            // found one in show box, do nothing
            return $("#" + id);
        } else if (idx2 != -1) {
            // exists, but hidden
            // show it and put it back to showList
            $("#" + id).chatbox("option", "offset", getNextOffset());
            var manager = $("#" + id).chatbox("option", "boxManager");
            manager.toggleBox();
            showList.push(id);
            localStorage.chat_open = JSON.stringify(showList);
            if (user.minimized)
                $("#" + id).chatbox("option", "minimize", true);
            localStorage.removeItem(id);
            return $("#" + id);
        } else {
            var el = document.createElement('div');
            el.setAttribute('id', id);
            $(el).chatbox({ id: id,
                user: user,
                title: user.first_name + " " + user.last_name,
                minimized: user.minimized,
                width: config.width,
                offset: getNextOffset(),
                messageSent: messageSentCallback,
                boxClosed: boxClosedCallback,
                boxMinimized: boxMinimizedCallback
            });
            boxList.push(id);
            showList.push(id);
            nameList.push(user.first_name);
            localStorage.chat_open = JSON.stringify(showList);
            localStorage.removeItem(id);
            return $(el);
        }
    };

    var messageSentCallback = function(id, user, msg) {
        var idx = boxList.indexOf(id);
        config.messageSent(nameList[idx], msg);
    };

    // not used in demo
    var dispatch = function(id, user, msg) {
        $("#" + id).chatbox("option", "boxManager").addMsg(user.first_name, msg);
    }

    return {
        boxList: boxList,
        init: init,
        addBox: addBox,
        delBox: delBox,
        dispatch: dispatch,
        boxExists: boxExists
    };
} ();