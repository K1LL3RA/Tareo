$(document).ready(function () {
    let utilExcelService = new UtilExcelService();
    let itemService = new ItemService();
    let itemInit = '<option disabled selected value="">--Seleccione--</option>';
    let itemInit2 = '<option value="">--Todos--</option>';
    let codCliente = $("#CodCliente");
    let codUnidadCliente = $("#CodUnidadCliente");
    let codFrenteCliente = $("#CodFrenteCliente");
    let codCotizacionCliente = $("#CodCotizacionCliente");
    let codTipoRecurso = $("#CodTipoRecurso");
    //let codMes = $("#CodMes");
    let fechas = $("#Fechas");
    let frmAccion = $("#frmAccion");
    //let periodo = null;
    let fechaDesde = moment().startOf('month');
    let fechaHasta = moment();
    //Ini: Inicio
    fechas.daterangepicker({
        opens: 'left',
        startDate: fechaDesde,
        endDate: fechaHasta,
        maxDate: fechaHasta,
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
        let item = itemInit;
        response.forEach(x => {
            item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
        });
        codCliente.append(item);
        if (model)
            codCliente.val(model.codCliente);
        codCliente.selectpicker();
    }, false);
    itemService.listar(TipoItemEnum.TipoRecurso, null, (response) => {
        let item = itemInit2;
        response.forEach(x => {
            item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
        });
        codTipoRecurso.append(item);
        if (model)
            codTipoRecurso.val(model.codTipoRecurso);
        codTipoRecurso.selectpicker();
    }, false);
    //Fin: Inicio
    //Ini: Eventos
    codCliente.on("change", (e) => {
        model = null;
        $(".dp-cliente").hide();
        if (e.currentTarget.value === "") {
            codUnidadCliente.empty();
        } else {
            itemService.listar(TipoItemEnum.UnidadCliente, e.currentTarget.value, (response) => {
                let item = itemInit2;
                response.forEach(x => {
                    item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
                });
                codUnidadCliente.empty().append(item);
                if (model)
                    codUnidadCliente.val(model.codUnidadCliente);
                codUnidadCliente.selectpicker("refresh");
                codUnidadCliente.closest(".dp-cliente").show();
            }, false);
        }
    });
    codUnidadCliente.on("change", (e) => {
        $(".dp-unidad").hide();
        if (e.currentTarget.value === "") {
            codFrenteCliente.empty();
        } else {
            itemService.listar(TipoItemEnum.FrenteCliente, `|${e.currentTarget.value}`, (response) => {
                let item = itemInit2;
                response.forEach(x => {
                    item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
                });
                codFrenteCliente.empty().append(item);
                if (model)
                    codFrenteCliente.val(model.codFrenteCliente);
                codFrenteCliente.selectpicker("refresh");
                codFrenteCliente.closest(".dp-cliente").show();
            }, false);
        }
    });
    codFrenteCliente.on("change", (e) => {
        if (e.currentTarget.value === "") {
            codCotizacionCliente.empty();
            codCotizacionCliente.closest(".dp-cliente").hide();
        } else {
            itemService.listar(TipoItemEnum.CotizacionCliente, e.currentTarget.value, (response) => {
                let item = itemInit2;
                response.forEach(x => {
                    item += '<option key="' + x.key + '" value="' + x.codigo + '">' + x.valor + '</option>';
                });
                codCotizacionCliente.empty().append(item);
                if (model)
                    codCotizacionCliente.val(model.codCotizacionCliente);
                codCotizacionCliente.selectpicker("refresh");
                codCotizacionCliente.closest(".dp-cliente").show();
            }, false);
        }
    });
    $("#btnBuscar").on("click", () => {
        if (frmAccion.valid()) {
            //if (!periodo) {
            //    fechas.focus();
            //    return false;
            //}
            let request = new Object();
            request.codCliente = codCliente.val();
            request.codUnidadCliente = codUnidadCliente.val();
            request.codFrenteCliente = codFrenteCliente.val();
            request.codCotizacionCliente = codCotizacionCliente.val();
            request.codTipoRecurso = codTipoRecurso.val();
            request.fechaDesde = fechaDesde.format("DD/MM/YYYY");
            request.fechaHasta = fechaHasta.format("DD/MM/YYYY");
            //request.periodo = periodo;
            utilExcelService.reporteTareo(request);
            return false;
        } else
            frmAccion.addClass("was-validated");
    });
    //Fin: Eventos
});