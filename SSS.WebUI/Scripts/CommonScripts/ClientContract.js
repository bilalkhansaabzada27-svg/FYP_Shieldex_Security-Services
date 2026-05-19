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
                if (res == "Contract Already Exist") {
                    alert(res);
                } else {
                    Bind();
                }
                    
            }
        });
    }
});



function Bind() {

    $.get("/ManageClientContract/Bind", function (data) {
        $("#box").html(data);
    });

}
function Crud(id) {
    $.get("/ManageClientContract/Crud", { id: id }, function (data) {
        $("#box").html(data);
    });

}