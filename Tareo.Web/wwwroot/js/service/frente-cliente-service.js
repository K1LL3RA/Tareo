class FrenteClienteService {
    listar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ListarFrenteCliente?codCliente=${request.codCliente}&codUnidadCliente=${request.codUnidadCliente}&numeroContrato=${encodeURI(request.numeroContrato)}&frenteCliente=${encodeURI(request.frenteCliente)}`, callback: callback, showProgress: verProgreso, data: null
        });
    }
    obtenerPorId(id, callback, verProgreso = true, async = true) {
        Ajax.ejecutar({
            url: `ApiClient/ObtenerFrenteClientePorId/${id}`, callback: callback, showProgress: verProgreso, data: null, async: async
        });
    }
    agregar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/AgregarFrenteCliente`, callback: callback, showProgress: verProgreso, data: request, type: 'POST'
        });
    }
    actualizar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ActualizarFrenteCliente`, callback: callback, showProgress: verProgreso, data: request, type: 'PUT'
        });
    }
}