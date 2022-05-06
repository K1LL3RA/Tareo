$(document).ready(function () {
    let valorizacionService = new ValorizacionService();
    let itemService = new ItemService();
    let itemInit2 = '<option value="">--Seleccione--</option>';
    let itemInit = '<option value="">--Todos--</option>';
    let codCliente = $("#CodCliente");
    let codUnidadCliente = $("#CodUnidadCliente");
    let codFrenteCliente = $("#CodFrenteCliente");
    let codCotizacionCliente = $("#CodCotizacionCliente");
    let fechas = $("#Fechas");
    let fechaDesde = moment().subtract(7, 'days');
    let fechaHasta = moment().add(1, 'days');
    if (model) {
        fechaDesde = moment(model.fechaDesde, "DD-MM-YYYY");
        fechaHasta = moment(model.fechaHasta, "DD-MM-YYYY");
    }
    //Ini: Inicio
    fechas.daterangepicker({
        opens: 'left',
        startDate: fechaDesde,
        endDate: fechaHasta,
        autoUpdateInput: true,
        locale: {
            applyLabel: 'Aceptar',
            cancelLabel: 'Cancelar'
        }
    }, (start, end) => {
        fechaHasta = end;
        fechaDesde = start;
    });
    itemService.listar(TipoItemEnum.Cliente, null, (response) => {
        let item = itemInit2;
        response.forEach(x => {
            item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
        });
        codCliente.append(item);
        if (model !== null)
            codCliente.val(model.codCliente);
        codCliente.selectpicker();
    }, false);
    if (model) {
        listarUnidades(model.codCliente, model.codUnidadCliente);
        if (model.codUnidadCliente)
            listarFrentes(model.codUnidadCliente, model.codFrenteCliente);
        if (model.codFrenteCliente)
            listarCotizaciones(model.codFrenteCliente, model.codCotizacionCliente);
        listarValorizaciones(model);
    }
    //Fin: Inicio
    //Ini: Eventos
    codCliente.on("change", (e) => {
        $(".dp-cliente").hide();
        codFrenteCliente.empty().selectpicker("refresh");
        codCotizacionCliente.empty().selectpicker("refresh");
        if (e.currentTarget.value === "") {
            codUnidadCliente.empty().selectpicker("refresh");
            //codContrato.selectpicker("refresh");
        } else {
            listarUnidades(e.currentTarget.value);
        }
    });
    codUnidadCliente.on("change", (e) => {
        $(".dp-unidad").hide();
        codCotizacionCliente.empty().selectpicker("refresh");
        if (e.currentTarget.value === "") {
            codFrenteCliente.empty().selectpicker("refresh");
        } else {
            listarFrentes(e.currentTarget.value);
        }
    });
    codFrenteCliente.on("change", (e) => {
        if (e.currentTarget.value === "") {
            codCotizacionCliente.empty().selectpicker("refresh");
            codCotizacionCliente.closest(".dp-cliente").hide();
        } else {
            listarCotizaciones(e.currentTarget.value);
        }
    });
    $("#btnBuscar").on("click", () => {
        if (codCliente.val() === "" || fechas.val() === "") {
            codCliente.data('selectpicker').$button.focus();
            //frmTareo.addClass("was-validated");
        } else {
            //frmTareo.removeClass("was-validated");
            listarValorizaciones();
        }
    });
    $('#tblValorizacion').on("click", ".btn-eliminar", (e) => {
        MessageBox.confirm({
            message: `¿Está segura de eliminar la valorización <b>N°${e.currentTarget.getAttribute("num")}</b>?`,
            buttonTextOk: "Eliminar",
            callbackOk: () => {
                
            }
        });
    });
    //Fin: Eventos
    //Ini: Finciones
    function listarUnidades(codCliente, select = null) {
        itemService.listar(TipoItemEnum.UnidadCliente, codCliente, (response) => {
            let item = itemInit;
            response.forEach(x => {
                item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
            });
            codUnidadCliente.empty().append(item);
            if (select)
                codUnidadCliente.val(select);
            codUnidadCliente.selectpicker("refresh");
            codUnidadCliente.closest(".dp-cliente").show();
        }, false);
    }
    function listarFrentes(codUnidadCliente, select = null) {
        itemService.listar(TipoItemEnum.FrenteCliente, `|${codUnidadCliente}`, (response) => {
            let item = itemInit;
            response.forEach(x => {
                item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
            });
            codFrenteCliente.empty().append(item);
            if (select)
                codFrenteCliente.val(select);
            codFrenteCliente.selectpicker("refresh");
            codFrenteCliente.closest(".dp-cliente").show();
        }, false);
    }
    function listarCotizaciones(codFrenteCliente, select = null) {
        itemService.listar(TipoItemEnum.CotizacionCliente, codFrenteCliente, (response) => {
            let item = itemInit;
            response.forEach(x => {
                item += '<option key="' + x.key + '" value="' + x.codigo + '">' + x.valor + '</option>';
            });
            codCotizacionCliente.empty().append(item);
            if (select)
                codCotizacionCliente.val(select);
            codCotizacionCliente.selectpicker("refresh");
            codCotizacionCliente.closest(".dp-cliente").show();
        }, false);
    }
    function listarValorizaciones(model = null) {
        let request = null;
        if (model) {
            request = model;
            model = null;
        }else {
            request = new Object();
            request.codCliente = codCliente.val();
            request.codUnidadCliente = codUnidadCliente.val();
            request.codFrenteCliente = codFrenteCliente.val();
            request.codCotizacionCliente = codCotizacionCliente.val();
            request.fechaDesde = fechaDesde.format("DD/MM/YYYY");
            request.fechaHasta = fechaHasta.format("DD/MM/YYYY");
        }
        valorizacionService.listar(request, (response) => {
            $('#tblValorizacion').DataTable({
                searching: false,
                paging: true,
                lengthChange: false,
                destroy: true,
                data: response,
                //autoWidth: false,
                columns: [
                    { data: "codValorizacion" },
                    { data: "unidadCliente" },
                    { data: "frenteCliente" },
                    { data: null, render: (data, type, row) => `${row.numero} ${row.descripcion}` },
                    { data: "periodo" },
                    { data: "fechaInicio", render: (data) => Convert.dateAsString(data) },
                    { data: "fechaTermino", render: (data) => Convert.dateAsString(data) },
                    { data: null, render: (data, type, row) => `${row.codMoneda} ${Convert.toMoney(row.montoTotal)}` },
                    { data: "numeroHes" },
                    { data: "numeroFactura" },
                    {
                        className: 'td-accion',
                        orderable: false,
                        data: "key",
                        render: (data, type, row) => {
                            let acciones = "";
                            if (!row.numeroFactura)
                                acciones = `<a href="javascript:void(0);" num=${row.codValorizacion} key="${data}" style="color:#C0392B;" class="btn-eliminar" title="Eliminar"><i class="fas fa-trash"></i></a>&nbsp;&nbsp;`;
                            acciones += `<a href="${URL_BASE}valorizacion/edit/${data}" title="Editar"><i class="fas fa-edit"></i></a>`;
                            return acciones;
                        }
                    },
                ]
            });
        });
    }
    //Fin: Funciones
});