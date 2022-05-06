$(document).ready(function () {
    let cotizacionClienteService = new CotizacionClienteService();
    let itemService = new ItemService();
    let itemInit = '<option value="">--Todos--</option>';
    let codCliente = $("#CodCliente");
    let codUnidadCliente = $("#CodUnidadCliente");
    let codFrenteCliente = $("#CodFrenteCliente");
    let descripcion = $("#Descripcion");
    //Ini: Inicio
    if (model) {
        descripcion.val(model.descripcion);
        if (model.codCliente)
            listarUnidades(model.codCliente, model.codUnidadCliente);
        if (model.codUnidadCliente)
            listarFrentes(model.codUnidadCliente, model.codFrenteCliente);
    }
    listarValorizaciones(true);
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
        listarValorizaciones();
    });
    descripcion.on("keypress", (e) => {
        if (e.which === 13) {
            listarValorizaciones();
            return false;
        }
    });
    codCliente.on("change", (e) => {
        codFrenteCliente.empty().selectpicker("refresh");
        if (e.currentTarget.value === "") {
            codUnidadCliente.empty().selectpicker("refresh");
            $(".dp-cliente").hide();
        } else {
            codFrenteCliente.closest(".dp-cliente").hide();
            listarUnidades(e.currentTarget.value);
        }
    });
    codUnidadCliente.on("change", (e) => {
        if (e.currentTarget.value === "") {
            codFrenteCliente.closest(".dp-cliente").hide();
            codFrenteCliente.empty().selectpicker("refresh");
        } else {
            listarFrentes(e.currentTarget.value);
        }
    });
    //Fin: Eventos
    //Ini: Funciones
    function listarUnidades(codCliente, select = null) {
        codUnidadCliente.closest(".dp-cliente").show();
        itemService.listar(TipoItemEnum.UnidadCliente, codCliente, (response) => {
            let item = itemInit;
            response.forEach(x => {
                item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
            });
            codUnidadCliente.empty().append(item);
            if (select)
                codUnidadCliente.val(select);
            codUnidadCliente.selectpicker("refresh");
        }, false);
    }
    function listarFrentes(codUnidad, select = null) {
        codFrenteCliente.closest(".dp-cliente").show();
        itemService.listar(TipoItemEnum.FrenteCliente, `|${codUnidad}`, (response) => {
            let item = itemInit;
            response.forEach(x => {
                item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
            });
            codFrenteCliente.empty().append(item);
            if (select)
                codFrenteCliente.val(select);
            codFrenteCliente.selectpicker("refresh");
        }, false);
    }
    function listarValorizaciones(esInicio = false) {
        let request = new Object();
        request.descripcion = descripcion.val();
        if (esInicio && model) {
            request.codCliente = model.codCliente ? model.codCliente : "";
            request.codUnidadCliente = model.codUnidadCliente ? model.codUnidadCliente : "";
            request.codFrenteCliente = model.codFrenteCliente ? model.codFrenteCliente : "";
        } else {
            request.codCliente = codCliente.val();
            request.codUnidadCliente = codUnidadCliente.val();
            request.codFrenteCliente = codFrenteCliente.val();
        }
        cotizacionClienteService.listar(request, (response) => {
            $('#tblCotizacionCliente').DataTable({
                searching: false,
                paging: true,
                lengthChange: false,
                destroy: true,
                data: response,
                columns: [
                    { data: "razonSocial" },
                    { data: "unidadCliente" },
                    { data: "frenteCliente" },
                    { data: "numero" },
                    { data: "descripcion" },
                    { data: null, render: (data, type, row) => `${row.codMoneda} ${Convert.toMoney(row.montoTotal)}` },
                    { data: null, render: (data, type, row) => row.montoUsado ? `${row.codMoneda} ${Convert.toMoney(row.montoUsado)}` : "" },
                    { data: null, render: (data, type, row) => row.montoFacturado ? `${row.codMoneda} ${Convert.toMoney(row.montoFacturado)}` : "" },
                    {
                        className: 'td-accion',
                        orderable: false,
                        data: "key",
                        render: (data) => {
                            return `<a href="${URL_BASE}cotizacioncliente/edit/${data}" title="Editar"><i class="fas fa-edit"></i></a>`;
                        }
                    },
                ]
            });
        });
    }
    //Fin: Funciones
});