class RecursoService {
    listar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ListarRecurso?codTipoRecurso=${request.codTipoRecurso}&nombres=${encodeURI(request.nombres)}`, callback: callback, showProgress: verProgreso, data: null
        });
    }
    obtenerPorId(id, callback, verProgreso = true, async = true) {
        Ajax.ejecutar({
            url: `ApiClient/ObtenerRecursoPorId/${id}`, callback: callback, showProgress: verProgreso, data: null, async: async
        });
    }
    agregar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/AgregarRecurso`, callback: callback, showProgress: verProgreso, data: request, type: 'POST'
        });
    }
    actualizar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ActualizarRecurso`, callback: callback, showProgress: verProgreso, data: request, type: 'PUT'
        });
    }
}