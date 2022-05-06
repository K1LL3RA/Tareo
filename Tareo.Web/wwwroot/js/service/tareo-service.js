class TareoService {
    listar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ListarTareo?codFrenteCliente=${request.codFrenteCliente}&codCliente=${request.codCliente}&codUnidadCliente=${request.codUnidadCliente}&codCotizacionCliente=${request.codCotizacionCliente}&fechaDesde=${request.fechaDesde}&fechaHasta=${request.fechaHasta}`, callback: callback, showProgress: verProgreso, data: null
        });
    }
    agregar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/AgregarTareo`, callback: callback, showProgress: verProgreso, data: request, type: 'POST'
        });
    }
}