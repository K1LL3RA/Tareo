class ItemService {
    listar(tipo, filtro, callback, verProgreso = true) {
        Ajax.ejecutar({
            url: `ApiClient/ListarItemPorTipo?tipo=${tipo}&filtro=${filtro ? filtro : ""}`, callback: callback, showProgress: verProgreso, data: null
        });
    }
    listarMeses(callback) {
        let response = [];
        response.push({ codigo: 1, valor: "ENERO" });
        response.push({ codigo: 2, valor: "FEBRERO" });
        response.push({ codigo: 3, valor: "MARZO" });
        response.push({ codigo: 4, valor: "ABRIL" });
        response.push({ codigo: 5, valor: "MAYO" });
        response.push({ codigo: 6, valor: "JUNIO" });
        response.push({ codigo: 7, valor: "JULIO" });
        response.push({ codigo: 8, valor: "AGOSTO" });
        response.push({ codigo: 9, valor: "SEPTIEMBRE" });
        response.push({ codigo: 10, valor: "OCTUBRE" });
        response.push({ codigo: 11, valor: "NOVIEMBRE" });
        response.push({ codigo: 12, valor: "DICIEMBRE" });
        callback(response);
    }
}