$("#Crud").unbind("submit").bind("submit", function (e) {
    e.preventDefault();
    var form = $(this);
    if (form.valid()) {
        var abc = $("#Name").val();
        var url = form.attr('action');
        $.post(url, form.serialize(), function (data) {
            if (data != '-1') {
                Bind();
            }
            else if (data == '-1')
            {
                toastr.error('Leave already exist in this date!', 'Leave!', { timeOut: 5000 })
            }
            else {
                toastr.error(data, 'Leave!', { timeOut: 5000 })
            }
        });
    }
    return false;
});

$("#SickLeaves").unbind("submit").bind("submit", function (e) {
    e.preventDefault();

    var form = $(this);
    if (form.valid()) {
        var url = form.attr('action');
        var formData = new FormData(this);

        $.ajax({
            url: url,
            type: 'POST',
            data: formData,
            processData: false, // Important! Prevent jQuery from converting the data into a query string
            contentType: false, // Important! Ensures the content type is set correctly for file uploads
            success: function (data) {
                if (data != '-1') {
                    Bind();
                } else if (data == '-1') {
                    toastr.error('Leave already exists for this date!', 'Leave!', { timeOut: 5000 });
                } else {
                    toastr.error(data, 'Leave!', { timeOut: 5000 });
                }
            },
            error: function (xhr, status, error) {
                toastr.error('An error occurred while submitting the form. Please try again.', 'Error!', { timeOut: 5000 });
            }
        });
    }
    return false;
});

$("#FuneralLeaves").unbind("submit").bind("submit", function (e) {
    e.preventDefault();

    var form = $(this);
    if (form.valid()) {
        var url = form.attr('action');
        var formData = new FormData(this);

        $.ajax({
            url: url,
            type: 'POST',
            data: formData,
            processData: false, // Important! Prevent jQuery from converting the data into a query string
            contentType: false, // Important! Ensures the content type is set correctly for file uploads
            success: function (data) {
                if (data != '-1') {
                    Bind(); 
                } else if (data == '-1') {
                    toastr.error('Leave already exists for this date!', 'Leave!', { timeOut: 5000 });
                } else {
                    toastr.error(data, 'Leave!', { timeOut: 5000 });
                }
            },
            error: function (xhr, status, error) {
                toastr.error('An error occurred while submitting the form. Please try again.', 'Error!', { timeOut: 5000 });
            }
        });
    }
    return false;
});

function Bind() {
    $.get("/ManageGuardsLeave/Bind", function (data) {
        $("#box").html(data);
    });

}
function Crud(id) {
    $.get("/ManageGuardsLeave/Crud", { id: id }, function (data) {
        $("#box").html(data);
    });

}
function Delete(id) {
    if (confirm("Are you sure you want to delete this?")) {
        $.get("/ManageGuardsLeave/Delete", { id: id }, function (data) {
            Bind();
        });
    }
    else {
        return false;
    }
}

function BindGuardLeaveBalance() {
    $.get("/ManageGuardsLeave/BindGuardLeaveBalance", function (data) {
        $("#box").html(data);
    });
}

function CrudFuneralLeave(id) {
    $.get("/ManageGuardsLeave/FuneralLeave", { id: id }, function (data) {
        $("#box").html(data);
    });
    
}
function CrudSickLeave(id) {
    $.get("/ManageGuardsLeave/SickLeave", { id: id }, function (data) {
        $("#box").html(data);
    });
}
function CrudGuardLeaveBalance(id) {
    $.get("/ManageGuardsLeave/CrudGuardLeaveBalance", { id: id }, function (data) {
        $("#box").html(data);
    });
}

$("#CrudGuardLeaveBalance").unbind("submit").bind("submit", function (e) {
    e.preventDefault();
    var form = $(this);
    if (form.valid()) {
        var url = form.attr('action');
        $.post(url, form.serialize(), function (data) {
            if (data == '') {
                toastr.success('Leave balance added Successfully, Thanks.', 'Leave Balance!', { timeOut: 5000 })
                BindGuardLeaveBalance();
            }
            else {
                toastr.error('Server error. Contact to admin, Warning.', 'Leave Balance!', { timeOut: 5000 })
            }
        });
    }
    return false;
});

function BindGuardShifts() {
    $.get("/ManageGuardsLeave/BindGuardShifts", function (data) {
        $("#box").html(data);
    });
}

function CrudGuardShift(id) {
    $.get("/ManageGuardsLeave/CrudGuardShift", { id: id }, function (data) {
        $("#box").html(data);
    });
}

$("#CrudGuardShift button").click(function (ev) {
    ev.preventDefault()// cancel form submission
    var ShiftType_ID = $("#ShiftType_ID").val();
    var Title = $("#Title").val();
    var ShiftStartTime = $("#ShiftStartTime").val();
    var ShiftEndTime = $("#ShiftEndTime").val();
    $.ajax({
        type: "POST",
        url: "/ManageGuardsLeave/CrudGuardShift",
        data: "{Title:'" + Title + "', ShiftStartTime:'" + ShiftStartTime + "', ShiftEndTime:'" + ShiftEndTime + "', ShiftType_ID:" + ShiftType_ID + "}",
        contentType: "application/json; charset=utf-8",
        datatype: "json",
        success: function (response) {
            BindGuardShifts();
            toastr.success('Shift added Successfully, Thanks.', 'Shift!', { timeOut: 5000 })
        },
        error: function (response) {
            toastr.error('Server error. Contact to admin, Warning.', 'Shift!', { timeOut: 5000 })
        }
    });

});

