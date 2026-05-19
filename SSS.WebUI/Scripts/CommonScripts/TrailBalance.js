$("#LoadTrailBalance").unbind("submit").bind("submit", function (e) {
    e.preventDefault();
    debugger;

    var form = $(this);
    if (form.valid()) {
        debugger;

        var abc = $("#Name").val();
        var url = form.attr('action');
        $.post(url, form.serialize(), function (data) {
            $("#loadTrailBalance").html(data);
        });
    }
    return false;
});

function Crud(id) {
    $.get("/ManageReports/TrailBalance", { id: id }, function (data) {
        $("#box").html(data);
    });

}