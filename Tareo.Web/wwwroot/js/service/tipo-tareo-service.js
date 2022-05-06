class TipoTareoService {
    listar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ListarTipoTareo`, callback: callback, showProgress: verProgreso, data: null
        });
    }
}