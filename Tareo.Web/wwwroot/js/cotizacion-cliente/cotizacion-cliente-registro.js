$(document).ready(function () {
    let cotizacionClienteService = new CotizacionClienteService();
    let itemService = new ItemService();
    let model = null;
    let recursoModel = null;
    let conceptoModel = null;
    let registroRecursoModal = null;
    let registroConceptoModal = null;
    let itemInit = '<option value="">--Seleccione--</option>';
    let codCliente = $("#CodCliente");
    let codUnidadCliente = $("#CodUnidadCliente");
    let codFrenteCliente = $("#CodFrenteCliente");
    let codContratoCliente = null;
    let numero = $("#Numero");
    let descripcion = $("#Descripcion");
    let codMoneda = $("#CodMoneda");
    let montoTotal = $("#MontoTotal");
    let fileAdjunto = $("#FileAdjunto");
    let lnkAdjunto = $("#lnkAdjunto");
    let montoUsado = $("#MontoUsado");
    let montoFacturado = $("#MontoFacturado");
    let frmAccion = $("#frmAccion");
    let editar = true;
    //Ini: Inicio
    if (key !== "") {
        Loading.setText("Cargando datos...");
        cotizacionClienteService.obtenerPorId(key, (response) => {
            model = response;
            numero.val(model.numero);
            descripcion.val(model.descripcion);
            montoTotal.val(model.montoTotal);
            montoUsado.val(model.montoUsado);
            montoFacturado.val(model.montoFacturado);
            if (model.montoUsado && model.montoUsado > 0) {
                //editar = false;
                //$("#btnNuevoRecurso,#btnNuevoConcepto,#btnGuardar").remove();
                frmAccion.find("input,select").prop("disabled", true);
            }
            if (model.adjunto !== "") {
                lnkAdjunto.show();
                lnkAdjunto.attr("href", `${URL_BASE}apifileclient/index/${model.adjunto}`);
                model.adjunto = null;
            }
            new FrenteClienteService().obtenerPorId(model.keyFrenteCliente, (frente) => {
                model.codCliente = frente.codCliente;
                model.codUnidadCliente = frente.codUnidadCliente;
                listarUnidades(model.codCliente, model.codUnidadCliente);
                listarFrentes(model.codUnidadCliente, model.codFrenteCliente);
                //model.codContratoCliente = frente.codContratoCliente;
                codContratoCliente = frente.codContratoCliente;
            }, true, false);
        }, true, false);
    } else {
        codUnidadCliente.selectpicker();
        codFrenteCliente.selectpicker();
        montoTotal.val("");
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
    itemService.listar(TipoItemEnum.Moneda, null, (response) => {
        let item = itemInit;
        response.forEach(x => {
            item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
        });
        codMoneda.append(item);
        if (model !== null)
            codMoneda.val(model.codMoneda);
        codMoneda.selectpicker();
    }, false);
    //Fin: Inicio
    //Ini: Eventos
    codCliente.on("change", (e) => {
        listarUnidades(e.currentTarget.value);
        listarFrentes(null);
    });
    codUnidadCliente.on("change", (e) => {
        listarFrentes(e.currentTarget.value);
    });
    codFrenteCliente.on("change", (e) => {
        new FrenteClienteService().obtenerPorId(e.currentTarget.options[e.currentTarget.selectedIndex].getAttribute("key"), (frente) => {
            codContratoCliente = frente.codContratoCliente;
        });
    });
    fileAdjunto.on("change", (e) => {
        $(e.currentTarget).next('.custom-file-label').html(e.currentTarget.value.replace('C:\\fakepath\\', ''));
    });
    $("#btnGuardar").on("click", () => {
        if (frmAccion.valid()) {
            if (!model)
                model = new Object();
            model.numero = numero.val().toUpperCase();
            model.descripcion = descripcion.val().toUpperCase();
            model.codCliente = codCliente.val();
            model.codUnidadCliente = codUnidadCliente.val();
            model.codFrenteCliente = codFrenteCliente.val();
            model.codMoneda = codMoneda.val();
            model.montoTotal = montoTotal.val();
            if (recursoModel)
                model.recursos = recursoModel.filter(x => x.grabar);
            if (conceptoModel)
                model.conceptos = conceptoModel.filter(x => x.grabar);
            if (fileAdjunto[0].files.length > 0) 
                model.fileAdjunto = fileAdjunto[0].files[0];
            let formData = new FormData();
            for (let item in model) {
                Util.crearFormData(formData, item, model[item]);
            }
            if (key !== "") {
                cotizacionClienteService.actualizar(formData, (response) => {
                    window.location.href = URL_BASE + "cotizacioncliente/index";
                });
            } else {
                cotizacionClienteService.agregar(formData, (response) => {
                    window.location.href = URL_BASE + "cotizacioncliente/index";
                });
            }
            return false;
        } else
            frmAccion.addClass("was-validated");
    });
    $('#collapseRecurso').on('show.bs.collapse', function () {
        if (key && !recursoModel) {
            new CotizacionClienteRecursoService().listar({ keyCotizacionCliente: key }, (response) => {
                recursoModel = response;
                mostrarRecursos();
            });
        }
    });
    $('#collapseConcepto').on('show.bs.collapse', function () {
        if (key && !conceptoModel) {
            new CotizacionClienteConceptoService().listar({ keyCotizacionCliente: key }, (response) => {
                conceptoModel = response;
                mostrarConceptos();
            });
        }
    });
    $("#btnNuevoRecurso").on("click", () => {
        abrirRegistroRecursoModal(null);
    });
    $("#tblCotizacionRecurso > tbody").on("click", '.btn-editar-recurso', (e) => {
        let key = e.currentTarget.getAttribute("key");
        let recurso = recursoModel.find(x => x.keyRecurso === key);
        abrirRegistroRecursoModal(recurso);
    });
    $("#tblCotizacionRecurso > tbody").on("click", '.btn-eliminar-recurso', (e) => {
        let nombres = e.currentTarget.getAttribute("nombres");
        MessageBox.confirm({
            message: `¿Desea eliminar al recurso <b>${nombres}</b>?`,
            buttonTextOk: "Eliminar",
            callbackOk: () => {
                let key = e.currentTarget.getAttribute("key");
                let keyAux = e.currentTarget.getAttribute("keyAux");
                if (keyAux.startsWith("NW-")) {
                    recursoModel = recursoModel.filter(x => x.keyRecurso !== key);
                } else {
                    let recurso = recursoModel.find(x => x.keyRecurso === key);
                    recurso.vigente = false;
                    recurso.grabar = true;
                }
                mostrarRecursos();
            }
        });
    });
    $("#btnNuevoConcepto").on("click", () => {
        abrirRegistroConceptoModal(null);
    });
    $("#tblCotizacionConcepto > tbody").on("click", '.btn-editar-concepto', (e) => {
        let key = e.currentTarget.getAttribute("key");
        let concepto = conceptoModel.find(x => x.keyConcepto === key);
        abrirRegistroConceptoModal(concepto);
    });
    $("#tblCotizacionConcepto > tbody").on("click", '.btn-eliminar-concepto', (e) => {
        let concepto = e.currentTarget.getAttribute("concepto");
        MessageBox.confirm({
            message: `¿Desea eliminar al concepto <b>${concepto}</b>?`,
            buttonTextOk: "Eliminar",
            callbackOk: () => {
                let key = e.currentTarget.getAttribute("key");
                let keyAux = e.currentTarget.getAttribute("keyAux");
                if (keyAux.startsWith("NW-")) {
                    conceptoModel = conceptoModel.filter(x => x.keyConcepto !== key);
                } else {
                    let concepto = conceptoModel.find(x => x.keyConcepto === key);
                    concepto.vigente = false;
                    concepto.grabar = true;
                }
                mostrarConceptos();
            }
        });
    });
    //Fin: Eventos
    //Ini: Funciones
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
    function abrirRegistroRecursoModal(recurso) {
        if (codFrenteCliente.val() === "") {
            MessageBox.alert("Seleccione el frente antes de agregar los recursos");
            return;
        }
        if (registroRecursoModal) {
            registroRecursoModal.cargarData(recurso, editar);
        } else {
            new UtilService().obtenerHtml("cotizacioncliente/_RegistroRecurso", (html) => {
                frmAccion.after(html);
                registroRecursoModal = new RegistroRecursoModal();
                registroRecursoModal.configurarVentana(recurso, codContratoCliente, editar,(data) => {
                    if (recursoModel === null)
                        recursoModel = [];
                    else {
                        let recurso = recursoModel.find(x => x.keyCotizacionCliente !== data.keyCotizacionCliente && x.codRecurso === data.codRecurso);
                        if (recurso) {
                            if (recurso.vigente) {
                                MessageBox.alert("El recurso <b>" + data.nombres + "</b> ya existe.");
                                return false;
                            } else {
                                recurso.vigente = true;
                                recurso.keyRecurso = data.keyRecurso;
                                data.keyCotizacionCliente = recurso.keyCotizacionCliente;
                            }
                        }
                    }
                    if (!data.keyCotizacionCliente) {
                        data.keyCotizacionCliente = Util.generarKeyTemporal();
                        data.grabar = true;
                        recursoModel.unshift(data);
                    } else {
                        let recurso = recursoModel.find(x => x.keyRecurso === data.keyRecurso);
                        recurso.nombres = data.nombres;
                        recurso.precio = data.precio;
                        recurso.codCargoRecurso = data.codCargoRecurso;
                        recurso.cargoRecurso = data.cargoRecurso;
                        recurso.codTipoPrecio = data.codTipoPrecio;
                        recurso.tipoPrecio = data.tipoPrecio;
                        recurso.codTipoRecurso = data.codTipoRecurso;
                        recurso.codRecurso = data.codRecurso;
                        recurso.grabar = true;
                    }
                    mostrarRecursos();
                    return true;
                });
            });
        }
    }
    function mostrarRecursos() {
        $('#tblCotizacionRecurso').DataTable({
            searching: true,
            paging: false,
            destroy: true,
            data: recursoModel,
            columns: [
                { data: "cargoRecurso" },
                { data: "nombres" },
                { data: "cantidadMeses" },
                { data: null, render: (data, type, row) => `${codMoneda.val()} ${Convert.toMoney(row.precio)}` },
                { data: "tipoPrecio" },
                { data: "observacion" },
                {
                    className: 'td-accion',
                    orderable: false,
                    data: "keyRecurso",
                    render: (data, type, row) => {
                        return `${editar ? `<a href="javascript:void(0);" key="${data}" keyAux="${row.keyCotizacionCliente}" nombres="${row.nombres}" style="color:#C0392B;" class="btn-eliminar-recurso" title="Eliminar"><i class="fas fas fa-trash"></i></a>` : ""}
                                &nbsp;&nbsp;<a href="javascript:void(0);" key="${data}" class="btn-editar-recurso" title="Editar"><i class="fas fa-edit"></i></a>`;
                    }
                },
            ],
            rowCallback: (row, data) => {
                if (!data.vigente)
                    row.style.display = "none";
            }
        });
    }
    function abrirRegistroConceptoModal(concepto) {
        if (registroConceptoModal) {
            registroConceptoModal.cargarData(concepto, editar);
        } else {
            new UtilService().obtenerHtml("cotizacioncliente/_RegistroConcepto", (html) => {
                frmAccion.after(html);
                registroConceptoModal = new RegistroConceptoModal();
                registroConceptoModal.configurarVentana(concepto, editar,(data) => {
                    if (conceptoModel === null)
                        conceptoModel = [];
                    else {
                        let concepto = conceptoModel.find(x => x.keyCotizacionCliente !== data.keyCotizacionCliente && x.codConcepto === data.codConcepto);
                        if (concepto) {
                            if (concepto.vigente) {
                                MessageBox.alert("El Concepto <b>" + data.concepto + "</b> ya existe.");
                                return false;
                            } else {
                                concepto.vigente = true;
                                concepto.keyRecurso = data.keyConcepto;
                                data.keyCotizacionCliente = concepto.keyCotizacionCliente;
                            }
                        }
                    }
                    if (!data.keyCotizacionCliente) {
                        data.keyCotizacionCliente = Util.generarKeyTemporal();
                        data.grabar = true;
                        conceptoModel.unshift(data);
                    } else {
                        let concepto = conceptoModel.find(x => x.keyConcepto === data.keyConcepto);
                        concepto.precio = data.precio;
                        concepto.codTipoConcepto = data.codTipoConcepto;
                        concepto.tipoConcepto = data.tipoConcepto;
                        concepto.codTipoPrecio = data.codTipoPrecio;
                        concepto.tipoPrecio = data.tipoPrecio;
                        concepto.codConcepto = data.codConcepto;
                        concepto.concepto = data.concepto;
                        concepto.grabar = true;
                    }
                    mostrarConceptos();
                    return true;
                });
            });
        }
    }
    function mostrarConceptos() {
        $('#tblCotizacionConcepto').DataTable({
            searching: true,
            paging: false,
            destroy: true,
            data: conceptoModel,
            columns: [
                { data: "tipoConcepto" },
                { data: "concepto" },
                { data: "cantidadMeses" },
                { data: null, render: (data, type, row) => `${codMoneda.val()} ${Convert.toMoney(row.precio)}` },
                { data: "tipoPrecio" },
                {
                    className: 'td-accion',
                    orderable: false,
                    data: "keyConcepto",
                    render: (data, type, row) => {
                        return `${editar ? `<a href="javascript:void(0);" key="${data}" keyAux="${row.keyCotizacionCliente}" concepto="${row.concepto}" style="color:#C0392B;" class="btn-eliminar-concepto" title="Eliminar"><i class="fas fa-trash"></i></a>` : ""}
                                &nbsp;&nbsp;<a href="javascript:void(0);" key="${data}" class="btn-editar-concepto" title="Editar"><i class="fas fa-edit"></i></a>`;
                    }
                },
            ],
            rowCallback: (row, data) => {
                if (!data.vigente)
                    row.style.display = "none";
            }
        });
    }
    //Fin: Funciones
});