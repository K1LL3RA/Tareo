$(document).ready(function () {
    $('input:submit').on("click", () => {
        if ($("#frmAccion").valid())
            $("#loading").fadeIn();
        else
            $("#frmAccion").addClass("was-validated");
    });
});