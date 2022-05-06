const Convert = {
    toNumber: (value) => {
        if (value === null || value === '')
            return "";
        let parts = value.toString().split(".");
        parts[0] = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ",");
        return parts.join(".");
    },
    toMoney: (value) => {
        if (value === null || value === "")
            return "";
        value = parseFloat(value).toFixed(2);
        value += '';
        let x = value.split('.');
        let x1 = x[0];
        let x2 = x.length > 1 ? '.' + x[1].padEnd(2, "0") : '.00';
        let rgx = /(\d+)(\d{3})/;
        while (rgx.test(x1)) {
            x1 = x1.replace(rgx, '$1' + ',' + '$2');
        }
        return x1 + x2;
    },
    toDate: (value) => {
        value = value.split('/');
        return new Date(value[2], value[1] - 1, value[0]);
    },
    dateAsString: (value) => {
        if (value === null || value === '' || value === '0001-01-01T00:00:00' || value === undefined)
            return "";
        if (value.length === 19)
            value = value.substr(0, 10);
        if (value.length === 10 && value.includes('-')) {
            let fechas = value.split('-');
            return fechas[2] + '/' + fechas[1] + '/' + fechas[0];
        }
        return value
    }
};