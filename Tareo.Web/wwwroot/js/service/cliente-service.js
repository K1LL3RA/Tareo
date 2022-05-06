class ClienteService {
    listar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ListarCliente?ruc=${encodeURI(request.ruc)}&razonSocial=${encodeURI(request.razonSocial)}`, callback: callback, showProgress: verProgreso, data: null
        });
    }
    obtenerPorId(id, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ObtenerClientePorId/${id}`, callback: callback, showProgress: verProgreso, data: null
        });
    }
    agregar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/AgregarCliente`, callback: callback, showProgress: verProgreso, data: request, type: 'POST'
        });
    }
    actualizar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ActualizarCliente`, callback: callback, showProgress: verProgreso, data: request, type: 'PUT'
        });
    }
}