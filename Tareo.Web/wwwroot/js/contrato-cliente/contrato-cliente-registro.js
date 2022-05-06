$(document).ready(function () {
    let model = null;
    let cargoRecursoModel = null;
    let registroCargoRecursoModal = null;
    let contratoClienteService = new ContratoClienteService();
    let itemService = new ItemService();
    let itemInit = '<option value="">--Seleccione--</option>';
    let codCliente = $("#CodCliente");
    let codCentroCosto = $("#CodCentroCosto");
    let numeroContrato = $("#NumeroContrato");
    let descripcion = $("#Descripcion");
    let fechaInicio = $("#FechaInicio");
    let fechaTermino = $("#FechaTermino");
    let codMoneda = $("#CodMoneda");
    let montoTotal = $("#MontoTotal");
    let sponsor = $("#Sponsor");
    let jefeProyecto = $("#JefeProyecto");
    let montoUsado = $("#MontoUsado");
    let montoFacturado = $("#MontoFacturado");
    let frmAccion = $("#frmAccion");
    //Ini: Inicio
    if (key !== "") {
        contratoClienteService.obtenerPorId(key, (response) => {
            model = response;
            numeroContrato.val(model.numeroContrato);
            descripcion.val(model.descripcion);
            fechaInicio.val(Convert.dateAsString(model.fechaInicio));
            fechaTermino.val(Convert.dateAsString(model.fechaTermino));
            montoTotal.val(model.montoTotal);
            sponsor.val(model.sponsor);
            jefeProyecto.val(model.jefeProyecto);
            montoUsado.val(model.montoUsado);
            montoFacturado.val(model.montoFacturado);
        }, true, false);
    } else {
        fechaInicio.val("");
        fechaTermino.val("");
        montoTotal.val("");
        $('#collapseCargoRecurso').collapse("show");
    }
    $(".datepicker").datepicker({
        todayBtn: "linked",
        language: "es",
        autoclose: true
    });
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
    itemService.listar(TipoItemEnum.CentroCosto, null, (response) => {
        let item = itemInit;
        response.forEach(x => {
            item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
        });
        codCentroCosto.append(item);
        if (model !== null)
            codCentroCosto.val(model.codCentroCosto);
        codCentroCosto.selectpicker();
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
    $("#btnGuardar").on("click", () => {
        if (frmAccion.valid()) {
            if (Convert.toDate(fechaTermino.val()) < Convert.toDate(fechaInicio.val())) {
                MessageBox.alert("La <b>fecha inicio</b> es mayor a la <b>fecha de término</b>");
                return false;
            }
            if (model === null)
                model = new Object();
            model.numeroContrato = numeroContrato.val().toUpperCase();
            model.codCliente = codCliente.val();
            model.codCentroCosto = codCentroCosto.val();
            model.descripcion = descripcion.val().toUpperCase();
            model.fechaInicio = fechaInicio.val();
            model.fechaTermino = fechaTermino.val();
            model.codMoneda = codMoneda.val();
            model.montoTotal = montoTotal.val();
            model.sponsor = sponsor.val().toUpperCase();
            model.jefeProyecto = jefeProyecto.val().toUpperCase();
            if (cargoRecursoModel) {
                model.cargoRecursos = cargoRecursoModel.filter(x => x.grabar);
            }
            if (key !== "") {
                contratoClienteService.actualizar(model, (response) => {
                    window.location.href = URL_BASE + "contratocliente/index";
                });
            } else {
                contratoClienteService.agregar(model, (response) => {
                    window.location.href = URL_BASE + "contratocliente/index";
                });
            }
            return false;
        } else
            frmAccion.addClass("was-validated");
    });
    fechaInicio.on("change", (e) => {
        fechaTermino.datepicker('setStartDate', Convert.toDate(e.currentTarget.value));
    });
    $('#collapseCargoRecurso').on('show.bs.collapse', function () {
        if (key && !cargoRecursoModel) {
            new CargoRecursoService().listar({ keyContratoCliente: key }, (response) => {
                cargoRecursoModel = response;
                mostrarCargoRecursos();
            });
        }
    });
    $("#btnNuevoCargoRecurso").on("click", () => {
        abrirRegistroCargoRecursoModal(null);
    });
    $("#tblCargoRecurso > tbody").on("click", '.btn-editar-cargo-recurso', (e) => {
        let key = $(e.currentTarget).attr("key");
        let cargo = cargoRecursoModel.find(x => x.key === key);
        abrirRegistroCargoRecursoModal(cargo);
    });
    //Fin: Eventos
    //Ini: Funciones
    function mostrarCargoRecursos() {
        $('#tblCargoRecurso').DataTable({
            searching: true,
            paging: false,
            destroy: true,
            data: cargoRecursoModel,
            columns: [
                { data: "codCargoRecurso" },
                { data: "cargoRecurso" },
                { data: "tipoRecurso" },
                {
                    className: 'td-accion',
                    orderable: false,
                    data: "key",
                    render: (data, type) => {
                        return `<a href="javascript:void(0);" key="${data}" class="btn-editar-cargo-recurso" title="Editar"><i class="fas fa-edit"></i></a>`;
                    }
                },
            ]
        });
    }
    function abrirRegistroCargoRecursoModal(cargo) {
        if (registroCargoRecursoModal) {
            registroCargoRecursoModal.cargarData(cargo);
        } else {
            new UtilService().obtenerHtml("contratocliente/_RegistroCargoRecurso", (html) => {
                frmAccion.after(html);
                registroCargoRecursoModal = new RegistroCargoRecursoModal();
                registroCargoRecursoModal.configurarVentana(cargo, (data) => {
                    if (cargoRecursoModel === null)
                        cargoRecursoModel = [];
                    else {
                        let existe = cargoRecursoModel.findIndex(x => x.key !== data.key && x.cargoRecurso.trim() === data.cargoRecurso.trim());
                        if (existe >= 0) {
                            MessageBox.alert("El cargo <b>" + data.cargoRecurso + "</b> ya existe.");
                            return false;
                        }
                    }
                    if (!data.key) {
                        data.key = Util.generarKeyTemporal();
                        data.grabar = true;
                        data.codCargoRecurso = "";
                        cargoRecursoModel.unshift(data);
                    } else {
                        let cargo = cargoRecursoModel.find(x => x.key === data.key);
                        cargo.cargoRecurso = data.cargoRecurso;
                        cargo.grabar = true;
                    }
                    mostrarCargoRecursos();
                    return true;
                });
            });
        }
    }
    //Fin: Funciones
});