class CotizacionClienteService {
    listar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ListarCotizacionCliente?codCliente=${request.codCliente}&codUnidadCliente=${request.codUnidadCliente}&codContratoCliente=${request.codContratoCliente}&codFrenteCliente=${request.codFrenteCliente}&descripcion=${encodeURI(request.descripcion)}`, callback: callback, showProgress: verProgreso, data: null
        });
    }
    obtenerPorId(id, callback, verProgreso = true, async = true) {
        Ajax.ejecutar({
            url: `ApiClient/ObtenerCotizacionClientePorId/${id}`, callback: callback, showProgress: verProgreso, data: null, async: async
        });
    }
    agregar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/AgregarCotizacionCliente`, callback: callback, showProgress: verProgreso, data: request, type: 'POST', dataType: undefined, processData: false, contentType: false
        });
    }
    actualizar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ActualizarCotizacionCliente`, callback: callback, showProgress: verProgreso, data: request, type: 'PUT', dataType: undefined, processData: false, contentType: false
        });
    }
}