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

$("#BindAttachment").unbind('submit').bind('submit', function (e) {//Save
    e.preventDefault();
    var form = $(this);
    if (form.valid()) {
        var formData = new FormData(form[0]);
        $.ajax({
            type: "POST",
            url: $(form).prop("action"),
            data: formData,
            contentType: false, //this is requireded please see answers above
            processData: false, //this is requireded please see answers above
            error: function (err) {
               
            },
            success: function (res) {
                $("#attachedGuard").html(res);
            }
        });
    }
});



$("#BindEducation").unbind("submit").bind("submit", function (e) {
    e.preventDefault();
    debugger;

    var form = $(this);
    if (form.valid()) {
        debugger;
        var abc = $("#Name").val();
        var url = form.attr('action');
        $.post('../../ManageGuards/BindEducation', form.serialize(), function (data) {
            $("#degreeGuard").html(data);
        });
    }
    return false;
});

//$("#BindAttachment").unbind("submit").bind("submit", function (e) {
//    e.preventDefault();
//    debugger;

//    var form = $(this);
//    if (form.valid()) {
//        debugger;
//        var abc = $("#Name").val();
//        var url = form.attr('action');
//        $.post('../../ManageGuards/BindAttachment', form.serialize(), function (data) {
//            $("#attachedGuard").html(data);
//        });
//    }
//    return false;
//});
function RemoveEducation(id) {
    debugger;
    $.get("/ManageGuards/RemoveEducation", { id: id} ,function (data) {
        $("#degreeGuard").html(data);
    });
}

function RemoveAttachement(id) {
    $.get("/ManageGuards/RemoveAttachement", { id: id }, function (data) {
        $("#attachedGuard").html(data);
    });
}
function Bind() {
    $.get("/ManageGuards/Bind", function (data) {
        $("#box").html(data);
    });

}
function Crud(id) {
    $.get("/ManageGuards/Crud", { id: id }, function (data) {
        $("#box").html(data);
    });

}
function Delete(id) {
    $.get("/ManageGuards/Delete?id=" + id, function (data) {

    });
    Bind();
}

$("#CrudClientMessage").unbind('submit').bind('submit', function (e) {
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
                BindClientMessage();
            }
        });
    }
});

function BindClientMessage() {
    $.get("/ManageSystemAlerts/ClientMessagesIndex", function (data) {
        $("#box").html(data);
    });

}
function CrudClientMessage(id) {
    $.get("/ManageSystemAlerts/SendClientMessages", { id: id }, function (data) {
        $("#box").html(data);
    });

}