$(document).ready(function () {
    $.validator.unobtrusive.parse(this);
});
class RegistroConceptoTareoModal {
    constructor() {
        this.modal = $("#conceptoModal");
        this.titulo = $("#conceptoModal #titulo");
        this.frmConcepto = $("#frmConcepto");
        this.cantidad = $("#frmConcepto #Cantidad");
        this.precio = $("#frmConcepto #Precio");
        this.montoTotal = $("#frmConcepto #MontoTotal");
    }
    cargarData(data) {
        this.titulo.html(`Nuevo costo de <b>${data.concepto}</b>`);
        this.frmConcepto.find("input").val("");
        this.precio.val(data.precio);
        this.frmConcepto.removeClass("was-validated");
        this.modal.modal("show");
    }
    configurarVentana(data, callback) {
        //Ini: Eventos
        this.cantidad.on("keyup", (e) => {
            this.montoTotal.val(parseFloat(this.precio.val()) * parseFloat(e.currentTarget.value));
        });
        $("#btnAceptarConcepto").on("click", () => {
            if (this.frmConcepto.valid()) {
                callback(this.cantidad.val());
                this.modal.modal("hide");
                return false;
            } else
                this.frmConcepto.addClass("was-validated");
        });
        //Fin: Eventos
        this.cargarData(data);
    }
}