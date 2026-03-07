class DashboardService {
    listar(callback, verProgreso = true) {
        Ajax.ejecutar({
            url: 'ApiClient/ListarCotizacionDashboard',
            callback: callback,
            showProgress: verProgreso,
            data: null
        });
    }
}
