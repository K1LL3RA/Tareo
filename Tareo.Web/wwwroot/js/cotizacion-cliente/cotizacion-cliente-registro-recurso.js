$(document).ready(function () {
    $.validator.unobtrusive.parse(this);
});
class RegistroRecursoModal {
    constructor() {
        this.modal = $("#recursoModal");
        this.keyRecurso = $("#KeyRecurso");
        this.keyCotizacionCliente = $("#KeyCotizacionCliente");
        this.nombres = $("#Nombres");
        this.codCargoRecurso = $("#CodCargoRecurso");
        this.codTipoPrecio = $("#frmRecurso #CodTipoPrecio");
        this.cantidadMeses = $("#frmRecurso #CantidadMeses");
        this.observacion = $("#frmRecurso #Observacion");
        this.precio = $("#frmRecurso #Precio");
        this.titulo = $("#recursoModal #titulo");
        this.btnAceptar = $("#btnAceptarRecurso");
        this.btnBuscar = $("#btnBuscarRecurso");
        this.model = null;
        this.codContratoCliente = null;
        this.busquedaRecursoModal = null;
    }
    cargarData(data, editar, esInicio = false) {
        this.frmRecurso.removeClass("was-validated");
        this.model = data;
        if (data) {
            if (editar) {
                this.nombres.prop("disabled", true);
                this.btnAceptar.text("Editar");
                this.titulo.text("Edición de Recurso");
            } else {
                this.frmRecurso.find("input,select").prop("disabled", true);
                this.btnAceptar.hide();
                this.titulo.text("Consulta de Recurso");
            }
            this.btnBuscar.hide();
            this.nombres.val(data.nombres);
            this.precio.val(data.precio);
            this.cantidadMeses.val(data.cantidadMeses);
            this.observacion.val(data.observacion);
            this.keyRecurso.val(data.keyRecurso).attr("numero", data.codRecurso).attr("tipo", data.codTipoRecurso);
            if (!esInicio) {
                this.codTipoPrecio.selectpicker("val", data.codTipoPrecio);
            }
            this.listarCargosRecurso(data.codTipoRecurso, data.codCargoRecurso);
        } else if (!esInicio) {
            this.btnAceptar.text("Agregar").show();
            this.titulo.text("Nuevo Recurso");
            this.btnBuscar.show();
            this.frmRecurso.find("input,select").val("").prop("disabled", false);
            this.frmRecurso.find("select").selectpicker("refresh");
            this.listarCargosRecurso(0);
        }
        this.modal.modal("show");
    }
    configurarVentana(data, codContratoCliente, editar, callback) {
        this.codContratoCliente = codContratoCliente;
        this.itemInit = '<option value="">--Seleccione--</option>';
        this.frmRecurso = $("#frmRecurso");
        let cotizacionClienteRecursoService = new CotizacionClienteRecursoService();
        //Ini: Inicio
        this.listarCargosRecurso(0);
        new ItemService().listar(TipoItemEnum.TipoPrecio, null, (response) => {
            let item = this.itemInit;
            response.forEach(x => {
                item += '<option key="' + x.key + '" value="' + x.codigo + '">' + x.valor + '</option>';
            });
            this.codTipoPrecio.append(item);
            if (data) {
                this.codTipoPrecio.val(data.codTipoPrecio);
            }
            this.codTipoPrecio.selectpicker();
        }, true);
        //Fin: Inicio
        //Ini: Eventos
        this.btnBuscar.on("click", (e) => {
            let control = e.currentTarget.getAttribute("control");
            abrirBuquedaRecurso(control);
        });
        this.nombres.on("keypress", (e) => {
            if (e.which === 13) {
                abrirBuquedaRecurso(e.currentTarget.getAttribute("id"));
                return false;
            }
        });
        this.btnAceptar.on("click", () => {
            if (this.frmRecurso.valid()) {
                if (this.keyRecurso.val() === "") {
                    MessageBox.alert("Debe buscar el recurso");
                    return;
                }
                if (!this.model)
                    this.model = new Object();
                this.model.keyRecurso = this.keyRecurso.val();
                this.model.nombres = this.nombres.val().toUpperCase();
                this.model.codCargoRecurso = this.codCargoRecurso.val();
                this.model.cargoRecurso = this.codCargoRecurso.find("option:selected").text();
                this.model.codTipoPrecio = this.codTipoPrecio.val();
                this.model.tipoPrecio = this.codTipoPrecio.find("option:selected").text();
                this.model.precio = this.precio.val();
                this.model.cantidadMeses = this.cantidadMeses.val();
                this.model.observacion = this.observacion.val();
                this.model.codRecurso = parseInt(this.keyRecurso.attr("numero"));
                this.model.codTipoRecurso = parseInt(this.keyRecurso.attr("tipo"));
                this.model.vigente = true;
                if (callback(this.model))
                    this.modal.modal("hide");
                return false;
            } else
                this.frmRecurso.addClass("was-validated");
        });
        //Fin: Eventos
        //Ini: Funciones
        let abrirBuquedaRecurso = (idEvento) => {
            let control = $(`#${idEvento}`);
            if (this.busquedaRecursoModal) {
                this.busquedaRecursoModal.buscarRecurso(control.val().toUpperCase());
            } else {
                new UtilService().obtenerHtml("recurso/_Busqueda", (html) => {
                    this.modal.after(html);
                    this.busquedaRecursoModal = new BusquedaRecursoModal();
                    this.busquedaRecursoModal.configurarVentana(control.val().toUpperCase(), (data) => {
                        //validamos si esta asignado a un frente vigente
                        cotizacionClienteRecursoService.listarAsignados({ keyRecurso: data.key, vigente: true }, (response) => {
                            
                            //Restringir la asignacion de un recurso a una sola cotizacion
                            //if (response.length === 0) {
                            //    control.val(data.nombres);
                            //    this.listarCargosRecurso(data.codTipoRecurso);
                            //    $(`#${control.attr("control")}`).val(data.key).attr("numero", data.codRecurso).attr("tipo", data.codTipoRecurso);
                            //} else {
                            //    MessageBox.alert(`El recurso <b>${data.nombres}</b> ya está asignado a la cotización <b>${response[0].numero} - ${response[0].descripcion}</b> del cliente <b>${response[0].razonSocial}</b>.`);
                            //}

                            //Permitir asignar un recurso a más de una cotizacion
                            control.val(data.nombres);
                            this.listarCargosRecurso(data.codTipoRecurso);
                            $(`#${control.attr("control")}`).val(data.key).attr("numero", data.codRecurso).attr("tipo", data.codTipoRecurso);
                            if (response.length > 0) {
                                MessageBox.alert(`El recurso <b>${data.nombres}</b> ya está asignado a la cotización <b>${response[0].numero} - ${response[0].descripcion}</b> del cliente <b>${response[0].razonSocial}</b>.`);
                            }
                        });
                        return true;
                    });
                }, true, true);
            }
        }
        //End: Funciones
        this.cargarData(data, editar, true);
    }
    listarCargosRecurso(codTipoRecurso, select = null) {
        let item = this.itemInit;
        if (codTipoRecurso === 0) {
            this.codCargoRecurso.empty().append(item);
            this.codCargoRecurso.selectpicker("refresh");
        } else {
            new ItemService().listar(TipoItemEnum.CargoRecurso, `${this.codContratoCliente}|${codTipoRecurso}`, (response) => {
                response.forEach(x => {
                    item += '<option key="' + x.key + '" value="' + x.codigo + '">' + x.valor + '</option>';
                });
                this.codCargoRecurso.empty().append(item);
                if (select) {
                    this.codCargoRecurso.val(select);
                }
                this.codCargoRecurso.selectpicker("refresh");
            }, false);
        }
    }
}