var __c = 6; // fake variable
var hiddenButton = null;
var funcionesInicio = new Array();
var funcionesRegistradas = new Array();
var g_OpenDialog = null;

if (typeof (toastr) != "undefined") {
    toastr.options = {
        "closeButton": true,
        "debug": false,
        "newestOnTop": true,
        "progressBar": false,
        "positionClass": "toast-top-center",
        "preventDuplicates": false,
        "onclick": null,
        "showDuration": "300",
        "hideDuration": "1000",
        "timeOut": "5000",
        "extendedTimeOut": "1000",
        "showEasing": "swing",
        "hideEasing": "linear",
        "showMethod": "fadeIn",
        "hideMethod": "fadeOut"
    }
}

var defaultDiacriticsRemovalap = [
    { 'base': 'A', 'letters': '\u0041\u24B6\uFF21\u00C0\u00C1\u00C2\u1EA6\u1EA4\u1EAA\u1EA8\u00C3\u0100\u0102\u1EB0\u1EAE\u1EB4\u1EB2\u0226\u01E0\u00C4\u01DE\u1EA2\u00C5\u01FA\u01CD\u0200\u0202\u1EA0\u1EAC\u1EB6\u1E00\u0104\u023A\u2C6F' },
    { 'base': 'AA', 'letters': '\uA732' },
    { 'base': 'AE', 'letters': '\u00C6\u01FC\u01E2' },
    { 'base': 'AO', 'letters': '\uA734' },
    { 'base': 'AU', 'letters': '\uA736' },
    { 'base': 'AV', 'letters': '\uA738\uA73A' },
    { 'base': 'AY', 'letters': '\uA73C' },
    { 'base': 'B', 'letters': '\u0042\u24B7\uFF22\u1E02\u1E04\u1E06\u0243\u0182\u0181' },
    { 'base': 'C', 'letters': '\u0043\u24B8\uFF23\u0106\u0108\u010A\u010C\u00C7\u1E08\u0187\u023B\uA73E' },
    { 'base': 'D', 'letters': '\u0044\u24B9\uFF24\u1E0A\u010E\u1E0C\u1E10\u1E12\u1E0E\u0110\u018B\u018A\u0189\uA779' },
    { 'base': 'DZ', 'letters': '\u01F1\u01C4' },
    { 'base': 'Dz', 'letters': '\u01F2\u01C5' },
    { 'base': 'E', 'letters': '\u0045\u24BA\uFF25\u00C8\u00C9\u00CA\u1EC0\u1EBE\u1EC4\u1EC2\u1EBC\u0112\u1E14\u1E16\u0114\u0116\u00CB\u1EBA\u011A\u0204\u0206\u1EB8\u1EC6\u0228\u1E1C\u0118\u1E18\u1E1A\u0190\u018E' },
    { 'base': 'F', 'letters': '\u0046\u24BB\uFF26\u1E1E\u0191\uA77B' },
    { 'base': 'G', 'letters': '\u0047\u24BC\uFF27\u01F4\u011C\u1E20\u011E\u0120\u01E6\u0122\u01E4\u0193\uA7A0\uA77D\uA77E' },
    { 'base': 'H', 'letters': '\u0048\u24BD\uFF28\u0124\u1E22\u1E26\u021E\u1E24\u1E28\u1E2A\u0126\u2C67\u2C75\uA78D' },
    { 'base': 'I', 'letters': '\u0049\u24BE\uFF29\u00CC\u00CD\u00CE\u0128\u012A\u012C\u0130\u00CF\u1E2E\u1EC8\u01CF\u0208\u020A\u1ECA\u012E\u1E2C\u0197' },
    { 'base': 'J', 'letters': '\u004A\u24BF\uFF2A\u0134\u0248' },
    { 'base': 'K', 'letters': '\u004B\u24C0\uFF2B\u1E30\u01E8\u1E32\u0136\u1E34\u0198\u2C69\uA740\uA742\uA744\uA7A2' },
    { 'base': 'L', 'letters': '\u004C\u24C1\uFF2C\u013F\u0139\u013D\u1E36\u1E38\u013B\u1E3C\u1E3A\u0141\u023D\u2C62\u2C60\uA748\uA746\uA780' },
    { 'base': 'LJ', 'letters': '\u01C7' },
    { 'base': 'Lj', 'letters': '\u01C8' },
    { 'base': 'M', 'letters': '\u004D\u24C2\uFF2D\u1E3E\u1E40\u1E42\u2C6E\u019C' },
    { 'base': 'N', 'letters': '\u004E\u24C3\uFF2E\u01F8\u0143\u00D1\u1E44\u0147\u1E46\u0145\u1E4A\u1E48\u0220\u019D\uA790\uA7A4' },
    { 'base': 'NJ', 'letters': '\u01CA' },
    { 'base': 'Nj', 'letters': '\u01CB' },
    { 'base': 'O', 'letters': '\u004F\u24C4\uFF2F\u00D2\u00D3\u00D4\u1ED2\u1ED0\u1ED6\u1ED4\u00D5\u1E4C\u022C\u1E4E\u014C\u1E50\u1E52\u014E\u022E\u0230\u00D6\u022A\u1ECE\u0150\u01D1\u020C\u020E\u01A0\u1EDC\u1EDA\u1EE0\u1EDE\u1EE2\u1ECC\u1ED8\u01EA\u01EC\u00D8\u01FE\u0186\u019F\uA74A\uA74C' },
    { 'base': 'OI', 'letters': '\u01A2' },
    { 'base': 'OO', 'letters': '\uA74E' },
    { 'base': 'OU', 'letters': '\u0222' },
    { 'base': 'OE', 'letters': '\u008C\u0152' },
    { 'base': 'oe', 'letters': '\u009C\u0153' },
    { 'base': 'P', 'letters': '\u0050\u24C5\uFF30\u1E54\u1E56\u01A4\u2C63\uA750\uA752\uA754' },
    { 'base': 'Q', 'letters': '\u0051\u24C6\uFF31\uA756\uA758\u024A' },
    { 'base': 'R', 'letters': '\u0052\u24C7\uFF32\u0154\u1E58\u0158\u0210\u0212\u1E5A\u1E5C\u0156\u1E5E\u024C\u2C64\uA75A\uA7A6\uA782' },
    { 'base': 'S', 'letters': '\u0053\u24C8\uFF33\u1E9E\u015A\u1E64\u015C\u1E60\u0160\u1E66\u1E62\u1E68\u0218\u015E\u2C7E\uA7A8\uA784' },
    { 'base': 'T', 'letters': '\u0054\u24C9\uFF34\u1E6A\u0164\u1E6C\u021A\u0162\u1E70\u1E6E\u0166\u01AC\u01AE\u023E\uA786' },
    { 'base': 'TZ', 'letters': '\uA728' },
    { 'base': 'U', 'letters': '\u0055\u24CA\uFF35\u00D9\u00DA\u00DB\u0168\u1E78\u016A\u1E7A\u016C\u00DC\u01DB\u01D7\u01D5\u01D9\u1EE6\u016E\u0170\u01D3\u0214\u0216\u01AF\u1EEA\u1EE8\u1EEE\u1EEC\u1EF0\u1EE4\u1E72\u0172\u1E76\u1E74\u0244' },
    { 'base': 'V', 'letters': '\u0056\u24CB\uFF36\u1E7C\u1E7E\u01B2\uA75E\u0245' },
    { 'base': 'VY', 'letters': '\uA760' },
    { 'base': 'W', 'letters': '\u0057\u24CC\uFF37\u1E80\u1E82\u0174\u1E86\u1E84\u1E88\u2C72' },
    { 'base': 'X', 'letters': '\u0058\u24CD\uFF38\u1E8A\u1E8C' },
    { 'base': 'Y', 'letters': '\u0059\u24CE\uFF39\u1EF2\u00DD\u0176\u1EF8\u0232\u1E8E\u0178\u1EF6\u1EF4\u01B3\u024E\u1EFE' },
    { 'base': 'Z', 'letters': '\u005A\u24CF\uFF3A\u0179\u1E90\u017B\u017D\u1E92\u1E94\u01B5\u0224\u2C7F\u2C6B\uA762' },
    { 'base': 'a', 'letters': '\u0061\u24D0\uFF41\u1E9A\u00E0\u00E1\u00E2\u1EA7\u1EA5\u1EAB\u1EA9\u00E3\u0101\u0103\u1EB1\u1EAF\u1EB5\u1EB3\u0227\u01E1\u00E4\u01DF\u1EA3\u00E5\u01FB\u01CE\u0201\u0203\u1EA1\u1EAD\u1EB7\u1E01\u0105\u2C65\u0250' },
    { 'base': 'aa', 'letters': '\uA733' },
    { 'base': 'ae', 'letters': '\u00E6\u01FD\u01E3' },
    { 'base': 'ao', 'letters': '\uA735' },
    { 'base': 'au', 'letters': '\uA737' },
    { 'base': 'av', 'letters': '\uA739\uA73B' },
    { 'base': 'ay', 'letters': '\uA73D' },
    { 'base': 'b', 'letters': '\u0062\u24D1\uFF42\u1E03\u1E05\u1E07\u0180\u0183\u0253' },
    { 'base': 'c', 'letters': '\u0063\u24D2\uFF43\u0107\u0109\u010B\u010D\u00E7\u1E09\u0188\u023C\uA73F\u2184' },
    { 'base': 'd', 'letters': '\u0064\u24D3\uFF44\u1E0B\u010F\u1E0D\u1E11\u1E13\u1E0F\u0111\u018C\u0256\u0257\uA77A' },
    { 'base': 'dz', 'letters': '\u01F3\u01C6' },
    { 'base': 'e', 'letters': '\u0065\u24D4\uFF45\u00E8\u00E9\u00EA\u1EC1\u1EBF\u1EC5\u1EC3\u1EBD\u0113\u1E15\u1E17\u0115\u0117\u00EB\u1EBB\u011B\u0205\u0207\u1EB9\u1EC7\u0229\u1E1D\u0119\u1E19\u1E1B\u0247\u025B\u01DD' },
    { 'base': 'f', 'letters': '\u0066\u24D5\uFF46\u1E1F\u0192\uA77C' },
    { 'base': 'g', 'letters': '\u0067\u24D6\uFF47\u01F5\u011D\u1E21\u011F\u0121\u01E7\u0123\u01E5\u0260\uA7A1\u1D79\uA77F' },
    { 'base': 'h', 'letters': '\u0068\u24D7\uFF48\u0125\u1E23\u1E27\u021F\u1E25\u1E29\u1E2B\u1E96\u0127\u2C68\u2C76\u0265' },
    { 'base': 'hv', 'letters': '\u0195' },
    { 'base': 'i', 'letters': '\u0069\u24D8\uFF49\u00EC\u00ED\u00EE\u0129\u012B\u012D\u00EF\u1E2F\u1EC9\u01D0\u0209\u020B\u1ECB\u012F\u1E2D\u0268\u0131' },
    { 'base': 'j', 'letters': '\u006A\u24D9\uFF4A\u0135\u01F0\u0249' },
    { 'base': 'k', 'letters': '\u006B\u24DA\uFF4B\u1E31\u01E9\u1E33\u0137\u1E35\u0199\u2C6A\uA741\uA743\uA745\uA7A3' },
    { 'base': 'l', 'letters': '\u006C\u24DB\uFF4C\u0140\u013A\u013E\u1E37\u1E39\u013C\u1E3D\u1E3B\u017F\u0142\u019A\u026B\u2C61\uA749\uA781\uA747' },
    { 'base': 'lj', 'letters': '\u01C9' },
    { 'base': 'm', 'letters': '\u006D\u24DC\uFF4D\u1E3F\u1E41\u1E43\u0271\u026F' },
    { 'base': 'n', 'letters': '\u006E\u24DD\uFF4E\u01F9\u0144\u00F1\u1E45\u0148\u1E47\u0146\u1E4B\u1E49\u019E\u0272\u0149\uA791\uA7A5' },
    { 'base': 'nj', 'letters': '\u01CC' },
    { 'base': 'o', 'letters': '\u006F\u24DE\uFF4F\u00F2\u00F3\u00F4\u1ED3\u1ED1\u1ED7\u1ED5\u00F5\u1E4D\u022D\u1E4F\u014D\u1E51\u1E53\u014F\u022F\u0231\u00F6\u022B\u1ECF\u0151\u01D2\u020D\u020F\u01A1\u1EDD\u1EDB\u1EE1\u1EDF\u1EE3\u1ECD\u1ED9\u01EB\u01ED\u00F8\u01FF\u0254\uA74B\uA74D\u0275' },
    { 'base': 'oi', 'letters': '\u01A3' },
    { 'base': 'ou', 'letters': '\u0223' },
    { 'base': 'oo', 'letters': '\uA74F' },
    { 'base': 'p', 'letters': '\u0070\u24DF\uFF50\u1E55\u1E57\u01A5\u1D7D\uA751\uA753\uA755' },
    { 'base': 'q', 'letters': '\u0071\u24E0\uFF51\u024B\uA757\uA759' },
    { 'base': 'r', 'letters': '\u0072\u24E1\uFF52\u0155\u1E59\u0159\u0211\u0213\u1E5B\u1E5D\u0157\u1E5F\u024D\u027D\uA75B\uA7A7\uA783' },
    { 'base': 's', 'letters': '\u0073\u24E2\uFF53\u00DF\u015B\u1E65\u015D\u1E61\u0161\u1E67\u1E63\u1E69\u0219\u015F\u023F\uA7A9\uA785\u1E9B' },
    { 'base': 't', 'letters': '\u0074\u24E3\uFF54\u1E6B\u1E97\u0165\u1E6D\u021B\u0163\u1E71\u1E6F\u0167\u01AD\u0288\u2C66\uA787' },
    { 'base': 'tz', 'letters': '\uA729' },
    { 'base': 'u', 'letters': '\u0075\u24E4\uFF55\u00F9\u00FA\u00FB\u0169\u1E79\u016B\u1E7B\u016D\u00FC\u01DC\u01D8\u01D6\u01DA\u1EE7\u016F\u0171\u01D4\u0215\u0217\u01B0\u1EEB\u1EE9\u1EEF\u1EED\u1EF1\u1EE5\u1E73\u0173\u1E77\u1E75\u0289' },
    { 'base': 'v', 'letters': '\u0076\u24E5\uFF56\u1E7D\u1E7F\u028B\uA75F\u028C' },
    { 'base': 'vy', 'letters': '\uA761' },
    { 'base': 'w', 'letters': '\u0077\u24E6\uFF57\u1E81\u1E83\u0175\u1E87\u1E85\u1E98\u1E89\u2C73' },
    { 'base': 'x', 'letters': '\u0078\u24E7\uFF58\u1E8B\u1E8D' },
    { 'base': 'y', 'letters': '\u0079\u24E8\uFF59\u1EF3\u00FD\u0177\u1EF9\u0233\u1E8F\u00FF\u1EF7\u1E99\u1EF5\u01B4\u024F\u1EFF' },
    { 'base': 'z', 'letters': '\u007A\u24E9\uFF5A\u017A\u1E91\u017C\u017E\u1E93\u1E95\u01B6\u0225\u0240\u2C6C\uA763' }
];

