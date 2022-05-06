const Ajax = {
    ejecutar: (parametros) => {
        let defecto = { url: null, type: "GET", data: null, callback: null, showProgress: true, dataType: "json", async: true, esAnidado: false, processData: undefined, contentType: undefined};
        let configuracion = Object.assign(defecto, parametros);
        return $.ajax({
            type: configuracion.type,
            url: URL_BASE + configuracion.url,
            async: configuracion.async,
            data: configuracion.data,
            dataType: configuracion.dataType,
            processData: configuracion.processData,
            contentType: configuracion.contentType,
            beforeSend: function () {
                if (configuracion.showProgress)
                    Loading.show();
            },
            error: function (xhr, error) {
                Loading.hide();
                Loading.resetText();
                MessageBox.alert("Ocurrió un error inesperado, por favor informe a su contacto de OCA Global.");
            },
            success: function (response) {
                if (response.success) {
                    configuracion.callback(response.data);
                    if (!configuracion.esAnidado && configuracion.showProgress) {
                        Loading.hide();
                        Loading.resetText();
                    }
                }
                else {
                    MessageBox.alert("Ocurrió un error inesperado, por favor informe a su contacto de OCA Global.");
                    Loading.hide();
                    Loading.resetText();
                }
            }
        });
    },
    obtenerHtml: (parametros) => {
        let defecto = { url: null, callback: null, showProgress: true, async: true, esAnidado: false };
        let configuracion = Object.assign(defecto, parametros);
        return $.get({
            url: URL_BASE + configuracion.url,
            async: configuracion.async,
            beforeSend: function () {
                if (configuracion.showProgress)
                    Loading.show();
            },
            error: function (xhr, error) {
                Loading.hide();
                Loading.resetText();
                MessageBox.alert("Ocurrió un error inesperado, por favor informe a su contacto de OCA Global.");
            },
            success: function (response) {
                configuracion.callback(response);
                if (!configuracion.esAnidado && configuracion.showProgress) {
                    Loading.hide();
                    Loading.resetText();
                }
            }
        });
    }
};