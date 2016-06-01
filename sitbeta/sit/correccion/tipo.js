$(function() {
    var boton = $(".corregir");
    if (!boton.is(":enabled"))
        return;
    boton.after('<input type="button" id="corbut" value="' + boton.val() + '" />').hide();
    $("#corbut").click(function() {
        // primero validemos la pagina antes de mostrar el dialogo.
        if (Page_ClientValidate(""))
            addDialog('#dPCorrecciones', '#dCorrecciones', true, undefined, { close: function () { $("#verbut").show(); } });
        return false;
    });
    $("#BCAceptar").click(function () {
        var $checked = $(".tcorrecciones input:checkbox:checked");
        if (!$checked.length) {
            alert("Por favor seleccione un tipo de corrección.");
            return false;
        }
        $("#corbut").hide();
        $("#dCorrecciones").dialog('close');
        boton.click();
        return false;
    });
    $("#BCCancelar").click(function() {
        $("#dCorrecciones").dialog('close');
        $("#verbut").show(); // mostramos el boton de las verificaciones en caso que exista
        return false;
    });
});