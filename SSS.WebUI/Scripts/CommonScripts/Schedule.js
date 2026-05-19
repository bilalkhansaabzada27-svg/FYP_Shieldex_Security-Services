$("#Crud").unbind("submit").bind("submit", function (e) {
    e.preventDefault();
    var form = $(this);
    if (form.valid()) {
        var url = form.attr('action');
        $.post(url, form.serialize(), function (data) {
            if (data.status === 'success') {
                Bind();
                //showMessage('alert-success', data.message);
            }
            else if (data.status === 'error') {
                showMessage('alert-danger', data.message);
            }
            else if (data.status === 'info') {
                showMessage('alert-info', data.message);
            }
        });
    }
    return false;
});

function showMessage(alertClass, message) {
    var messageDiv = $('#message');
    var infoDiv = $('#infoAlert');
    var closeButton = messageDiv.find('.close');

    // Update the alert class and message content
    messageDiv.removeClass('alert-success alert-danger alert-info').addClass('alert ' + alertClass);
    messageDiv.html('<button type="button" class="close" aria-label="Close"><span aria-hidden="true">&times;</span></button>' + message);
    infoDiv.hide();
    messageDiv.show();

    // Smooth scroll to the message
    $('html, body').animate({
        scrollTop: messageDiv.offset().top - 100
    }, 200);

    // Auto-hide after 5 seconds
    setTimeout(function () {
        messageDiv.fadeOut('slow');
    }, 5000);

    // Hide the alert when the close button is clicked
    messageDiv.on('click', '.close', function () {
        messageDiv.hide();
    });
}


//$("#Crud").unbind("submit").bind("submit", function (e) {
//    e.preventDefault();

//    var form = $(this);
//    if (form.valid()) {

//        var abc = $("#Name").val();
//        var url = form.attr('action');
//        $.post(url, form.serialize(), function (data) {
//            if (data == '' || data == undefined) {

//                Bind();
//            }
//            else {
//                if (data == 'Scheduling Already Exist') {
//                    alert(data);
//                }
//            }
//        });
//    }
//    return false;
//});

$("#BindFindGuard").unbind("submit").bind("submit", function (e) {
    e.preventDefault();

    var form = $(this);
    if (form.valid()) {
        var abc = $("#Name").val();
        var url = form.attr('action');
        $.post('../../ManageScheduling/BindFindGuard', form.serialize(), function (data) {
            BindFindSession();
        });
    }
    return false;
});

function Bind() {

    $.get("/ManageScheduling/Bind", function (data) {
        $("#box").html(data);
    });

}
function Crud(id) {
    $.get("/ManageScheduling/Crud", { id: id }, function (data) {
        $("#box").html(data);
    });

}
function BindScheduleGuard() {
    $.get("/ManageScheduling/BindScheduleGuard", function (data) {
        $("#scheduleGuard").html(data);
    });
};
function BindFindSession() {
    $.get("/ManageScheduling/BindFindGuardSession",function (data) {
        $("#findGuard").html(data);
    });

}
$(".add").on("click", function () {
    debugger;
   // alert("ajajaja")
    var id = $(this).attr("data-Guards_ID");
    var GuardDateFrom = $(this).attr("data-GuardDateFrom");
    var GuardDateTo = $(this).attr("data-GuardDateTo");
    var abc = $(this).val();
    var ShiftTypeIdControl = 0;// $(this).closest('td').prev('td').find('select');
    var ShiftTypeId = 0;// ShiftTypeIdControl.val();
    var AssignmentTypeId = 0;// ShiftTypeIdControl.closest('td').prev('td').find('.AssignmentID').val();
    $.get("/ManageScheduling/AddToSchedule", { id: id, GuardDateFrom: GuardDateFrom, GuardDateTo: GuardDateTo, AssignmentTypeId: AssignmentTypeId, ShiftTypeId: ShiftTypeId }, function (data) {
        debugger;
        BindScheduleGuard();
        BindFindSession();
    });
    
});
//function BindScheduleGuardAdd(id, GuardDateFrom, GuardDateTo) {
//    debugger;
//    var abc = $(this).val();
 
   
//    var aaaa = $(this).closest('td').prev('td').find('select');
   
//    var name = $(this).closest('tr').children('.contact_name').text();
//    alert(aaaa + name + abc);
//    return;
//    var ShiftTypeId = $(".ShiftID").find('option:selected').val();
//    var AssignmentTypeId = $(".AssignmentID").find('option:selected').val();
//    $.get("/ManageScheduling/AddToSchedule", { id: id,GuardDateFrom: GuardDateFrom, GuardDateTo: GuardDateTo, AssignmentTypeId: AssignmentTypeId, ShiftTypeId: ShiftTypeId }, function (data) {
//        debugger;
//        BindScheduleGuard();
//        BindFindSession();
//    });
//};

function BindScheduleGuardRmv(id) {
    debugger;

    if (confirm("Are you sure you want to delete this?")) {
        $.get("/ManageScheduling/RemoveFromSchedule", { id: id }, function (data) {
            debugger;
            BindScheduleGuard();
        BindFindSession();

    });
    }
    else {
        return false;
    }
}

function UnScheduleGuard(id) {
    $("#dialog").dialog();
    $("#SelectedGuardId").val(id);
}
function SaveUnScheduleGuard() {
    debugger;
    var date = $(".dateUnSch").val();
   var id= $("#SelectedGuardId").val();
    $.get("/ManageScheduling/UnScheduleGuard", { id: id, date: date }, function (data) {
        $('div.ui-dialog').hide();
        //$('#dialog').dialog('close');
        BindScheduleGuard();
    });
}
function Delete(id) {
    if (confirm("Are you sure you want to delete this?")) {
        $.get("/ManageScheduling/Delete", { id: id }, function (data) {
            Bind();
        });
    }
    else {
        return false;
    }


}