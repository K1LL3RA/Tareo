class ConceptoService {
    listar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ListarConcepto?concepto=${encodeURI(request.concepto)}`, callback: callback, showProgress: verProgreso, data: null
        });
    }
    obtenerPorId(id, callback, verProgreso = true, async = true) {
        Ajax.ejecutar({
            url: `ApiClient/ObtenerConceptoPorId/${id}`, callback: callback, showProgress: verProgreso, data: null, async: async
        });
    }
    agregar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/AgregarConcepto`, callback: callback, showProgress: verProgreso, data: request, type: 'POST'
        });
    }
    actualizar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ActualizarConcepto`, callback: callback, showProgress: verProgreso, data: request, type: 'PUT'
        });
    }
}