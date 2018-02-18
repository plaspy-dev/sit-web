$(function () {
    addDialog("form", "#duc");
});

function cv_ok() {

    var $seleccted = $("#cv_RC").find("input:checked");
    if ($seleccted.length == 0) {
        alert("Por favor seleccione una respuesta");
    } else if ($seleccted.val() == "1") {
        alert("Por favor seleccione una respuesta valida");
    } else if ($seleccted.val() == "0") {
        $("#duc").dialog("close");
    }
    return false;
}