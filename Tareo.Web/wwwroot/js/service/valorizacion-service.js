class ValorizacionService {
    listar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ListarValorizacion?codFrenteCliente=${request.codFrenteCliente}&codCliente=${request.codCliente}&codUnidadCliente=${request.codUnidadCliente}&codCotizacionCliente=${request.codCotizacionCliente}&fechaDesde=${request.fechaDesde}&fechaHasta=${request.fechaHasta}`, callback: callback, showProgress: verProgreso, data: null
        });
    }
    obtenerPorId(id, callback, verProgreso = true, async = true) {
        Ajax.ejecutar({
            url: `ApiClient/ObtenerValorizacionPorId/${id}`, callback: callback, showProgress: verProgreso, data: null, async: async
        });
    }
    agregar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/AgregarValorizacion`, callback: callback, showProgress: verProgreso, data: request, type: 'POST'
        });
    }
    actualizar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ActualizarValorizacion`, callback: callback, showProgress: verProgreso, data: request, type: 'PUT', dataType: undefined, processData: false, contentType: false
        });
    }
    preAgregar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/PreAgregarValorizacion`, callback: callback, showProgress: verProgreso, data: request, type: 'POST'
        });
    }
    listarConceptosFacturados(id, callback, verProgreso = true, async = true) {
        Ajax.ejecutar({
            url: `ApiClient/ListarValorizacionConceptosFacturados/${id}`, callback: callback, showProgress: verProgreso, data: null, async: async
        });
    }
}