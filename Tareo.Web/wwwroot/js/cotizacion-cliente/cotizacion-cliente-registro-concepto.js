$(document).ready(function () {
    $.validator.unobtrusive.parse(this);
});
class RegistroConceptoModal {
    constructor() {
        this.modal = $("#conceptoModal");
        this.keyConcepto = $("#KeyConcepto");
        this.codConcepto = $("#CodConcepto");
        this.codTipoConcepto = $("#CodTipoConcepto");
        this.codTipoPrecio = $("#frmConcepto #CodTipoPrecio");
        this.cantidadMeses = $("#frmConcepto #CantidadMeses");
        this.precio = $("#frmConcepto #Precio");
        this.titulo = $("#conceptoModal #titulo");
        this.btnAceptar = $("#btnAceptarConcepto");
        this.frmConcepto = $("#frmConcepto");
        this.model = null;
    }
    cargarData(data, editar, esInicio = false) {
        this.frmConcepto.removeClass("was-validated");
        this.model = data;
        if (data) {
            if (editar) {
                this.btnAceptar.text("Editar");
                this.titulo.text("Edición de Concepto");
                this.codConcepto.prop("disabled", true);
            } else {
                this.frmConcepto.find("input,select").prop("disabled", true);
                this.btnAceptar.hide();
                this.titulo.text("Consulta de Concepto");
            }
            this.precio.val(data.precio);
            this.cantidadMeses.val(data.cantidadMeses);
            this.keyConcepto.val(data.keyConcepto);
            if (!esInicio) {
                //this.codConcepto.prop("disabled", true);
                this.codConcepto.val(data.codConcepto).selectpicker("refresh");
                this.codTipoConcepto.val(data.codTipoConcepto).selectpicker("refresh").trigger("change");
                this.codTipoPrecio.val(data.codTipoPrecio).selectpicker("refresh");
            }
        } else if (!esInicio) {
            this.btnAceptar.text("Agregar").show();
            this.titulo.text("Nuevo Concepto");
            //this.codConcepto.prop("disabled", false);
            this.frmConcepto.find("input,select").val("").prop("disabled", false);
            this.frmConcepto.find("select").selectpicker("refresh");
        }
        this.modal.modal("show");
    }
    configurarVentana(data, editar, callback) {
        let itemInit = '<option value="">--Seleccione--</option>';
        let itemService = new ItemService();
        //Ini: Inicio
        itemService.listar(TipoItemEnum.TipoPrecio, null, (response) => {
            let item = itemInit;
            response.forEach(x => {
                item += '<option key="' + x.key + '" value="' + x.codigo + '">' + x.valor + '</option>';
            });
            this.codTipoPrecio.append(item);
            if (data) {
                this.codTipoPrecio.val(data.codTipoPrecio);
            }
            this.codTipoPrecio.selectpicker();
        }, true);
        itemService.listar(TipoItemEnum.Concepto, null, (response) => {
            let item = itemInit;
            response.forEach(x => {
                item += '<option key="' + x.key + '" value="' + x.codigo + '">' + x.valor + '</option>';
            });
            this.codConcepto.append(item);
            if (data) {
                this.codConcepto.val(data.codConcepto);
                if(!data.keyCotizacionCliente.includes("NW-"))
                    this.codConcepto.prop("disabled", true);
            }
            this.codConcepto.selectpicker();
        }, false);
        itemService.listar(TipoItemEnum.TipoConcepto, null, (response) => {
            let item = itemInit;
            response.forEach(x => {
                item += '<option key="' + x.key + '" value="' + x.codigo + '">' + x.valor + '</option>';
            });
            this.codTipoConcepto.append(item);
            if (data) {
                this.codTipoConcepto.val(data.codTipoConcepto).trigger("change");
            }
            this.codTipoConcepto.selectpicker();
        }, false);
        //Fin: Inicio
        //Ini: Eventos
        this.codTipoConcepto.on("change", (e) => {
            //es tareo manual
            if (e.currentTarget.value === "NTR") {
                if (!this.codTipoPrecio.val())
                    this.codTipoPrecio.val("3").selectpicker("refresh");
                this.codTipoPrecio.closest(".form-group").hide();
            } else {
                if (this.codTipoPrecio.val())
                    this.codTipoPrecio.val("").selectpicker("refresh");
                this.codTipoPrecio.closest(".form-group").show();
            }
        });
        this.btnAceptar.on("click", () => {
            if (this.frmConcepto.valid()) {
                if (!this.model)
                    this.model = new Object();
                this.model.keyConcepto = this.codConcepto.val();//this.keyConcepto.val();
                this.model.codConcepto = parseInt(this.codConcepto.val());
                this.model.concepto = this.codConcepto.find("option:selected").text();
                this.model.codTipoConcepto = this.codTipoConcepto.val();
                this.model.tipoConcepto = this.codTipoConcepto.find("option:selected").text();
                this.model.codTipoPrecio = this.codTipoPrecio.val();
                this.model.tipoPrecio = this.model.codTipoPrecio ? this.codTipoPrecio.find("option:selected").text() : "";
                this.model.precio = this.precio.val();
                this.model.cantidadMeses = this.cantidadMeses.val();
                this.model.vigente = true;
                if (callback(this.model))
                    this.modal.modal("hide");
                return false;
            } else
                this.frmConcepto.addClass("was-validated");
        });
        //Fin: Eventos
        this.cargarData(data, editar, true);
    }
}