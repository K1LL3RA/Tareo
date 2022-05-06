class ValorizacionAdjuntoService {
    listar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ListarValorizacionAdjunto?keyValorizacion=${encodeURI(request.keyValorizacion)}`, callback: callback, showProgress: verProgreso, data: null
        });
    }
}