var diacriticsMap = {};
for (var i = 0; i < defaultDiacriticsRemovalap.length; i++) {
    var letters = defaultDiacriticsRemovalap[i].letters.split("");
    for (var j = 0; j < letters.length; j++) {
        diacriticsMap[letters[j]] = defaultDiacriticsRemovalap[i].base;
    }
}

// "what?" version ... http://jsperf.com/diacritics/12
function removeDiacritics(str) {
    return str.replace(/[^\u0000-\u007E]/g, function(a) {
        return diacriticsMap[a] || a;
    });
}

function addDialog(szPanel, szDialog, showclosebutton, ancho, options) {

    if ($(szDialog + " :submit").length || $(szDialog + " :button").length) {

        if (typeof showclosebutton === "undefined")
            showclosebutton = false;
        if (typeof ancho === "undefined")
            ancho = "auto";
        $(szDialog).show().removeClass("hidet").removeClass("hide");
        g_OpenDialog = szDialog; // guardamos el dialogo abierto para validacion.
        var opt = {
            modal: true,
            autoOpen: true,
            width: ancho,
            closeOnEscape: showclosebutton,
            open: function (event, ui) {
                if (!showclosebutton) {
                    $(".ui-dialog-titlebar-close").hide();
                } else {
                    $('.ui-dialog-titlebar-close').addClass('ui-button ui-widget ui-state-default ui-corner-all ui-button-icon-only')
                        .append('<span class="ui-button-icon-primary ui-icon ui-icon-closethick"></span><span class="ui-button-text">close</span>');
                }
                setTimeout("$('" + szDialog + " :input:first').focus();", 100);
            }
        };
        if (options)
            opt = $.extend(opt, options);
        $(szDialog).dialog(opt);
        if (szPanel != null) {
            $(".ui-widget-overlay").appendTo($(szPanel));
            $(szDialog).parent().appendTo($(szPanel));
        }
        $(szDialog + " :submit").button();
        $(szDialog + " :button").button();
        return true;
    }
    return false;
}

