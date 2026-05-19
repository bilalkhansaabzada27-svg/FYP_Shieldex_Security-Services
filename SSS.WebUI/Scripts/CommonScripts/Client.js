//$("#Crud").unbind("submit").bind("submit", function (e) {
//    e.preventDefault();
//    debugger;

//    var form = $(this);
//    if (form.valid()) {
//        debugger;

//        var abc = $("#Name").val();
//        var url = form.attr('action');
//        $.post(url, form.serialize(), function (data) {
//            if (data == '' || data == undefined) {

//                Bind();
//            }
//            else {
//            }
//        });
//    }
//    return false;
//});

$("#Crud").unbind('submit').bind('submit', function (e) {
    e.preventDefault();
    var form = $(this);
    if (form.valid()) {
        var formData = new FormData(form[0]);
        $.ajax({
            type: "POST",
            url: $(form).prop("action"),
            data: formData,
            contentType: false,
            processData: false,
            error: function (err) {
                alert(err);
            },
            success: function (res) {
                Bind();
            }
        });
    }
});

function Bind() {

    $.get("/ManageClients/Bind", function (data) {
        $("#box").html(data);
    });

}
function Crud(id) {
    $.get("/ManageClients/Crud", { id: id }, function (data) {
        $("#box").html(data);
    });

}