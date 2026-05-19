$("#Crud_Receipt").unbind("submit").bind("submit", function (e) {
    e.preventDefault();

    var form = $(this);
    if (form.valid()) {
        var clientId = $("#ClientId").val();
        debugger;
        if (clientId === "0") {
            alert("Please select a client");
            return false;
        }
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
    $.get("/ManageReceipts/Bind", function (data) {
        $("#box").html(data);
    });

}
function Crud(id) {
    $.get("/ManageReceipts/Crud_Receipt", { id: id }, function (data) {
        $("#box").html(data);
    });

}