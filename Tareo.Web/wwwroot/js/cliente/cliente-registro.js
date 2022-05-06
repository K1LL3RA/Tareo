$(document).ready(function () {
    let clienteService = new ClienteService();
    let unidadClienteService = new UnidadClienteService();
    let model = null;
    let unidadModel = null;
    let ruc = $("#Ruc");
    let razonSocial = $("#RazonSocial");
    let frmAccion = $("#frmAccion");
    let registroUnidadModal = null;
    //Ini: Inicio
    if (key !== "") {
        Loading.setText("Cargando datos...");
        clienteService.obtenerPorId(key, (response) => {
            model = response;
            ruc.val(model.ruc);
            razonSocial.val(model.razonSocial);
        });
        unidadClienteService.listar({ keyCliente: key }, (response) => {
            unidadModel = response;
            mostrarUnidades(response);
        });
    }
    //Fin: Inicio
    //Ini: Eventos
    $("#btnGuardar").on("click", () => {
        if (frmAccion.valid()) {
            if (model === null)
                model = new Object();
            model.ruc = ruc.val();
            model.razonSocial = razonSocial.val().toUpperCase();
            if (unidadModel !== null) {
                model.unidades = unidadModel.filter(x => x.grabar);
            }
            if (key !== "") {
                clienteService.actualizar(model, (response) => {
                    window.location.href = URL_BASE + "cliente/index";
                });
            } else {
                clienteService.agregar(model, (response) => {
                    window.location.href = URL_BASE + "cliente/index";
                });
            }
            return false;
        }
        else
            frmAccion.addClass("was-validated");
    });
    $("#btnNuevaUnidad").on("click", () => {
        abrirModalUnidad(null);
    });
    $("#tblUnidad > tbody").on("click", '.btn-editar-unidad', (e) => {
        let key = $(e.currentTarget).attr("key");
        let unidad = unidadModel.find(x => x.key === key);
        abrirModalUnidad(unidad);
    });
    //Fin: Eventos
    //Ini: Funciones
    function mostrarUnidades(data) {
        $('#tblUnidad').DataTable({
            searching: true,
            paging: false,
            destroy: true,
            data: data,
            columns: [
                { data: "codUnidadCliente" },
                { data: "unidadCliente" },
                {
                    className: 'td-accion',
                    orderable: false,
                    data: "key",
                    render: (data, type) => {
                        return `<a href="javascript:void(0);" key="${data}" class="btn-editar-unidad" title="Editar"><i class="fas fa-edit"></i></a>`;
                    }
                },
            ]
        });
    }
    function abrirModalUnidad(unidad) {
        if (registroUnidadModal) {
            registroUnidadModal.cargarData(unidad);
        } else {
            new UtilService().obtenerHtml("cliente/_RegistroUnidad", (html) => {
                frmAccion.after(html);
                registroUnidadModal = new RegistroUnidadModal();
                registroUnidadModal.configurarVentana(unidad, (data) => {
                    if (unidadModel === null)
                        unidadModel = [];
                    else {
                        let existe = unidadModel.findIndex(x => x.key !== data.key && x.unidadCliente.trim() === data.unidadCliente.trim());
                        if (existe >= 0) {
                            MessageBox.alert("La unidad <b>" + data.unidadCliente + "</b> ya existe.");
                            return false;
                        }
                    }
                    if (!data.key) {
                        data.key = Util.generarKeyTemporal();
                        data.grabar = true;
                        data.codUnidadCliente = "";
                        unidadModel.unshift(data);
                    } else {
                        let unidad = unidadModel.find(x => x.key === data.key);
                        unidad.unidadCliente = data.unidadCliente;
                        unidad.grabar = true;
                    }
                    mostrarUnidades(unidadModel);
                    return true;
                });
            });
        }
    }
    //Fin: Funciones
});