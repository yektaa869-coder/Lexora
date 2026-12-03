document.addEventListener("DOMContentLoaded", function () {

    const confirmationForms = document.querySelectorAll(
        "form[data-confirm]"
    );

    confirmationForms.forEach(function (form) {

        form.addEventListener("submit", function (event) {

            const message = form.getAttribute("data-confirm");

            if (!window.confirm(message)) {
                event.preventDefault();
            }

        });

    });

});