$(document).ready(function () {
    $.validator.unobtrusive.parse(this);
});
class RegistroCargoRecursoModal {
    constructor() {
        this.modal = $("#cargoRecursoModal");
        this.titulo = $("#titulo");
        this.frmAccion = $("#frmCargoRecurso");
        this.codTipoRecurso = $("#CodTipoRecurso");
        this.cargoRecurso = $("#CargoRecurso");
        this.btnAceptar = $("#btnAceptarCargoRecurso");
    }
    configurarVentana(data, callback) {
        let itemInit = '<option value="">--Seleccione--</option>';
        //Ini: Inicio
        new ItemService().listar(TipoItemEnum.TipoRecurso, null, (response) => {
            let item = itemInit;
            response.forEach(x => {
                item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
            });
            this.codTipoRecurso.append(item);
            if (data)
                this.codTipoRecurso.val(data.codTipoRecurso);
            this.codTipoRecurso.selectpicker();
        }, false);
        //Fin: Inicio
        //Ini: Eventos
        this.btnAceptar.on("click", () => {
            if (this.frmAccion.valid()) {
                if (!this.model)
                    this.model = new Object();
                this.model.cargoRecurso = this.cargoRecurso.val().toUpperCase();
                this.model.codTipoRecurso = this.codTipoRecurso.val();
                this.model.tipoRecurso = this.codTipoRecurso.find("option:selected").text();
                if (callback(this.model))
                    this.modal.modal("hide");
                return false;
            }
            else
                this.frmAccion.addClass("was-validated");
        });
        //Fin: Eventos
        this.cargarData(data, true);
    }
    cargarData(data, inicio = false) {
        this.frmAccion.removeClass("was-validated");
        this.model = data;
        if (data) {
            this.btnAceptar.text("Editar");
            this.titulo.text("Edición de Partida de Recurso");
            this.cargoRecurso.val(data.cargoRecurso);
            if (!inicio)
                this.codTipoRecurso.selectpicker("val", data.codTipoRecurso);
        } else if (!inicio) {
            this.btnAceptar.text("Agregar");
            this.titulo.text("Nueva Partida de Recurso");
            this.frmAccion.find("input,select").val("");
            this.frmAccion.find("select").selectpicker("refresh");
        }
        this.modal.modal("show");
    }
}