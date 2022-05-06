$(document).ready(function () {
    let conceptoService = new ConceptoService();
    let itemService = new ItemService();
    let model = null;
    let itemInit = '<option value="">--Seleccione--</option>';
    let concepto = $("#Concepto");
    let codTipoRecurso = $("#CodTipoRecurso");
    let frmAccion = $("#frmAccion");
    //Ini: Inicio
    if (key !== "") {
        Loading.setText("Cargando datos...");
        conceptoService.obtenerPorId(key, (response) => {
            model = response;
            concepto.val(model.concepto);
        }, true, false);
    }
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
    $("#btnGuardar").on("click", () => {
        if (frmAccion.valid()) {
            if (!model)
                model = new Object();
            model.concepto = concepto.val().toUpperCase();
            model.codTipoRecurso = codTipoRecurso.val();
            if (key !== "") {
                conceptoService.actualizar(model, (response) => {
                    window.location.href = URL_BASE + "concepto/index";
                });
            } else {
                conceptoService.agregar(model, (response) => {
                    window.location.href = URL_BASE + "concepto/index";
                });
            }
            return false;
        }
        else
            frmAccion.addClass("was-validated");
    });
    //Fin: Eventos
    //Ini: Funciones
    //Fin: Funciones
});