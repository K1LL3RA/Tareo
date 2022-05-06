class TareoConceptoCotizacionService {
    agregar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/AgregarTareoConceptoCotizacion`, callback: callback, showProgress: verProgreso, data: request, type: 'POST'
        });
    }
}