var today = new Date();
var todayFormatted = ('0' + today.getDate()).slice(-2) + "-" + ('0' + (today.getMonth() + 1)).slice(-2) + "-" + today.getFullYear();
$('#DateFrom').val(todayFormatted);
$('#DateTo').val(todayFormatted);

$('#clientdropdown').change(function () {
    var displayId = $(this).val();
    if (displayId) {
        $.ajax({
            url: "/ManagePatrol/GetScheduleDates",
            type: 'GET',
            data: { displayId: displayId },
            success: function (response) {
                $('#DateFrom').val(response.DateFrom || todayFormatted);
                $('#DateTo').val(response.DateTo || todayFormatted);
            },
            error: function () {
                console.log("An error occurred while fetching the schedule dates.");
            }
        });
    } else {
        $('#DateFrom').val(todayFormatted);
        $('#DateTo').val(todayFormatted);
    }
});

function Bind() {
    $.get("/ManagePatrol/Bind", function (data) {
        $("#box").html(data);
        $('.selectpicker').selectpicker('refresh');
    });

}

//$("#Crud").unbind('submit').bind('submit', function (e) {
//    debugger;
//    e.preventDefault();
//    var form = $(this);
//    var todate = $('#DateTo').val();
//    var fromdate = $('#DateFrom').val();
//    if (form.valid()) {
//        var formData = new FormData(form[0]);

//        var formattedToDate = moment(todate, 'DD-MM-YYYY').format('YYYY-MM-DD');
//        var formattedFromDate = moment(fromdate, 'DD-MM-YYYY').format('YYYY-MM-DD');

//        formData.append('DateTo', formattedToDate);
//        formData.append('DateFrom', formattedFromDate);
//        console.log('DateFrom:', $('#DateFrom').val());
//        console.log('DateTo:', $('#DateTo').val());
//        $.ajax({
//            type: "POST",
//            url: $(form).prop("action"),
//            data: formData,
//            contentType: false,
//            processData: false,
//            error: function (err) {
//                alert(err);
//            },
//            success: function (res) {
//                Bind();
//            }
//        });
//    }
//    if (!form.valid()) {
//        console.log("Form is invalid.");
//        console.log(form.validate().errorList); // Logs the validation errors
//    }

//});
function submitForm(event) {
    event.preventDefault(); // Prevent default form submission

    var formData = {
        PatrolID: $('#Crud input[name="PatrolID"]').val(),
        DisplayId: $('#clientdropdown').val(),
        DateFrom: $('#DateFrom').val(),
        DateTo: $('#DateTo').val(),
        PatrolStatus: $('#Crud select[name="PatrolStatus"]').val(),
        Remarks: $('#Crud textarea[name="Remarks"]').val()
    };

    console.log("Raw DateFrom:", formData.DateFrom);
    console.log("Raw DateTo:", formData.DateTo);

    // Convert DateFrom and DateTo to correct format before sending
    formData.DateFrom = formatDateForServer(formData.DateFrom);
    formData.DateTo = formatDateForServer(formData.DateTo);

    console.log("Formatted DateFrom:", formData.DateFrom);
    console.log("Formatted DateTo:", formData.DateTo);

    $.ajax({
        url: "/ManagePatrol/Create", // The controller action
        type: 'POST',
        data: formData,
        success: function (response) {
            if (response.success) {
                Bind();
            } else {
                $('#errormessage').text(response.message); 
                $('#errormessage').show();
            }
        },
        error: function (xhr, status, error) {
            console.log('Error: ' + xhr.responseText);
        }
    });
}

function formatDateForServer(dateString) {
    if (!dateString) return null;

    // Split the date string assuming it's in dd-MM-yyyy format
    var parts = dateString.split('-');
    if (parts.length !== 3) return null;

    var day = parseInt(parts[0]);
    var month = parseInt(parts[1]) - 1; // Months are zero-based in JavaScript Date object
    var year = parseInt(parts[2]);

    var dateObj = new Date(year, month, day);

    // Check if the date is valid
    if (isNaN(dateObj.getTime())) return null;

    // Format the date manually to avoid timezone issues
    var yearFormatted = dateObj.getFullYear();
    var monthFormatted = ('0' + (dateObj.getMonth() + 1)).slice(-2); // Ensure two-digit month
    var dayFormatted = ('0' + dateObj.getDate()).slice(-2); // Ensure two-digit day

    return yearFormatted + '-' + monthFormatted + '-' + dayFormatted; // Return 'yyyy-MM-dd'
}


//function formatDateForServer(dateString) {
//    if (!dateString) return null;

//    // Split the date string assuming it's in dd-MM-yyyy format
//    var parts = dateString.split('-');
//    if (parts.length !== 3) return null;

//    var day = parts[0];
//    var month = parts[1] - 1; // Months are zero-based in JavaScript Date object
//    var year = parts[2];

//    var dateObj = new Date(year, month, day);

//    // Check if the date is valid
//    if (isNaN(dateObj)) return null;

//    return dateObj.toISOString().split('T')[0]; // Convert to 'yyyy-MM-dd'
//}

function CrudPatrol(PatrolID) {
    $.get("/ManagePatrol/Create", { PatrolID: PatrolID }, function (data) {
        $("#box").html(data);
    });

}

$('#filterpatrol').change(function () {
    debugger;
    var selectedDisplayId = $(this).val(); // Get the selected Display ID

    // Send AJAX request to the controller
    $.ajax({
        url: "/ManagePatrol/FilteredPatrols",
        type: 'GET',
        data: { displayId: selectedDisplayId },
        success: function (response) {
            $('#datatable2 tbody').empty(); // Clear current table rows

            // Add the filtered patrol data to the table
            $('#datatable2 tbody').append(response);
        },
        error: function () {
            console.log("An error occurred while filtering patrols.");
        }
    });
});
$(function () {
    $('.selectpicker').selectpicker();
});