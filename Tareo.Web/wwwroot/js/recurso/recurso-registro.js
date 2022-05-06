$(document).ready(function () {
    let model = null;
    let recursoService = new RecursoService();
    let itemService = new ItemService();
    let itemInit = '<option value="">--Seleccione--</option>';
    let codTipoRecurso = $("#CodTipoRecurso");
    let codRecursoOCA = $("#CodRecursoOCA");
    let nombres = $("#Nombres");
    let sueldo = $("#Sueldo");
    let comentarios = $("#Comentarios");
    let proveedor = $("#Proveedor");
    let codMoneda = $("#CodMoneda");
    let costoDiario = $("#CostoDiario");
    let frmAccion = $("#frmAccion");
    //Ini: Inicio
    if (key !== "") {
        recursoService.obtenerPorId(key, (response) => {
            model = response;
            codRecursoOCA.val(model.codRecursoOCA);
            nombres.val(model.nombres);
            sueldo.val(model.sueldo);
            comentarios.val(model.comentarios);
            proveedor.val(model.proveedor);
            costoDiario.val(model.costoDiario);
        }, true, false);
    }
    itemService.listar(TipoItemEnum.TipoRecurso, null, (response) => {
        let item = itemInit;
        response.forEach(x => {
            item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
        });
        codTipoRecurso.append(item);
        if (model !== null)
            codTipoRecurso.val(model.codTipoRecurso).trigger("change");
        codTipoRecurso.selectpicker();
    }, false);
    itemService.listar(TipoItemEnum.Moneda, null, (response) => {
        let item = itemInit;
        response.forEach(x => {
            item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
        });
        codMoneda.append(item);
        if (model !== null)
            codMoneda.val(model.codMoneda);
        codMoneda.selectpicker();
    }, false);
    //Fin: Inicio
    //Ini: Eventos
    codTipoRecurso.on("change", (e) => {
        if (e.currentTarget.value === "2")
            $(".vehiculo").show();
        else
            $(".vehiculo").hide();
    });
    $("#btnGuardar").on("click", () => {
        if (frmAccion.valid()) {
            if (model === null)
                model = new Object();
            model.codTipoRecurso = codTipoRecurso.val();
            model.codRecursoOCA = codRecursoOCA.val().toUpperCase();
            model.nombres = nombres.val().toUpperCase();
            model.sueldo = sueldo.val();
            model.comentarios = comentarios.val().toUpperCase();
            model.proveedor = proveedor.val().toUpperCase();
            model.codMoneda = codMoneda.val();
            model.costoDiario = costoDiario.val();
            if (key !== "") {
                recursoService.actualizar(model, (response) => {
                    window.location.href = URL_BASE + "recurso/index";
                });
            } else {
                recursoService.agregar(model, (response) => {
                    window.location.href = URL_BASE + "recurso/index";
                });
            }
            return false;
        } else
            frmAccion.addClass("was-validated");
    });
    //Fin: Eventos
    //Ini: Funciones
    //Fin: Funciones
});