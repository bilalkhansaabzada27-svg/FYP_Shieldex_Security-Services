$("#Crud").unbind("submit").bind("submit", function (e) {
    e.preventDefault();
    debugger;

    var form = $(this);
    if (form.valid()) {
        debugger;

        var abc = $("#Name").val();
        var url = form.attr('action');
        $.post(url, form.serialize(), function (data) {
            if (data == '' || data == undefined) {

                Bind();
            }
            else {
            }
        });
    }
    return false;
});


function Bind() {

    $.get("/ManageSalary/Bind", function (data) {
        $("#box").html(data);
    });

}
function Crud(id) {
    $.get("/ManageSalary/Crud", { id: id }, function (data) {
        $("#box").html(data);
    });

}

function SalaryDetail(id) {
    debugger;
    $.get("/ManageSalary/SalaryDetail", { id: id }, function (data) {
        $("#box").html(data);
    });

}

function SalaryPrint(id) {
    if (id > 0) {
        var url = '../../ManageSalary/SalaryPrint' + '?id=' + id;
        window.open(url, "_blank");
    }

}