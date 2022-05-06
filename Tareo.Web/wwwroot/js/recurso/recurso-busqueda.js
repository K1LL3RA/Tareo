$(document).ready(function () {
});

class BusquedaRecursoModal {
    constructor() {
        this.filtro = $("#FiltroRecurso");
        this.btnBuscar = $("#btnBuscarRecurso");
        this.tblRecurso = "#tblBusquedaRecurso";
        this.modal = $("#busquedaRecursoModal");
    }
    buscarRecurso(filtro) {
        this.filtro.val(filtro);
        let request = new Object();
        request.nombres = filtro;
        new RecursoService().listar(request, (response) => {
            $(this.tblRecurso).DataTable({
                searching: false,
                paging: false,
                destroy: true,
                autoWidth: false,
                data: response,
                columns: [
                    { data: "tipoRecurso" },
                    { data: "nombres" },
                    { data: "codRecursoOCA" },
                    //{ data: "sueldo", render: (data) => Convert.toMoney(data) },
                    //{ data: "proveedor" },
                    //{ data: null, render: (data, type, row) => `${row.codMoneda} ${Convert.toMoney(row.costoDiario)}` },
                    {
                        width: "80px",
                        orderable: false,
                        data: null,
                        render: () => {
                            return `<button type="button" class="btn btn-primary btn-seleccionar" title="Seleccionar">seleccionar</a>`;
                        }
                    },
                ]
            });
            this.modal.modal("show");
            $('.modal-backdrop').last().css('z-index', "1051");
        });
    }
    configurarVentana(filtro, callback) {
        //Ini: Eventos
        this.btnBuscar.on("click", () => {
            this.buscarRecurso(this.filtro.val());
        });
        this.filtro.on("keypress", (e) => {
            if (e.which === 13) {
                this.buscarRecurso(e.currentTarget.value);
                return false;
            }
        });
        $(this.tblRecurso).on("click", ".btn-seleccionar", (e) => {
            var data = $(this.tblRecurso).DataTable().row(e.currentTarget.closest("td")).data();
            if (callback(data))
                this.modal.modal("hide");
        });
        //Fin: Eventos
        this.filtro.val(filtro);
        this.buscarRecurso(filtro);
    }
}