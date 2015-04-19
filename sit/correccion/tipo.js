$(function() {
    var boton = $(".corregir");
    if (!boton.is(":enabled"))
        return;
    boton.after('<input type="button" id="corbut" value="' + boton.val() + '" />').hide();
    $("#corbut").click(function() {
        // primero validemos la pagina antes de mostrar el dialogo.
        if (Page_ClientValidate(""))
            addDialog('#dPCorrecciones', '#dCorrecciones', true);
    });
    $("#BCAceptar").click(function() {
        $("#corbut").hide();
        $("#dCorrecciones").dialog('close');
        boton.click();
        return false;
    });
    $("#BCCancelar").click(function() {
        $("#dCorrecciones").dialog('close');
        return false;
    });
});