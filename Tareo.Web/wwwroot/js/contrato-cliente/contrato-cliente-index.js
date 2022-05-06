$(document).ready(function () {
    let contratoClienteService = new ContratoClienteService();
    let itemService = new ItemService();
    let itemInit = '<option value="">--Todos--</option>';
    let codCliente = $("#CodCliente");
    let numeroContrato = $("#NumeroContrato");
    //Ini: Inicio
    if (model !== null) {
        numeroContrato.val(model.numeroContrato);
    }
    listarContratos(true);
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
        listarContratos();
    });
    numeroContrato.on("keypress", (e) => {
        if (e.which === 13) {
            listarContratos();
            return false;
        }
    });
    //Fin: Eventos
    //Ini: Funciones
    function listarContratos(esInicio = false) {
        let request = new Object();
        request.numeroContrato = numeroContrato.val();
        if (esInicio && model !== null) {
            request.codCliente = model.codCliente ? model.codCliente : "";
        } else {
            request.codCliente = codCliente.val();
        }
        contratoClienteService.listar(request, (response) => {
            $('#tblContratoCliente').DataTable({
                searching: false,
                paging: true,
                lengthChange: false,
                destroy: true,
                data: response,
                columns: [
                    { data: "razonSocial" },
                    { data: "centroCosto" },
                    { data: "numeroContrato" },
                    { data: "descripcion" },
                    { data: null, render: (data, type, row) => `${Convert.dateAsString(row.fechaInicio)} al ${Convert.dateAsString(row.fechaTermino)}` },
                    { data: null, render: (data, type, row) => `${row.codMoneda} ${Convert.toMoney(row.montoTotal)}` },
                    { data: null, render: (data, type, row) => `${row.codMoneda} ${Convert.toMoney(row.montoUsado)}` },
                    { data: null, render: (data, type, row) => `${row.codMoneda} ${Convert.toMoney(row.montoFacturado)}` },
                    {
                        className: 'td-accion',
                        orderable: false,
                        data: "key",
                        render: (data, type) => {
                            return `<a href="${URL_BASE}contratocliente/edit/${data}" title="Editar"><i class="fas fa-edit"></i></a>`;
                        }
                    },
                ]
            });
        });
    }
    //Fin: Funciones
});