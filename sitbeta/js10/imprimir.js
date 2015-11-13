function getGroupCount($rows) {
    var category, categories = {};
    $rows.each(function () {
        category = $(this).text();
        if (categories.hasOwnProperty(category)) {
            categories[category] += 1;
        } else {
            categories[category] = 1;
        }
    });
    return categories;
}
function getCount($rows) {
    var total = 0;
    $rows.each(function () {
        var texto= $(this).text().toLowerCase();
        if (texto && texto != "no")
            total++;
    });
    return total;
}
function getSum($rowsTitle, $rowsValue) {
    var category, categories = {};
    $rowsTitle.each(function (i) {
        category = $(this).text();
        if (categories.hasOwnProperty(category)) {
            categories[category] += +$rowsValue.eq(i).text();
        } else {
            categories[category] = +$rowsValue.eq(i).text();
        }
    });
    return categories;
}
function getRows(columnName) {
    var $th = $("#GResultados th");
    var $columna = $th.find(':contains("' + columnName + '")').parent();
    var index = $th.index($columna) + 1;
    return $('#GResultados tr td:nth-child(' + index + ')');
}
function getGroupCounts() {
    var categories = {};
    for (var i = 0; i < arguments.length; i++) 
        categories[arguments[i]] = getCount(getRows(arguments[i]));
    return categories;
}
function printConsolidado(categories, categories2) {
    // print results
    var $content = $("<div>").append($("<div class=bg>Consolidado</div>"));
    var $tableParent = $("<table style='width:100%'><tr><td id=t1 style='width:50%;vertical-align:top;'></td><td id=t2 style='vertical-align:top;'></td></tr></table>")
    var $table = $("<table class='tgrid'></table>");
    for (var key in categories) {
        $table.append("<tr><td>" + key + "</td><td style='text-align:right'>" + categories[key] + "</td></tr>");
    }
    $tableParent.find("#t1").append($table);

    if (typeof categories2 != "undefined") {
        $table = $("<table class='tgrid'></table>");
        for (var key in categories2) {
            if (categories2[key])
                $table.append("<tr><td>" + key + "</td><td style='text-align:right'>" + categories2[key] + "</td></tr>");
        }
        $tableParent.find("#t2").append($table);
    }
    
    $content.append($tableParent);
    // $content.append($("<div style='text-align:left'>").append($table));
    document.write($content.html());
}