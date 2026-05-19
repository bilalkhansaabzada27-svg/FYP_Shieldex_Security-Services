$("#Crud").unbind("submit").bind("submit", function (e) {
    e.preventDefault();
    debugger;

    var form = $(this);
    if (form.valid()) {
        debugger;

        var abc = $("#Name").val();
        var url = form.attr('action');
        $.post(url, form.serialize(), function (data) {
            if (data == '' || data == undefined) {

                Bind();
            }
            else {
            }
        });
    }
    return false;
});

$("#AddEntry").unbind("submit").bind("submit", function (e) {
    debugger;
    e.preventDefault();
    debugger;

    var form = $(this);
    $.post('../../ManageVouchers/AddEntry', form.serialize(), function (data) {
        BindEntries();
        });
    return false;
});
function BindEntries() {
    debugger;
    $.get("../../ManageVouchers/GeneralEntryBind", function (data) {
        debugger;
        $("#entries").html(data);
            var sum1 = 0;
            $("#entries .amnt1").each(function () {
                sum1 += +$(this).val();
            });
            var sum2 = 0;
            $("#entries .amnt2").each(function () {
                sum2 += +$(this).val();
            });
            
        //$("#entries .amnt").each(function () {
        //        sumDebit += parseInt($(this).val());
        //        sumCredit += parseInt($(this).val());
        //});
            if (sum1 != sum2) {
            $("#textDanger").text("Credit and Debit Amount Must be Equal");
            $('#send').prop('disabled', true);
        } else {
            $('#send').prop('disabled', false);
        }
    });
}
function RemoveEntry(id) {
    debugger;
    if (confirm("Are you sure you want to delete this?")) {
        $.get("/ManageVouchers/RemoveEntry", { id: id }, function (data) {
            BindEntries();
        });
    }
    else {
        return false;
    }
}
function Bind() {

    $.get("/ManageVouchers/Bind", function (data) {
        $("#box").html(data);
    });

}
function Crud(id) {
    $.get("/ManageVouchers/Crud", { id: id }, function (data) {
        $("#box").html(data);
        BindEntries();
    });

}
function Delete(id) {
    if (confirm("Are you sure you want to delete this?")) {
        $.get("/ManageVouchers/Delete", { id: id }, function (data) {
            Bind();
        });
    }
    else {
        return false;
    }


}

function VoucherDetail(id) {
    $.get("/ManageVouchers/VoucherDetail", { id: id }, function (data) {
        $("#box").html(data);
    });

}