class CotizacionClienteConceptoService {
    listar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ListarCotizacionClienteConcepto?keyCotizacionCliente=${encodeURI(request.keyCotizacionCliente)}`, callback: callback, showProgress: verProgreso, data: null
        });
    }
}