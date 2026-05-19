$("#CrudDocuments").unbind('submit').bind('submit', function (e) {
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
                toastr.error(err, 'Shift!', { timeOut: 5000 })
            },
            success: function (res) {
                BindDocuments();
            }
        });
    }
});

function BindDocuments() {
    $.get("/ManageHRPayroll/BindDocuments", function (data) {
        $("#box").html(data);
    });
}

function CrudDocuments(id) {
    $.get("/ManageHRPayroll/CrudDocuments", { id: id }, function (data) {
        $("#box").html(data);
    });
}

//$("#CrudGuardShift button").click(function (ev) {
//    ev.preventDefault()// cancel form submission
//    var ShiftType_ID = $("#ShiftType_ID").val();
//    var Title = $("#Title").val();
//    var ShiftStartTime = $("#ShiftStartTime").val();
//    var ShiftEndTime = $("#ShiftEndTime").val();
//    $.ajax({
//        type: "POST",
//        url: "/ManageHRPayroll/CrudGuardShift",
//        data: "{Title:'" + Title + "', ShiftStartTime:'" + ShiftStartTime + "', ShiftEndTime:'" + ShiftEndTime + "', ShiftType_ID:" + ShiftType_ID + "}",
//        contentType: "application/json; charset=utf-8",
//        datatype: "json",
//        success: function (response) {
//            BindGuardShifts();
//            toastr.success('Shift added Successfully, Thanks.', 'Shift!', { timeOut: 5000 })
//        },
//        error: function (response) {
//            toastr.error('Server error. Contact to admin, Warning.', 'Shift!', { timeOut: 5000 })
//        }
//    });
//});