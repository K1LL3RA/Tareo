class UtilExcelService {
    constructor() {
        this.descargarArchivo = (nombre)=>{
            window.location = `${URL_BASE}APIUtilExcel/File/${encodeURI(nombre)}`;
        };
    }
    reporteValorizacion(request, verProgreso = true) {
        Ajax.ejecutar({
            url: `APIUtilExcel/ReporteValorizacion`, callback: (response) => {
                this.descargarArchivo(response);
            }, showProgress: verProgreso, data: request, type: 'POST'
        });
    }
    reporteTareo(request, verProgreso = true) {
        Ajax.ejecutar({
            url: `APIUtilExcel/ReporteTareo`, callback: (response) => {
                this.descargarArchivo(response);
            }, showProgress: verProgreso, data: request, type: 'POST'
        });
    }
}