$(document).ready(function () {
    $.validator.unobtrusive.parse(this);
});
class RegistroValorizacionModel {
    constructor() {
        this.modal = $("#valorizacionModal");
        this.frmAccion = $("#frmValorizacion");
        this.codValorizacion = $("#CodValorizacion");
        this.periodo = $("#Periodo");
        this.fechaInicio = $("#FechaInicio");
        this.fechaTermino = $("#FechaTermino");
        this.btnAceptar = $("#btnAceptarValorizacion");
        this.model = null;
        this.tblOtroCostos = null;
        this.saldoCotizacion = 0;
        this.codMoneda = null;
    }
    cargarData(data) {
        this.model = data;
        this.frmAccion.removeClass("was-validated");
        this.frmAccion.find("input").val("");
        new ValorizacionService().preAgregar({ tareos: data }, (response) => {
            if (response.header.codigo === HeaderEnum.Correcto) {
                this.fechaInicio.val(Convert.dateAsString(response.respuesta.fechaInicio));
                this.fechaTermino.val(Convert.dateAsString(response.respuesta.fechaTermino));
                this.periodo.val(response.respuesta.periodo);
                this.codMoneda = response.respuesta.valorizacionRecursos[0].codMoneda;
                $('#tblValorizacion').DataTable({
                    searching: false,
                    paging: false,
                    destroy: true,
                    info: false,
                    autoWidth: false,
                    data: response.respuesta.valorizacionRecursos,
                    columns: [
                        { data: "nombres" },
                        { data: "cargoRecurso" },
                        { data: "diasFacturables" },
                        { data: null, render: (data, type, row) => `${row.codMoneda} ${Convert.toMoney(row.montoTareo + row.montoConceptoTareo)}` },
                        { data: null, render: (data, type, row) => `${row.codMoneda} ${Convert.toMoney(row.montoConceptoManual)}` },
                        { data: null, render: (data, type, row) => `${row.codMoneda} ${Convert.toMoney(row.montoTareo + row.montoConceptoTareo + row.montoConceptoManual)}` }
                    ]
                });
                $("#tdMontoTotal").text(`${this.codMoneda} ${Convert.toMoney(response.respuesta.montoTotal)}`);
                let divError = $("#divError");
                this.saldoCotizacion = response.respuesta.saldoContrato - response.respuesta.montoTotal;
                if (response.respuesta.montoTotal > response.respuesta.saldoContrato) {
                    divError.html(`El saldo de la cotización (<b>${this.codMoneda} ${Convert.toMoney(response.respuesta.saldoContrato)}</b>) es menor al monto total de la valoración.`).show();
                    this.btnAceptar.hide();
                } else {
                    divError.hide();
                    this.btnAceptar.show();
                }
                this.modal.modal("show");
            } else {
                MessageBox.alert("Se encontró las siguientes incosistencias al procesar operación: <br/>" + response.header.descripcion);
            }
        });
    }
    configurarVentana(data, conceptos, callback) {
        console.log(conceptos);
        //Ini: Inicio
        this.tblOtroCostos = $('#tblCostoValorizacion').DataTable({
            searching: false,
            paging: false,
            info: false,
            destroy: true,
            autoWidth: false,
            data: conceptos,
            columns: [
                { data: null, render: (data, type, row, meta) => meta.row + 1 },
                { data: "concepto" },
                { data: null, render: (data, type, row) => `${row.precio} ${row.tipoPrecio}` },
                { data: null, render: (data, type, row) => `<input precio="${row.precio}" tipo-precio="${row.codTipoPrecio}" concepto="${row.codConcepto}" type="number" class="cantidad form-control" />` }
            ]
        });
        //Fin: Inicio
        //Ini: Eventos
        this.btnAceptar.on("click", () => {
            if (this.frmAccion.valid()) {
                let costos = [];
                let montoConcepto = 0;
                //otros cotos
                this.tblOtroCostos.rows().every(function (e, i) {
                    let row = $(this.node());
                    let cantidad = row.find('input[type=number]');
                    if (cantidad.val() !== "") {
                        let item = new Object();
                        item.codConcepto = cantidad.attr("concepto");
                        item.cantidad = cantidad.val();
                        montoConcepto += parseFloat(cantidad.attr("precio")) * parseInt(item.cantidad);
                        costos.push(item);
                    }
                });
                //if (montoConcepto > this.saldoCotizacion) {
                //    let divError = $("#divError");
                //    divError.html(`El saldo de la cotización (<b>${this.codMoneda} ${Convert.toMoney(this.saldoCotizacion)}</b>) es menor al monto total de la valoración.`).show();
                //    return false;
                //}
                let request = new Object();
                request.fechaInicio = this.fechaInicio.val();
                request.fechaTermino = this.fechaTermino.val();
                request.periodo = this.periodo.val();
                request.tareos = this.model;
                request.conceptos = costos;
                new ValorizacionService().agregar(request, (response) => {
                    if (response.header.codigo === HeaderEnum.Correcto) {
                        callback();
                        MessageBox.info("Valorización registrado correctamente");
                        this.modal.modal("hide");
                    } else {
                        MessageBox.alert("Se encontró las siguientes incosistencias al procesar operación: <br/>" + response.header.descripcion);
                    }
                });
                return false;
            } else
                this.frmAccion.addClass("was-validated");
        });
        //Fin: Eventos
        this.cargarData(data);
    }
}