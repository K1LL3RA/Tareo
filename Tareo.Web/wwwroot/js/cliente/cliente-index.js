$(document).ready(function () {
    let clienteService = new ClienteService();
    let ruc = $("#Ruc");
    let razonSocial = $("#RazonSocial");
    //Ini: Inicio
    if (model !== null) {
        ruc.val(model.ruc);
        razonSocial.val(model.razonSocial);
    }
    listarClientes();
    //Fin: Inicio
    //Ini: Eventos
    $("#btnBuscar").on("click", () => {
        listarClientes();
    });
    ruc.on("keypress", (e) => {
        if (e.which === 13) {
            listarClientes();
            return false;
        }
    });
    razonSocial.on("keypress", (e) => {
        if (e.which === 13) {
            listarClientes();
            return false;
        }
    });
    //Fin: Eventos
    //Ini: Funciones
    function listarClientes() {
        clienteService.listar({ ruc: ruc.val(), razonSocial: razonSocial.val() }, (response) => {
            $('#tblCliente').DataTable({
                searching: false,
                paging: true,
                lengthChange: false,
                destroy: true,
                data: response,
                columns: [
                    { data: "codCliente" },
                    { data: "ruc" },
                    { data: "razonSocial" },
                    {
                        className: 'td-accion',
                        orderable: false,
                        data: "key" ,
                        render: (data, type) => {
                            return `<a href="${URL_BASE}cliente/edit/${data}" title="Editar"><i class="fas fa-edit"></i></a>`;
                        }
                    },
                ]
            });
        });
    }
    //Fin: Funciones
});