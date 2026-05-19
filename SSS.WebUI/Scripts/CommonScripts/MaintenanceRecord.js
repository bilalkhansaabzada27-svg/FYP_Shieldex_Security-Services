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

    $.get("/ManageMaintenanceRecord/Bind", function (data) {
        $("#box").html(data);
    });

}
function Crud(id) {
    $.get("/ManageMaintenanceRecord/Crud", { id: id }, function (data) {
        $("#box").html(data);
    });

}

function Delete(id) {
    if (confirm("Are you sure you want to delete this?")) {
        $.get("/ManageMaintenanceRecord/Delete", { id: id }, function (data) {
            Bind();
        });
    }
    else {
        return false;
    }


}