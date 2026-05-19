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
$("#EditProfile").unbind('submit').bind('submit', function (e) {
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
                alert("Profile Updated Successfully!");
            }
        });
    }
});


function Bind() {

    $.get("/ManageStaffV2/Bind", function (data) {
        $("#box").html(data);
    });

}
function Crud(id) {
    $.get("/ManageStaffV2/Crud", { id: id }, function (data) {
        $("#box").html(data);
    });

}