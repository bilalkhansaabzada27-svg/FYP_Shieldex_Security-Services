$("#Crud").unbind("submit").bind("submit", function (e) {
    e.preventDefault();
    var chk = '';
    debugger;
    $('input[type=checkbox]:checked').each(function (i, v) {
        chk = chk  + ($(this).val()) +",";
    });
    $("#chkbox").val(chk);
    var form = $(this);
    if (form.valid()) {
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

    $.get("/ManageUserRights/Bind", function (data) {
        $("#box").html(data);
    });

}
function Crud(id) {
    $.get("/ManageUserRights/Crud", { id: id }, function (data) {
        $("#box").html(data);
    });

}