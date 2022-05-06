class ContratoClienteService {
    listar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ListarContratoCliente?codCliente=${request.codCliente}&numeroContrato=${encodeURI(request.numeroContrato)}`, callback: callback, showProgress: verProgreso, data: null
        });
    }
    obtenerPorId(id, callback, verProgreso = true, async = true) {
        Ajax.ejecutar({
            url: `ApiClient/ObtenerContratoClientePorId/${id}`, callback: callback, showProgress: verProgreso, data: null, async: async
        });
    }
    agregar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/AgregarContratoCliente`, callback: callback, showProgress: verProgreso, data: request, type: 'POST'
        });
    }
    actualizar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ActualizarContratoCliente`, callback: callback, showProgress: verProgreso, data: request, type: 'PUT'
        });
    }
}