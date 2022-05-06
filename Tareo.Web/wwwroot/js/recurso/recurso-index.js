$(document).ready(function () {
    let recursoService = new RecursoService();
    let itemService = new ItemService();
    let itemInit = '<option value="">--Todos--</option>';
    let codTipoRecurso = $("#CodTipoRecurso");
    let nombres = $("#Nombres");
    //Ini: Inicio
    if (model !== null) {
        nombres.val(model.nombres);
    }
    listarRecursos(true);
    itemService.listar(TipoItemEnum.TipoRecurso, null, (response) => {
        let item = itemInit;
        response.forEach(x => {
            item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
        });
        codTipoRecurso.append(item);
        if (model !== null)
            codTipoRecurso.val(model.codTipoRecurso);
        codTipoRecurso.selectpicker();
    }, false);
    //Fin: Inicio
    //Ini: Eventos
    $("#btnBuscar").on("click", () => {
        listarRecursos();
    });
    nombres.on("keypress", (e) => {
        if (e.which === 13) {
            listarRecursos();
            return false;
        }
    });
    //Fin: Eventos
    //Ini: Funciones
    function listarRecursos(esInicio = false) {
        let request = new Object();
        request.nombres = nombres.val();
        if (esInicio && model !== null) {
            request.codTipoRecurso = model.codTipoRecurso ? model.codTipoRecurso : "";
        } else {
            request.codTipoRecurso = codTipoRecurso.val();
        }
        recursoService.listar(request, (response) => {
            $('#tblRecurso').DataTable({
                searching: false,
                paging: true,
                lengthChange: false,
                destroy: true,
                data: response,
                columns: [
                    { data: "tipoRecurso" },
                    { data: "nombres" },
                    { data: "codRecursoOCA" },
                    { data: "sueldo", render: (data) => Convert.toMoney(data) },
                    { data: "proveedor" },
                    { data: null, render: (data, type, row) => `${row.codMoneda} ${Convert.toMoney(row.costoDiario)}` },
                    {
                        className: 'td-accion',
                        orderable: false,
                        data: "key",
                        render: (data, type) => {
                            return `<a href="${URL_BASE}recurso/edit/${data}" title="Editar"><i class="fas fa-edit"></i></a>`;
                        }
                    },
                ]
            });
        });
    }
    //Fin: Funciones
});