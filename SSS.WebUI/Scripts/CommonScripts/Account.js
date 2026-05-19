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
    debugger;
    //$('#box').block();
    $.get("/ManageAccounts/Bind", function (data) {
        $("#box").html(data);
        //$('#box').unblock();
    });

}
function Crud(id) {
    $.get("/ManageAccounts/Crud", { id: id }, function (data) {
        $("#box").html(data);
    });

}