const Util = {
    generarKeyTemporal: () => {
        let fecha = new Date();
        return `NW-${fecha.getHours()}${fecha.getMinutes()}${fecha.getSeconds()}${fecha.getMilliseconds()}`;
    },
    crearFormData: function (formData, key, data) {
        if ((data === Object(data) || Array.isArray(data)) && !(data instanceof File)) {
            for (var i in data) {
                if (data[i] !== null)
                    this.crearFormData(formData, key + '[' + i + ']', data[i]);
            }
        } else {
            if (data !== null)
                formData.append(key, data);
        }
    }
};