function FullRowSelect(grilla) {

    var tr = $(grilla + " tr").each(function(index) {
        var sel = $(this).children("td").children('input[src*="edit.gif"]');
        if (sel.length > 0) {
            $(this).css({ cursor: "hand", cursor: "pointer" }).hover(function() {
                $(this).addClass("GridSelRow");
            }, function() {
                $(this).removeClass("GridSelRow");
            });
            $(this).children("td").each(function(ind) {
                if ($(this).children("input").length == 0) {
                    if (sel.attr("id") == undefined) {
                        $(this).click(function() {
                            eval(" " + sel.attr("onclick"));
                        });
                    } else {
                        $(this).click(function() {
                            $("#" + sel.attr("id")).click();
                        });
                    }
                }
            });
        }
    });
}

// Cuando envia el boton para deshabilitarlo
function obs() {
    var retorno = true;
    if (hiddenButton == this)
        return false;
    if (typeof(this.ejecutar) !== 'undefined') {
        if (typeof(this.ejecutar) === 'function')
            retorno = this.ejecutar();
        else retorno = this.ejecutar.indexOf("return") == -1 ? eval(this.ejecutar) : eval("(function(){" + this.ejecutar + "})()");
    } else { 
        return true;
    }
    if ((typeof retorno === 'undefined' || retorno) && (typeof Page_IsValid === 'undefined' || Page_IsValid || typeof this.ejecutar === 'undefined')) {
        hiddenButton = this;
        $(this).hide();
        $(this).after('<input type="button" id="dummybutton" disabled="disabled" value="' + $(this).val() + '" class="' + $(this).attr('class') + '" />');
    }
    return retorno;
}

