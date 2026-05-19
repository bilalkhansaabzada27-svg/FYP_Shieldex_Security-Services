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

              //  alert(data);
                Bind();
            }
            else {

                alert('Please Create Contract before Generating the Invoice.');

            }
        });
    }
    return false;
});

$("#Edit").unbind("submit").bind("submit", function (e) {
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
function Bind() {

    $.get("/ManageBilling/Bind", function (data) {
        $("#box").html(data);
    });

}
function Crud(id) {
    $.get("/ManageBilling/Crud", { id: id }, function (data) {
        $("#box").html(data);
    });

}
function Edit(id) {
    $.get("/ManageBilling/Edit", { id: id }, function (data) {
        $("#box").html(data);
    });

}
function BillingDetail(id) {
    $.get("/ManageBilling/BillingDetail", { id: id }, function (data) {
        $("#box").html(data);
    });

}
function BillingPrint(BillingHeadID,Client_ID) {
    if (BillingHeadID > 0) {
       // var url = '../../ManageBilling/BillingPrint' + '?id=' + id; // BillingPrintV2
        var url = '../../ManageBilling/BillingPrintV2' + '?BillingHead_ID=' + BillingHeadID + "&Client_ID=" + Client_ID; // BillingPrintV2

        window.open(url, "_blank");
    }
    
}