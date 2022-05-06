$(document).ready(function () {
    $.validator.unobtrusive.parse(this);
});
class RegistroAdjuntoModal {
    constructor() {
        this.modal = $("#adjuntoModal");
        this.titulo = $("#titulo");
        this.frmAccion = $("#frmAdjunto");
        this.fileAdjunto = $("#FileAdjunto");
        this.lnkAdjunto = $("#lnkAdjunto");
        this.descripcion = $("#Descripcion");
        this.btnAceptar = $("#btnAceptarAdjunto");
        this.tipoAdjunto = null;
    }
    cargarData(data, tipo) {
        this.tipoAdjunto = tipo;
        $('.custom-file-label').html("");
        this.frmAccion.removeClass("was-validated");
        this.frmAccion.find("input").val("");
        this.model = data;
        if (data) {
            this.btnAceptar.text("Editar");
            this.titulo.text(`Edición de Adjunto de ${tipo === 'FA' ? "Factura" : "Hes"}`);
            this.descripcion.val(data.descripcion);
            this.lnkAdjunto.show();
            if (this.model.ruta) {
                this.lnkAdjunto.attr("href", `${URL_BASE}apifileclient/index/${this.model.ruta}`);
            } else {
                window.URL = window.URL || window.webkitURL;
                this.lnkAdjunto.attr("href", window.URL.createObjectURL(this.model.fileAdjunto));
            }
        } else {
            this.btnAceptar.text("Agregar");
            this.titulo.text(`Nuevo Adjunto de ${tipo === 'FA' ? "Factura" : "Hes"}`);
            this.lnkAdjunto.hide();
        }
        this.modal.modal("show");
    }
    configurarVentana(data, tipo, callback) {
        //Ini: Eventos
        this.btnAceptar.on("click", () => {
            if (this.frmAccion.valid()) {
                if (!this.model)
                    this.model = new Object();
                this.model.tipoAdjunto = this.tipoAdjunto;
                this.model.descripcion = this.descripcion.val().toUpperCase();
                if (this.fileAdjunto[0].files.length > 0)
                    this.model.fileAdjunto = this.fileAdjunto[0].files[0];
                if (callback(this.model))
                    this.modal.modal("hide");
                return false;
            }
            else
                this.frmAccion.addClass("was-validated");
        });
        this.fileAdjunto.on("change", (e) => {
            $(e.currentTarget).next('.custom-file-label').html(e.currentTarget.value.replace('C:\\fakepath\\', ''));
        });
        //Fin: Eventos
        this.cargarData(data, tipo);
    }
} 