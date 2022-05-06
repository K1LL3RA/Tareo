class UnidadClienteService {
    listar(request, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ListarUnidadCliente?keyCliente=${encodeURI(request.keyCliente)}`, callback: callback, showProgress: verProgreso, data: null
        });
    }
}