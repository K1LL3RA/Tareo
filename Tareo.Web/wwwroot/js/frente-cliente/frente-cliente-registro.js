$(document).ready(function () {
    let frenteClienteService = new FrenteClienteService();
    let itemService = new ItemService();
    let model = null;
    let itemInit = '<option value="">--Seleccione--</option>';
    let frenteCliente = $("#FrenteCliente");
    let codCliente = $("#CodCliente");
    let codUnidadCliente = $("#CodUnidadCliente");
    let codContratoCliente = $("#CodContratoCliente");
    let frmAccion = $("#frmAccion");
    //Ini: Inicio
    if (key !== "") {
        Loading.setText("Cargando datos...");
        frenteClienteService.obtenerPorId(key, (response) => {
            model = response;
            frenteCliente.val(model.frenteCliente);
            listarUnidades(model.codCliente, model.codUnidadCliente);
            listarContratos(model.codCliente, model.codContratoCliente);
        }, true, false);
    } else {
        codUnidadCliente.selectpicker();
        codContratoCliente.selectpicker();
    }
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
    $("#btnGuardar").on("click", () => {
        if (frmAccion.valid()) {
            if (!model)
                model = new Object();
            model.codUnidadCliente = codUnidadCliente.val();
            model.frenteCliente = frenteCliente.val().toUpperCase();
            model.codContratoCliente = codContratoCliente.val();
            model.codCliente = codCliente.val();
            if (key !== "") {
                frenteClienteService.actualizar(model, (response) => {
                    window.location.href = URL_BASE + "frentecliente/index";
                });
            } else {
                frenteClienteService.agregar(model, (response) => {
                    window.location.href = URL_BASE + "frentecliente/index";
                });
            }
            return false;
        }
        else
            frmAccion.addClass("was-validated");
    });
    codCliente.on("change", (e) => {
        listarUnidades(e.currentTarget.value);
        listarContratos(e.currentTarget.value);
    });
    //Fin: Eventos
    //Ini: Funciones
    function listarUnidades(codCliente, defualtSelect = null) {
        itemService.listar(TipoItemEnum.UnidadCliente, codCliente, (response) => {
            let item = itemInit;
            response.forEach(x => {
                item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
            });
            codUnidadCliente.empty().append(item);
            if (defualtSelect) {
                codUnidadCliente.val(defualtSelect);
            }
            codUnidadCliente.selectpicker("refresh");
        }, false);
    }
    function listarContratos(codCliente, defualtSelect = null) {
        itemService.listar(TipoItemEnum.ContratoCliente, codCliente, (response) => {
            let item = itemInit;
            response.forEach(x => {
                item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
            });
            codContratoCliente.empty().append(item);
            if (defualtSelect)
                codContratoCliente.val(defualtSelect);
            codContratoCliente.selectpicker("refresh");
        }, false);
    }
    //Fin: Funciones
});