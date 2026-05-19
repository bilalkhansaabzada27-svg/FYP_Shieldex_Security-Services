$(document).ready(function () {
    $('form').on('submit', function (e) {
        var form = $(this);
        var invalidFields = form.find('.input-validation-error');

        if (invalidFields.length > 0) {
            e.preventDefault();
            var firstInvalidField = invalidFields.first();

            $('html, body').animate({
                scrollTop: firstInvalidField.offset().top - 100
            }, 500);

            firstInvalidField.focus();
            return false;
        }
    });
});