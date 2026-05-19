function BindShiftProof() {
    $.get('/GuardShiftProof/Bind', function (data) {
        $("#box").html(data);
    });
}
function CrudShiftProof(id) {
    $.get('/GuardShiftProof/Create', { id: id }, function (data) {
        $("#box").html(data);
    });
}
//$("#CrudShft").unbind("submit").bind("submit", function (e) {
//    debugger;
//    e.preventDefault();
//    var form = $(this);
//    if (form.valid()) {
//        var url = form.attr('action');
//        $.post(url, form.serialize(), function (data) {
//            BindShiftProof();
//        });
//    }
//    return false;
//});
$("#CrudShft").unbind('submit').bind('submit', function (e) {
    e.preventDefault();
    debugger;
    var form = $(this);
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
                BindShiftProof();
            }
        });
    
});