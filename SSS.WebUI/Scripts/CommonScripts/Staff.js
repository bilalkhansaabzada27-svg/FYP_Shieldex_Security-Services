$("#Crud").unbind('submit').bind('submit', function (e) {
    debugger;
    e.preventDefault();
    var form = $(this);
    if (form.valid()) {
        var formData = new FormData(form[0]);
        debugger;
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
                debugger;
                Bind();
            }
        });
    }
});
$("#EditProfile").unbind('submit').bind('submit', function (e) {
    debugger;
    e.preventDefault();
    var form = $(this);
    if (form.valid()) {
        var formData = new FormData(form[0]);
        debugger;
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
                alert("Profile Updated Successfully!");
            }
        });
    }
});


function Bind() {

    $.get("/ManageStaff/Bind", function (data) {
        $("#box").html(data);
    });

}
function Crud(id) {
    $.get("/ManageStaff/Crud", { id: id }, function (data) {
        $("#box").html(data);
    });

}