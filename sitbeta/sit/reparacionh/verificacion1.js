var $defaultButton = null;
function showVerificationDialog() {
    $("#BCCAceptar").hide();
    addDialog('#dPCheck', '#dCheck', true);
    return false;
}
$inicio(function () {
    var $defaultButton = $("#corbut");
    if ($defaultButton.length == 0)
        $defaultButton = $(".corregir");
    if (!$defaultButton.is(":enabled"))
        return;

    $("#BCCAceptar").click(function () {
        var $unchecked =$(".tcheckm input:checkbox:not(:checked)");
        if ($unchecked.length) {
            var list = "";
            $unchecked.each(function () {
                if (list)
                    list += ", ";
                list += $("label[for='" + $(this).attr("id") + "']").text();
            });
            alert("Por favor realize las verificaciones de " + list + ".");
            return false;
        }
        $("#verbut").hide();
        $("#dCheck").dialog('close');
        $defaultButton.click();
        return false;
    });
    $("#BCCCancelar").click(function () {
        $("#dCheck").dialog('close');
        return false;
    });

    if ($("#verbut").length)
        return;
    $defaultButton.after('<input type="button" id="verbut" value="' + $defaultButton.val() + '" />').hide();
    $("#verbut").click(function () {
        // primero validemos la pagina antes de mostrar el dialogo.
        if (Page_ClientValidate("")) {
            if ($('#dCheck').length) {
                $("#BCCAceptar").show();
                addDialog('#dPCheck', '#dCheck', true);
            } else {
                $(this).hide();
                $defaultButton.click();
            }
        }
        return false;
    });
});