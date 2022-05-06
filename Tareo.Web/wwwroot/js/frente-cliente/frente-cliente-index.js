$(document).ready(function () {
    let frenteClienteService = new FrenteClienteService();
    let itemService = new ItemService();
    let itemInit = '<option value="">--Todos--</option>';
    let codCliente = $("#CodCliente");
    let numeroContrato = $("#NumeroContrato");
    let frenteCliente = $("#FrenteCliente");
    //Ini: Inicio
    if (model !== null) {
        numeroContrato.val(model.numeroContrato);
        frenteCliente.val(model.frenteCliente);
    }
    listarFrentes(true);
    itemService.listar(TipoItemEnum.Cliente, null, (response) => {
        let item = itemInit;
        response.forEach(x => {
            item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
        });
        codCliente.append(item);
        if (model !== null)
            codCliente.val(model.codCliente);
        codCliente.selectpicker();
    }, false);
    //Fin: Inicio
    //Ini: Eventos
    $("#btnBuscar").on("click", () => {
        listarFrentes();
    });
    numeroContrato.on("keypress", (e) => {
        if (e.which === 13) {
            listarFrentes();
            return false;
        }
    });
    frenteCliente.on("keypress", (e) => {
        if (e.which === 13) {
            listarFrentes();
            return false;
        }
    });
    //Fin: Eventos
    //Ini: Funciones
    function listarFrentes(esInicio = false) {
        let request = new Object();
        request.numeroContrato = numeroContrato.val();
        request.frenteCliente = frenteCliente.val();
        if (esInicio && model !== null) {
            request.codCliente = model.codCliente ? model.codCliente : "";
        } else {
            request.codCliente = codCliente.val();
        }
        frenteClienteService.listar(request, (response) => {
            $('#tblFrenteCliente').DataTable({
                searching: false,
                paging: true,
                lengthChange: false,
                destroy: true,
                data: response,
                columns: [
                    { data: "razonSocial" },
                    { data: "unidadCliente" },
                    { data: null, render: (data, type, row) => `${row.numeroContrato} - ${row.descripcion}` },
                    { data: "frenteCliente" },
                    {
                        className: 'td-accion',
                        orderable: false,
                        data: "key",
                        render: (data) => {
                            return `<a href="${URL_BASE}frentecliente/edit/${data}" title="Editar"><i class="fas fa-edit"></i></a>`;
                        }
                    },
                ]
            });
        });
    }
    //Fin: Funciones
});