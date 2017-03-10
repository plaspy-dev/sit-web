function initModelo(modelo, modeloid) {
    addFunctionToStart(function () {
        var oldValue=$("#" + modeloid).val();
        $("#" + modelo).autocomplete({
            source: function(request, response) {
                $.ajax({
                    url: '../webservices/servicios.asmx/GetModelos',
                    data: "{ 'q': '" + request.term + "' }",
                    dataType: "json",
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    dataFilter: function(data) { return data; },
                    success: function(data) {
                        response($.map(data.d, function(item) {
                            return {
                                value: item.value, label: item.item
                            }
                        }))
                    },
                    error: function(XMLHttpRequest, textStatus, errorThrown) {
                        alert(textStatus);
                    }
                });
            },
            minLength: 2,
            autoFocus: true,
            search: function () {
                $("#" + modeloid).val("");
            },
            select: function (event, ui) {
                $("#" + modeloid).val(ui.item.value);
                $("#" + modelo).val(ui.item.label);
                if (oldValue != ui.item.value) {
                    $("#" + modeloid).change();
                    $("#" + modelo).change();
                }
                return false;
            }
        }).change(function() {
            if ($(this).val().length == 0) {
                this.oldValue = $("#" + modeloid).val();
                $("#" + modeloid).val("");
            }
        });
    });
}