function lpad(n, width, z) {
    z = z || '0';
    n = n + '';
    return n.length >= width ? n : new Array(width - n.length + 1).join(z) + n;
}

function onIncompleteDateFormat(valor) {
    
    var fecha = new Date();
    valor = valor.replace(/d/g, '').replace(/m/g, '').replace(/y/g, '').replace(/\//g, '');
    if (valor.length > 3) // tiene mes y año.
        fecha.setMonth(+valor.substring(2, 4)-1);
    if (valor.length > 1) 
        fecha.setDate((+valor.substring(0, 2)));
    return lpad(fecha.getDate(), 2)
    + "/" + lpad(fecha.getMonth()+1, 2)
    + "/" + fecha.getFullYear();
}

function onIncompleteDateTimeFormat(valor) {
    var fecha = new Date();
    
    valor = valor.replace(/d/g, '').replace(/m/g, '').replace(/y/g, '').replace(/\//g, '').replace(/h/g,'').replace(/:/g,'').replace(/ /g,'');
    if (valor.length > 9)
        fecha.setHours(+valor.substring(8,10));
    if (valor.length > 7)
        fecha.setFullYear(+valor.substring(4,8));
    if (valor.length > 3) // tiene mes y año.
        fecha.setMonth(+valor.substring(2, 4) - 1);
    if (valor.length > 1)
        fecha.setDate((+valor.substring(0, 2)));
        
    return lpad(fecha.getDate(), 2)
    + "/" + lpad(fecha.getMonth()+1, 2)
    + "/" + fecha.getFullYear()
    + " " + lpad(fecha.getHours(), 2)
    + ":" + lpad(fecha.getMinutes(), 2);
}

$(function () {
    $(window).on("shown.bs.modal", function (e) {
        $(e.target).find(":input:not(.close):first").focus();
    });

    var prm = Sys.WebForms.PageRequestManager.getInstance();
    prm.add_beginRequest(function (sender, args) {
        if (g_OpenDialog) {
            $(g_OpenDialog).dialog("close");
            g_OpenDialog = null;
        }
        $("#loading").show();
    });

    prm.add_pageLoaded(function (sender, args) {

        inicio();
        $("#loading").hide();
    });
});

function inicio() {

    // todos los campos hora
    /*$(".hora").mask("99:99");
    $(".hora").timeEntry({ show24Hours: true });
    $(".hora").timepicker({ hourText: 'Horas',
        minuteText: 'Minutos',
        amPmText: ['AM', 'PM']
    });
    // todos los campos fecha
    $(".fecha").mask("99/99/9999");*/
    // $(".fecha").datepicker({ onSelect: function() { } });
    $.datepicker.setDefaults($.datepicker.regional["es"]);
    // $(".fecha").datepicker({ onSelect: function() { } });
    $(".fecha:not(.rfecha):not([readonly='readonly'])").datepicker({ onSelect: function () { } })
        .inputmask('date', { "onincomplete": function () { if ($(this).val() != "") { var $This = $(this); setTimeout(function () { $This.val(onIncompleteDateFormat($This.val())); }, 0); } } }).addClass("rfecha");
    $(".fechahora:not(.rfechahora):not([readonly='readonly'])").datetimepicker({ hour: new Date().getHours(), minute: new Date().getMinutes(), onSelect: function() { } })
        .inputmask('datetime', { "onincomplete": function () { if ($(this).val() != "") { var $This = $(this); setTimeout(function () { $This.val(onIncompleteDateTimeFormat($This.val())); }, 0); } } }).addClass("rfechahora");
    $(".hora:not(.rhora):not([readonly='readonly'])").timepicker({ onSelect: function() { } }).addClass("rhora");

    // todos los campos entero
    $('.entero:not(.rentero)').autoNumeric('init', { vMin: 0, mDec: 0, aSep: '' }).addClass("rentero");

    // todos los reales
    $('.float:not(.rfloat)').autoNumeric('init', { vMin: 0, aSep: '', mDec: 8, aPad: false }).addClass("rfloat");

    // dinero
    $('.dinero:not(.rdinero)').autoNumeric('init', { vMin: 0, aSign: '$', aPad: false }).addClass("rdinero");

    $('img[src*="menubg.jpg"]').hover(function() {
        $(this).attr("src", $(this).attr("src").replace("menubg", "menuover"));
    }, function() {
        $(this).attr("src", $(this).attr("src").replace("menuover", "menubg"));
    });

    $(".linkMenu").hover(function() {
        if (typeof this.rep == "undefined") {
            var img = $(this).prev().find("img");
            if (img.length) {
                this.rep = img;
            } else this.rep = false;
        }
        if (this.rep)
            this.rep.attr("src", this.rep.attr("src").replace("menubg", "menuover"));
    }, function() {
        if (this.rep)
            this.rep.attr("src", this.rep.attr("src").replace("menuover", "menubg"));
    });

    // todos los eliminar
    $('input[src*="eliminar.gif"],.btn-danger').each(function(i) {
        if (this.eliminar == undefined && $(this).attr("dc")!="1") {
            this.eliminar = $(this).attr("onclick");
            $(this).unbind('click').attr("onclick", "").click(function () {
                if (confirm('¿Esta seguro de eliminar este elemento?')) {
                    if (this.eliminar != undefined) {
                        var retorno = null;
                        if (this.eliminar.toString().indexOf("function") == -1)
                            retorno = this.eliminar.indexOf("return") == -1 ? eval(this.eliminar) : eval("(function(){" + this.eliminar + "})()");
                        else retorno = this.eliminar();
                        return retorno;
                    }
                    return true;
                } return false;
            });
        }
    });

    $(":submit,:button").each(function(i) {
        if (this.ejecutar == undefined) {
            this.ejecutar = $(this).attr("onclick");
            //            if ($(this).data("events")) {
            //                $.each($(this).data("events"), function(evento, event) {
            //                    alert(evento);
            //                    $.each(event, function(j, h) {
            //                        alert(h.handler);
            //                    });
            //                });
            //            }
            $(this)
            // .unbind('click')
            .removeAttr("onclick").click(obs);
        }
    });
    
    // funcion propia de la pagina
    /*if (typeof iniciopagina == "function") {
    iniciopagina();
    }*/

    for (var funcionInicio in funcionesInicio) {
        funcionesInicio[funcionInicio]();
    }

    // capturamos el enter
    $('input,select,textarea').keydown(function (event) { //event==Keyevent
        if (event.which == 13 && $(this).attr("skey") !== "1") {
            var inputs = $(this).closest('form').find(':input:visible');
            if ($(this).attr('type') != 'button'
                && $(this).attr('type') != 'submit'
                && $(this).attr('type') != 'image') {
                if (this.tagName.toLowerCase() == "textarea" && $(this).attr("e") == "1") {
                    return true;
                } else {
                    for (var i = inputs.index(this) + 1; i < inputs.length; i++) {
                        if (inputs.eq(i).is(":focusable")) {
                            inputs.eq(i).focus();
                            // $(this).change();
                            event.preventDefault();
                            return false;
                        }
                    }
                }
            }
        }
    });
}

function $inicio(funcion) {
    funcionesInicio.push(funcion);
}

function addFunctionToStart(funcion) {
    funcionesInicio.push(funcion);
}

$.extend({
    getUrlVars: function() {
        var vars = [], hash;
        var hashes = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
        for (var i = 0; i < hashes.length; i++) {
            hash = hashes[i].split('=');
            vars.push(hash[0]);
            vars[hash[0]] = hash[1];
        }
        return vars;
    },
    getUrlVar: function(name) {
        return $.getUrlVars()[name];
    },
    goURL: function(params) {
        pos = window.location.href.indexOf('?');
        url = pos == -1 ? location.href : location.href.slice(0, window.location.href.indexOf('?'));
        if (params == null)
            location.href = url;
        else location.href = url + "?" + params;
    }
});

function commaFormatted(amount) {

    var delimiter = ","; // replace comma if desired
    var a = amount.split('.', 2)
    var d = a[1];
    var i = parseInt(a[0]);
    if (isNaN(i)) { return ''; }
    var minus = '';
    if (i < 0) { minus = '-'; }
    i = Math.abs(i);
    var n = new String(i);
    var a = [];
    while (n.length > 3) {
        var nn = n.substr(n.length - 3);
        a.unshift(nn);
        n = n.substr(0, n.length - 3);
    }
    if (n.length > 0) { a.unshift(n); }
    n = a.join(delimiter);
    if (d.length < 1) { amount = n; }
    else { amount = n + '.' + d; }
    amount = minus + amount;
    return amount;
}

function floatFormatted(amount) {
    var i = parseFloat(amount);
    if (isNaN(i)) { i = 0.00; }
    var minus = '';
    if (i < 0) { minus = '-'; }
    i = Math.abs(i);
    i = parseInt((i + .005) * 100);
    i = i / 100;
    s = new String(i);
    if (s.indexOf('.') < 0) { s += '.00'; }
    if (s.indexOf('.') == (s.length - 2)) { s += '0'; }
    s = minus + s;
    return commaFormatted(s);
}

function currencyFormatted(amount) {
    return '$' + floatFormatted(s);
}

var hasStorage = (function() {
    try {
        var mod = "test_hasStorage";
        localStorage.setItem(mod, mod);
        localStorage.removeItem(mod);
        return true;
    } catch (e) {
        return false;
    }
} ());

/* funciones comunes de SIT */
function enableValidator(elemento, estado) {
    $(elemento).enableValidator(estado);
}

$.fn.enableValidator = function (enable) {
    return this.each(function () {
        var focusOnError = this.focusOnError;
        this.focusOnError = "";
        try { ValidatorEnable(this, enable); } catch (e) { }
        this.focusOnError = focusOnError;
    });
};
function luhnChk(luhn) {
    if (luhn == "000000000000000")
        return true;
    var len = luhn.length,
        mul = 0,
        prodArr = [[0, 1, 2, 3, 4, 5, 6, 7, 8, 9], [0, 2, 4, 6, 8, 1, 3, 5, 7, 9]],
        sum = 0;
    while (len--) {
        sum += prodArr[mul][parseInt(luhn.charAt(len), 10)];
        mul ^= 1;
    }
    return sum % 10 === 0 && sum > 0;
}
function onValidate_IMEI(sender, args) {
    args.IsValid = true;
    var pos = args.Value.indexOf("IMEI:");
    if (pos != -1)
        args.IsValid = luhnChk(args.Value.substring(pos + 5).trim().substring(0, 15));
}
function currencyFormatted(amount) {
    var i = parseFloat(amount);
    if (isNaN(i)) { i = 0.00; }
    var minus = '';
    if (i < 0) { minus = '-'; }
    i = Math.abs(i);
    i = parseInt((i + .005) * 100);
    i = i / 100;
    s = new String(i);
    if (s.indexOf('.') < 0) { s += '.00'; }
    if (s.indexOf('.') == (s.length - 2)) { s += '0'; }
    s = minus + s;
    return '$' + commaFormatted(s);
}

function isValidKey(e) {

    return (e > 47 && e < 58)   || // number keys
                e == 32 || e == 13   || // spacebar & return key(s) (if you want to allow carriage returns)
                (e> 64 && e< 91)   || // letter keys
                (e> 95 && e< 112)  || // numpad keys
                (e> 185 && e< 193) || // ;=,-./` (in order)
                (e > 218 && e < 223)   // [\]' (in order)
    ;
}

window._isValidKey = isValidKey;

setInterval(function () {
    window.isValidKey = window._isValidKey;
}, 1000);

function commaFormatted(amount) {

    var delimiter = "."; // replace comma if desired
    var a = amount.split('.', 2)
    var d = a[1];
    var i = parseInt(a[0]);
    if (isNaN(i)) { return ''; }
    var minus = '';
    if (i < 0) { minus = '-'; }
    i = Math.abs(i);
    var n = new String(i);
    var a = [];
    while (n.length > 3) {
        var nn = n.substr(n.length - 3);
        a.unshift(nn);
        n = n.substr(0, n.length - 3);
    }
    if (n.length > 0) { a.unshift(n); }
    n = a.join(delimiter);
    if (d.length < 1) { amount = n; }
    else { amount = n /*+ '.' + d*/; }
    amount = minus + amount;
    return amount;
}
function getMaximunDateTime() {
    var maximo = getDateTime(arguments[0]);
    var index = 0;
    for (var i = 0; i < arguments.length; i++) {
        try {
            var temp = getDateTime(arguments[i]);
            if (maximo < temp) {
                index = i;
                maximo = temp;
            }
        } catch (e) { }
    }
    return arguments[index];
}

// cuando cambia la mascara del control
function onChangeMask(control, mascara, index) {
    if (mascara.length < index + 2 || !$(control).is(":focus"))
        return;
    try {
        var texto = $.inputmask.defaults.definitions[mascara.substring(index + 1, index + 2)].validator.replace("[", "").replace("]", "");
        texto= texto.replace("\u0410-\u044F", "")
            .replace("\u0401\u0451\u00C0-\u00FF\u00B5", "");
        $(control).attr("data-original-title", "Valores permitidos: " + texto).tooltip('show');
        /*$(control).tooltip("option", "content"
                    , "Valores permitidos: " + texto)
        .tooltip('open');*/
    } catch (e) {}
}

function onChangeMaskInput(control, pos, opts) {
    if (!$(control).is(":focus"))
        return;
    try {
        var texto = opts.regex[pos + 1].replace("[", "").replace("]", "");
        texto = texto.replace("\u0410-\u044F", "")
            .replace("\u0401\u0451\u00C0-\u00FF\u00B5", "");
        $(control).attr("data-original-title", "Valores permitidos: " + texto).tooltip('show');
        /*$(control).tooltip("option", "content"
                    , "Valores permitidos: " + texto)
        .tooltip('open');*/
    } catch (e) { }
}

function fixValidatorPostBack() {
    Page_BlockSubmit = false; if (typeof (webForm) !== 'undefined') webForm.validation_result = true;
}

var regexSpaces = /(\s)+/i;
var regexDuplicated = /(\W)(\W{2,})/i;

function pad(n, width, z) {
    z = z || '0';
    n = n + '';
    return n.length >= width ? n : new Array(width - n.length + 1).join(z) + n;
}

function getInitialCount(value) {
    try {
        var szNumber = "";
        var c = pad(___c.toString(16), 4);
        var i = 0;
        for (i = 0; i < value.length; i++) {
            if (value[i] == c[0] && value.substring(i, i+4) == c)
                break;
            szNumber += value[i];
        }
        var nLength = parseInt(szNumber, 16);
        i += c.length;
        szNumber = "";
        for (var j = 0; j < nLength; j++) {
            szNumber += value[i + 6 * (j + 1)];
        }
        return szNumber ? parseInt(szNumber, 16) : 0;
    } catch (e) { }
    return 0;
}

function updateCount(obsctrl, countctrl) {

    function getValueConut(count) {
        var maxValue = 5000;
        for (var i = 0; i < maxValue; i++) {
            if (i == __c) {
                count = count.toString(16);
                var value = count + "_" + __c.toString();
                value = md5(count + __c.toString() + "$" + Math.random());
                for (var j = 0; j < count.length; j++) {
                    var regex = new RegExp("^([0-9a-f]{" + ((j + 1) * __c) + "})(.+)$");
                    value = value.replace(regex, "$1" + count[j] + "$2");
                }
                return count.length + pad(___c.toString(16),4) + value;
            }
        }
        return count;
    }

    var text = $(obsctrl).val();
    var newtext = text.replace(regexSpaces, "$1").replace(regexDuplicated, "$1");
    if (newtext != text) {
        $(obsctrl).val(newtext);
    }
    if (newtext.length < count)
        count = newtext.length;
    else if (Math.abs(newtext.length - count) > 20) {
        count = 0;
        $(obsctrl).val("");
        updateCount(obsctrl, countctrl);
        return;
    }
    $(countctrl).val(getValueConut(count));
    var $ous = $("#ous");
    $ous.css("color", count > 199 ? "green" : "red");
    $ous.find("i")
        .attr("class", "fa fa-" + (count > 199 ? "check" : "close"));
    $ous.find("span")
        .text($(obsctrl).val().length);
}

var CheckBoxList = (function() {
    // actualiza la hora
    var ultima = new Date();
    var texto = "";

    // funciones sobre la seleccion de texto
    function setActiveCheckBox(label) {
        label.css("border", "1px dashed #000");
        if (document.activeElement != $("#" + label.attr("for"))[0])
            $("#" + label.attr("for")).focus();
    }

    function getCurrentColCheckBox(elemento) {
        var tr = $(elemento).parent().parent();
        return $(tr).find("input:checkbox").index($(elemento));
    }

    function init(checkboxlist) {

        $(checkboxlist).addClass("checkboxlist");
        var checkboxs = $(checkboxlist + " input:checkbox");
        checkboxs.focus(function() {
            setActiveCheckBox($("label[for='" + $(this).attr('id') + "']"));
        }).focusout(function() {
            $("label[for='" + $(this).attr('id') + "']").css("border", "");
        }).keydown(function(event) {
            if (event.which == 13) {
                var inputs = $(this).closest('form').find(':input:visible');
                if ($(this).attr('type') != 'button'
                    && $(this).attr('type') != 'submit'
                    && $(this).attr('type') != 'image') {
                    for (var i = inputs.index(this) + 1; i < inputs.length; i++) {
                        if (inputs.eq(i).is(":focusable") && !checkboxs.is(inputs.eq(i))) {
                            inputs.eq(i).focus();
                            event.preventDefault();
                            break;
                        }
                    }
                }
            }
        }).attr("skey", "1"); // omitimos el comportmiento por defecto del keydown
        $(checkboxlist).keydown(function(evento) {
            switch (evento.which) {
                case 38: // arriba
                case 40: // abajo
                case 39: // derecha
                case 37: // izquierda
                    evento.preventDefault();
                    return;
            }
        }).keyup(function(evento) {
            var labels = $(this).find("label");
            var inputs = $(this).find("input:checkbox");
            var siguiente = null;
            var currentInput = $(document.activeElement).is(":checkbox") ? document.activeElement : null;

            // document.activeElement
            switch (evento.which) {
                case 38: // arriba
                    if (currentInput == null) {
                        setActiveCheckBox($(this).find("label").first());
                    } else {
                        siguiente = $(currentInput).parent().parent().prev().find("td").eq(getCurrentColCheckBox(currentInput)); // proximo tr
                        setActiveCheckBox(siguiente.find("label").first());
                    }
                    evento.preventDefault();
                    return;
                case 40: // abajo
                    if (currentInput == null) {
                        setActiveCheckBox($(this).find("label").first());
                    } else {
                        siguiente = $(currentInput).parent().parent().next().find("td").eq(getCurrentColCheckBox(currentInput)); // proximo tr
                        setActiveCheckBox(siguiente.find("label").first());
                    }
                    evento.preventDefault();
                    return;
                case 39: // derecha
                    if (currentInput == null) {
                        setActiveCheckBox($(this).find("label").first());
                    } else {
                        siguiente = $(currentInput).parent().next(); // siguiente td
                        if (siguiente.length == 0)
                            siguiente = $(currentInput).parent().parent().next().find("td").first(); // proximo tr
                        setActiveCheckBox(siguiente.find("label").first());
                    }
                    evento.preventDefault();
                    return;
                case 37: // izquierda
                    if (currentInput == null) {
                        setActiveCheckBox($(this).find("label").first());
                    } else {
                        siguiente = $(currentInput).parent().prev(); // siguiente td
                        if (siguiente.length == 0)
                            siguiente = $(currentInput).parent().parent().prev().find("td").last(); // proximo tr
                        setActiveCheckBox(siguiente.find("label").first());
                    }
                    evento.preventDefault();
                    return;
            }
            var found = false;
            if (new Date() - ultima > 500)
                texto = "";
            ultima = new Date();
            siguiente = currentInput = null;

            while (true) {
                if (evento.which > 95 && evento.which < 106)
                    evento.which -= 48;
                texto += String.fromCharCode(evento.which).toLowerCase();
                labels.each(function() {
                    if (removeDiacritics($(this).text()).toLowerCase().indexOf(texto) == 0) {
                        if (found) {
                            if (currentInput == null) {
                                currentInput = $(this);
                            } else if ($("#" + $(this).attr("for"))[0] == document.activeElement) {
                                currentInput = null;
                            }
                        } else {
                            siguiente = $(this);
                            if ($("#" + $(this).attr("for"))[0] != document.activeElement)
                                currentInput = $(this);
                            found = true;
                            if (texto.length > 1)
                                return false;
                        }
                    }
                });
                if (found) {
                    setActiveCheckBox(currentInput ? currentInput : siguiente);
                } else if (!found && texto.length > 1) {
                    texto = "";
                    continue;
                }
                break;
            }
        });
    }

    return {
        init: init
    };
})();

$.expr[":"].Contains = $.expr.createPseudo(function (arg) {
    return function (elem) {
        return $(elem).text().toUpperCase().indexOf(arg.toUpperCase()) >= 0;
    };
});

$.expr[":"].Equals = $.expr.createPseudo(function (arg) {
    return function (elem) {
        return $(elem).text().toUpperCase()==arg.toUpperCase();
    };
});