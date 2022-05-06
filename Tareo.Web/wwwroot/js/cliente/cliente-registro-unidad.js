$(document).ready(function () {
    $.validator.unobtrusive.parse(this);
});
class RegistroUnidadModal {
    constructor() {
        this.unidadCliente = $("#UnidadCliente");
        this.modal = $("#unidadModal");
        this.titulo = $("#titulo");
        this.btnAceptar = $("#btnAceptarUnidad");
        this.frmAccion = $("#frmUnidad");
        this.model = null;
    }
    cargarData(data) {
        this.frmAccion.removeClass("was-validated");
        this.model = data;
        if (data) {
            this.btnAceptar.text("Editar");
            this.titulo.text("Edición de Unidad");
            this.unidadCliente.val(data.unidadCliente);
        } else {
            this.btnAceptar.text("Agregar");
            this.titulo.text("Nueva Unidad");
            this.frmAccion.find("input").val("");
        }
        this.modal.modal("show");
    }
    configurarVentana(data, callback) {
        //Ini: Eventos
        this.btnAceptar.on("click", () => {
            if (this.frmAccion.valid()) {
                if (!this.model)
                    this.model = new Object();
                this.model.unidadCliente = this.unidadCliente.val().toUpperCase();
                if (callback(this.model))
                    this.modal.modal("hide");
                return false;
            }
            else
                this.frmAccion.addClass("was-validated");
        });
        //Fin: Eventos
        this.cargarData(data);
    }
}