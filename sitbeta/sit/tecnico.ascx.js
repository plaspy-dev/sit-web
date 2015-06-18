function initTecnico(tecnico, tecnicoid) {
    addFunctionToStart(function() {
        $("#" + tecnico).autocomplete({
            source: function(request, response) {
                $.ajax({
                    url: '../webservices/servicios.asmx/GetTecnicos',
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
            search: function() {
                $("#" + tecnicoid).val("");
            },
            select: function(event, ui) {
                $("#" + tecnicoid).val(ui.item.value).change();
                $("#" + tecnico).val(ui.item.label).change();
                return false;
            }
        }).change(function() {
            if ($(this).val().length == 0)
                $("#" + tecnicoid).val("");
        });
    });
}