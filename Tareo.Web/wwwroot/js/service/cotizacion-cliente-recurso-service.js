class CotizacionClienteRecursoService {
    listar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ListarCotizacionClienteRecurso?keyCotizacionCliente=${encodeURI(request.keyCotizacionCliente)}`, callback: callback, showProgress: verProgreso, data: null
        });
    }
    listarAsignados(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ListarCotizacionClienteRecursoAsignados?keyRecurso=${encodeURI(request.keyRecurso)}&vigente=${request.vigente}`, callback: callback, showProgress: verProgreso, data: null
        });
    }
}