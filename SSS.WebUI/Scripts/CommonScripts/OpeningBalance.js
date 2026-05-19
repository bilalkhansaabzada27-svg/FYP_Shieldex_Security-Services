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

    $.get("/ManageOpeningBalance/Bind", function (data) {
        $("#box").html(data);
    });

}
function Crud(id) {
    $.get("/ManageOpeningBalance/Crud", { id: id }, function (data) {
        $("#box").html(data);
    });

}
function Delete(id) {
    if (confirm("Are you sure you want to delete this?")) {
        $.get("/ManageOpeningBalance/Delete", { id: id }, function (data) {
            Bind();
        });
    }
    else {
        return false;
    }


}