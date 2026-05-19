//$("#BindGuards").unbind("submit").bind("submit", function (e) {
//    e.preventDefault();
//    debugger;
//    var form = $(this);
//    if (form.valid()) {
//        var abc = $("#Name").val();
//        var url = form.attr('action');
//        $.post(url, form.serialize(), function (data) {
//            alert(data);
//            if (data != null ) {
//                $("#attGuard").html(data);
//            }
//            else {
//                Bind();
//            }
//        });
//    }
//    return false;
//});
var isSubmitting = false;  // Flag to check if form is already submitting

function blockUIlayout() {
    $('#block-ui-overlay').show();  // Show the blocking overlay
}

function unblockUIlayout() {
    $('#block-ui-overlay').hide();  // Hide the blocking overlay
}

$("#submitBtn").off('click').on('click', function (e) {
    e.preventDefault();  // Prevent default form submission

    // Check if the form is already being submitted
    if (isSubmitting) {
        return false;  // Prevent additional submissions
    }

    var form = $("#BindGuardList");

    if (form.valid()) {
        blockUIlayout();  // Block UI when form is valid and submission starts

        var url = form.attr('action');

        // Set the flag to true to indicate form is submitting
        isSubmitting = true;

        $.post(url, form.serialize(), function (data) {
            $("#attGuard").html(data);
            unblockUIlayout();  // Unblock UI after response
            isSubmitting = false;  // Reset the flag once the request completes
        }).fail(function () {
            unblockUIlayout();  // Unblock UI even if there's an error
            isSubmitting = false;  // Reset the flag on failure
        });
    }
});

//$("#submitBtn").click(function (e) {
//    blockUI();
//    e.preventDefault();
//    var form = $("#BindGuardList");
//    if (form.valid()) {
//        var url = form.attr('action');
//        $.post(url, form.serialize(), function (data) {
//            $("#attGuard").html(data);
//            unblockUI();
//        });
//    }
//    return false;
//});

$("#LoadAttendanceReport").unbind("submit").bind("submit", function (e) {
    e.preventDefault();
    debugger;

    var form = $(this);
    if (form.valid()) {
        debugger;

        //var abc = $("#Name").val();
        var url = form.attr('action');
        $.post(url, form.serialize(), function (data) {
            $("#loadAttendance").html(data);
        });
    }
    return false;
});

function Bind() {

    $.get("/ManageAttendance/Bind", function (data) {
        $("#box").html(data);
    });

}
function MarkAttendance() {
    $.get("/ManageAttendance/MarkAttendance", function (data) {
        $("#box").html(data);
    });

}
function BindGuardsEdit(id) {
    debugger;
    $.get("/ManageAttendance/BindGuardsEdit", {id:id}, function (data) {
        $("#box").html(data);
    });
}
function BindReplacement(id,shift,date) {
    $.get("/ManageAttendance/BindReplacement", { id: id, shift: shift, date: date }, function (data) {
        $("#box").html(data);
    });
}

function Delete(id) {
    if (confirm("Are you sure you want to delete this?")) {
        $.get("/ManageAttendance/Delete", { id: id }, function (data) {
            Bind();
        });
    }
    else {
        return false;
    }
}

//$("#MarkAttendanceCheckInOut button").click(function (ev) {
//    ev.preventDefault()// cancel form submission
//    var subButn = $(this).attr("value");
//    $.ajax({
//        type: "POST",
//        url: "/ManageAttendance/MarkAttendanceCheckInOut",
//        data: "{submit:'" + subButn + "'}",
//        contentType: "application/json; charset=utf-8",
//        datatype: "json",
//        success: function (response) {
//            BindCheckInOutList();
//        },
//        error: function (response) {
//            alert(response);
//        }
//    });

//});

//function BindCheckInOutList() {
//    $.get("/ManageAttendance/BindCheckInOutList", function (data) {
//        $("#box").html(data);
//    });
//}

$("#MarkAttendanceCheckInOut button").click(function (ev) {
    ev.preventDefault()// cancel form submission
    var subButn = $(this).attr("value");
    $.ajax({
        type: "POST",
        url: "/ManageAttendance/MarkAttendanceCheckInOut",
        data: "{submit:'" + subButn + "'}",
        contentType: "application/json; charset=utf-8",
        datatype: "json",
        success: function (response) {
            if (response != "") {
                toastr.error(response, 'Warning!', { timeOut: 5000 })
            }
            else {
                toastr.success(subButn + ' Successfully, Thanks.', 'Attendance!', { timeOut: 5000 })
                window.location.href = "/ManageAttendance/MarkAttendanceCheckInOut";
            }
            //BindCheckInOutList();
            
        },
        error: function (response) {
            toastr.error('Please first apply attendance for today.', 'Warning!', { timeOut: 5000 })
            //alert(response);
            //if (response != "") {
            //    alert("sdfsdgf");
            //    toastr.error("sdfsdffdgdf", 'Warning!', { timeOut: 5000 })
            //}
            //else {
            //    alert("wwwwwwwwwww");
            //    toastr.error('Please first apply attendance for today.', 'Warning!', { timeOut: 5000 })
            //}
        }
    });

});

function BindCheckInOutList() {
    $.get("/ManageAttendance/BindCheckInOutList", function (data) {
        $("#attInOutList").html(data);
    });
}

function MarkAttendanceCheckInOut() {
    $.get("/ManageAttendance/MarkAttendanceCheckInOut", function (data) {
        $("#box").html(data);
    });
}

function BindCheckInOutHistoryReport() {
    $.get("/ManageAttendance/BindCheckInOutHistoryReport", function (data) {
        $("#box").html(data);
    });
}

$("#AutoCheckout button").click(function (ev) {
    ev.preventDefault()// cancel form submission
    $.ajax({
        type: "POST",
        url: "/ManageAttendance/AutoCheckout",
        data: "",
        contentType: "application/json; charset=utf-8",
        datatype: "json",
        success: function (response) {
            //BindCheckInOutList();
        },
        error: function (response) {
            alert(response);
        }
    });

});

$("#BindGuardsForChangeShift").unbind("submit").bind("submit", function (e) {
    e.preventDefault();
    var form = $(this);
    if (form.valid()) {
        var url = form.attr('action');
        $.post(url, form.serialize(), function (data) {
            if (data != null) {
                $("#attGuard").html(data);
            }
            else {
                Bind();
            }
        });
    }
    return false;
});