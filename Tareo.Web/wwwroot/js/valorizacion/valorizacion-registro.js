$(document).ready(function () {
    let valorizacionService = new ValorizacionService();
    let valorizacionAdjuntoService = new ValorizacionAdjuntoService();
    let itemService = new ItemService();
    let model = null;
    let adjuntoModel = null;
    let registroAdjuntoModal = null;
    let frmAccion = $("#frmAccion");
    let periodo = $("#Periodo");
    let fechaInicio = $("#FechaInicio");
    let fechaTermino = $("#FechaTermino");
    let montoTotal = $("#MontoTotal");
    let numeroHes = $("#NumeroHes");
    let numeroFactura = $("#NumeroFactura");
    let codCliente = $("#CodCliente");
    let codUnidadCliente = $("#CodUnidadCliente");
    let codFrenteCliente = $("#CodFrenteCliente");
    let codCotizacionCliente = $("#CodCotizacionCliente");
    let itemInit = '<option value="">--Seleccione--</option>';
    let btnGuardar = $("#btnGuardar");
    let tareosTab = false;
    const TipoAdjunto = { Factura: "FA", Hes: "HE" };
    //Ini: Inicio
    if (key !== "") {
        Loading.setText("Cargando datos...");
        valorizacionService.obtenerPorId(key, (response) => {
            model = response;
            periodo.val(response.periodo);
            fechaInicio.val(Convert.dateAsString(response.fechaInicio));
            fechaTermino.val(Convert.dateAsString(response.fechaTermino));
            montoTotal.val(`${response.codMoneda} ${Convert.toMoney(response.montoTotal)}`);
            numeroHes.val(response.numeroHes);
            numeroFactura.val(response.numeroFactura);
            if (response.numeroFactura)
                numeroFactura.prop("required", true);
            new CotizacionClienteService().obtenerPorId(model.keyCotizacionCliente, (cotizacion) => {
                listarCotizaciones(cotizacion.codFrenteCliente, cotizacion.codCotizacionCliente);
                new FrenteClienteService().obtenerPorId(cotizacion.keyFrenteCliente, (frente) => {
                    model.codCliente = frente.codCliente;
                    listarUnidades(frente.codCliente, frente.codUnidadCliente);
                    listarFrentes(frente.codUnidadCliente, frente.codFrenteCliente);
                }, false, false);
            }, false, false);
        }, true, false);
    }
    itemService.listar(TipoItemEnum.Cliente, null, (response) => {
        let item = itemInit;
        response.forEach(x => {
            item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
        });
        codCliente.append(item);
        if (model !== null)
            codCliente.val(model.codCliente);
        codCliente.selectpicker();
    }, false);
    //Fin: Inicio
    //Ini: Eventos
    $('#collapseAdjuntoHes,#collapseAdjuntoFactura').on('show.bs.collapse', function () {
        if (key && !adjuntoModel) {
            valorizacionAdjuntoService.listar({ keyValorizacion: key }, (response) => {
                adjuntoModel = response;
                mostrarAdjuntosHes();
                mostrarAdjuntosFactura();
            });
        }
    });
    $("#generalTab").on("shown.bs.tab", () => {
        btnGuardar.show();
    });
    $("#tareoTab").on("shown.bs.tab", (e) => {
        btnGuardar.hide();
        if (!tareosTab) {
            valorizacionService.listarConceptosFacturados(key, (response) => {
                let montoTotal = 0;
                let conceptos = response.filter(x => x.agrupador === 0);
                conceptos.forEach(x => montoTotal += x.montoFacturado);
                $("#tdRecursoMontoTotal").text(`${model.codMoneda} ${Convert.toMoney(montoTotal)}`);
                $('#tblRecurso').DataTable({
                    searching: true,
                    paging: true,
                    destroy: true,
                    data: conceptos,
                    columns: [
                        { data: "tipoConcepto" },
                        { data: "concepto" },
                        { data: "cantidad" },
                        { data: null, render: (data, type, row) => `${model.codMoneda} ${Convert.toMoney(row.montoFacturado)}` },
                    ]
                });
                montoTotal = 0;
                conceptos = response.filter(x => x.agrupador === 1);
                conceptos.forEach(x => montoTotal += x.montoFacturado);
                $("#tdConceptoMontoTotal").text(`${model.codMoneda} ${Convert.toMoney(montoTotal)}`);
                $('#tblConcepto').DataTable({
                    searching: true,
                    paging: true,
                    destroy: true,
                    data: conceptos,
                    columns: [
                        { data: "tipoConcepto" },
                        { data: "concepto" },
                        { data: "cantidad" },
                        { data: null, render: (data, type, row) => `${model.codMoneda} ${Convert.toMoney(row.montoFacturado)}` },
                    ]
                });
            });
            tareosTab = true;
        }
    });
    $("#btnNuevoAdjuntoHes").on("click", () => {
        abrirRegistroAdjuntoModal(null, TipoAdjunto.Hes);
    });
    $("#btnNuevoAdjuntoFactura").on("click", () => {
        abrirRegistroAdjuntoModal(null, TipoAdjunto.Factura);
    });
    $("#tblHes > tbody").on("click", '.btn-editar-hes', (e) => {
        let key = e.currentTarget.getAttribute("key");
        let adjunto = adjuntoModel.find(x => x.key === key);
        abrirRegistroAdjuntoModal(adjunto, TipoAdjunto.Hes);
    });
    $("#tblHes > tbody").on("click", '.btn-eliminar-hes', (e) => {
        let descripcion = e.currentTarget.getAttribute("descripcion");
        MessageBox.confirm({
            message: `¿Desea eliminar el adjunto <b>${descripcion}</b>?`,
            buttonTextOk: "Eliminar",
            callbackOk: () => {
                let key = e.currentTarget.getAttribute("key");
                let adjunto = adjuntoModel.find(x => x.key === key);
                adjunto.vigente = false;
                adjunto.grabar = true;
                adjunto.tipoAdjunto = null;
                mostrarAdjuntosHes();
            }
        });
    });
    $("#tblFactura > tbody").on("click", '.btn-editar-factura', (e) => {
        let key = e.currentTarget.getAttribute("key");
        let adjunto = adjuntoModel.find(x => x.key === key);
        abrirRegistroAdjuntoModal(adjunto, TipoAdjunto.Factura);
    });
    $("#tblFactura > tbody").on("click", '.btn-eliminar-factura', (e) => {
        let descripcion = e.currentTarget.getAttribute("descripcion");
        MessageBox.confirm({
            message: `¿Desea eliminar el adjunto <b>${descripcion}</b>?`,
            buttonTextOk: "Eliminar",
            callbackOk: () => {
                let key = e.currentTarget.getAttribute("key");
                let adjunto = adjuntoModel.find(x => x.key === key);
                adjunto.vigente = false;
                adjunto.grabar = true;
                adjunto.tipoAdjunto = null;
                mostrarAdjuntosFactura();
            }
        });
    });
    btnGuardar.on("click", () => {
        if (frmAccion.valid()) {
            if (!model)
                model = new Object();
            model.numeroFactura = numeroFactura.val();
            model.periodo = periodo.val();
            model.numeroHes = numeroHes.val();
            if (adjuntoModel)
                model.adjuntos = adjuntoModel.filter(x => x.grabar);
            let formData = new FormData();
            for (let item in model) {
                Util.crearFormData(formData, item, model[item]);
            }
            if (key !== "") {
                valorizacionService.actualizar(formData, (response) => {
                    window.location.href = URL_BASE + "valorizacion/index";
                });
            }
            return false;
        } else
            frmAccion.addClass("was-validated");
    });
    //Fin: Eventos
    //Ini: Funciones
    function mostrarAdjuntosHes() {
        $('#tblHes').DataTable({
            searching: true,
            paging: false,
            destroy: true,
            data: adjuntoModel.filter(x => x.tipoAdjunto === TipoAdjunto.Hes),
            columns: [
                { data: "descripcion" },
                {
                    data: null,
                    render: (data, type, row) => {
                        if (row.ruta)
                            return `<a target="_blank" href="${URL_BASE}apifileclient/index/${row.ruta}" class="link-adjunto"> Ver adjunto</a>`;
                        else {
                            window.URL = window.URL || window.webkitURL;
                            return `<a target="_blank" href="${window.URL.createObjectURL(row.fileAdjunto)}" class="link-adjunto"> Ver adjunto</a>`;
                        }
                    }
                },
                {
                    className: 'td-accion',
                    orderable: false,
                    data: "key",
                    render: (data, type, row) => {
                        return `<a href="javascript:void(0);" key="${data}" class="btn-editar-hes" title="Editar"><i class="fas fa-edit"></i></a>`;
                    }
                },
            ],
            rowCallback: (row, data) => {
                if (data.vigente)
                    row.style.display = "none";
            }
        });
    }
    function mostrarAdjuntosFactura() {
        $('#tblFactura').DataTable({
            searching: true,
            paging: false,
            destroy: true,
            data: adjuntoModel.filter(x => x.tipoAdjunto === TipoAdjunto.Factura),
            columns: [
                { data: "descripcion" },
                {
                    data: null,
                    render: (data, type, row) => {
                        if (row.ruta)
                            return `<a target="_blank" href="${URL_BASE}apifileclient/index/${row.ruta}" class="link-adjunto"> Ver adjunto</a>`;
                        else {
                            window.URL = window.URL || window.webkitURL;
                            return `<a target="_blank" href="${window.URL.createObjectURL(row.fileAdjunto)}" class="link-adjunto"> Ver adjunto</a>`;
                        }
                    }
                },
                {
                    className: 'td-accion',
                    orderable: false,
                    data: "key",
                    render: (data, type, row) => {
                        return `<a href="javascript:void(0);" key="${data}" class="btn-editar-factura" title="Editar"><i class="fas fa-edit"></i></a>`;
                        //return `<a href="javascript:void(0);" key="${data}" descripcion="${row.descripcion}" style="color:#C0392B;" class="btn-eliminar-factura" title="Eliminar"><i class="fas fa-trash"></i></a>
                        //        &nbsp;&nbsp;<a href="javascript:void(0);" key="${data}" class="btn-editar-factura" title="Editar"><i class="fas fa-edit"></i></a>`;
                    }
                },
            ],
            rowCallback: (row, data) => {
                if (data.vigente)
                    row.style.display = "none";
            }
        });
    }
    function abrirRegistroAdjuntoModal(adjunto, tipo) {
        if (registroAdjuntoModal) {
            registroAdjuntoModal.cargarData(adjunto, tipo);
        } else {
            new UtilService().obtenerHtml("valorizacion/_RegistroAdjunto", (html) => {
                frmAccion.after(html);
                registroAdjuntoModal = new RegistroAdjuntoModal();
                registroAdjuntoModal.configurarVentana(adjunto, tipo, (data) => {
                    if (adjuntoModel === null)
                        adjuntoModel = [];
                    if (!data.key) {
                        data.key = Util.generarKeyTemporal();
                        data.grabar = true;
                        adjuntoModel.unshift(data);
                    } else {
                        let adjunto = adjuntoModel.find(x => x.key === data.key);
                        adjunto.descripcion = data.descripcion;
                        adjunto.ruta = data.ruta;
                        adjunto.fileAdjunto = data.fileAdjunto;
                        adjunto.grabar = true;
                    }
                    if (data.tipoAdjunto === TipoAdjunto.Factura)
                        mostrarAdjuntosFactura();
                    else
                        mostrarAdjuntosHes();
                    return true;
                });
            });
        }
    }
    function listarCotizaciones(codFrenteCliente, select = null) {
        itemService.listar(TipoItemEnum.CotizacionCliente, codFrenteCliente, (response) => {
            let item = itemInit;
            response.forEach(x => {
                item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
            });
            codCotizacionCliente.empty().append(item);
            if (select)
                codCotizacionCliente.val(select);
            codCotizacionCliente.selectpicker("refresh");
        }, false);
    }
    function listarUnidades(codCliente, select = null) {
        itemService.listar(TipoItemEnum.UnidadCliente, codCliente, (response) => {
            let item = itemInit;
            response.forEach(x => {
                item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
            });
            codUnidadCliente.empty().append(item);
            if (select)
                codUnidadCliente.val(select);
            codUnidadCliente.selectpicker("refresh");
        }, false);
    }
    function listarFrentes(codUnidad, select = null) {
        let item = itemInit;
        if (codUnidad) {
            itemService.listar(TipoItemEnum.FrenteCliente, `|${codUnidad}`, (response) => {
                response.forEach(x => {
                    item += '<option key="' + x.key + '" value="' + x.codigo + '">' + x.valor + '</option>';
                });
                codFrenteCliente.empty().append(item);
                if (select)
                    codFrenteCliente.val(select);
                codFrenteCliente.selectpicker("refresh");
            }, false);
        } else {
            codFrenteCliente.empty().append(item);
            codFrenteCliente.selectpicker("refresh");
        }
    }
    //Fin: Funciones
});