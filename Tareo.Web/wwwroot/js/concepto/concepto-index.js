$(document).ready(function () {
    let conceptoService = new ConceptoService();
    let concepto = $("#Concepto");
    //Ini: Inicio
    if (model !== null) {
        concepto.val(model.concepto);
    }
    listarConceptos();
    //Fin: Inicio
    //Ini: Eventos
    $("#btnBuscar").on("click", () => {
        listarConceptos();
    });
    concepto.on("keypress", (e) => {
        if (e.which === 13) {
            listarConceptos();
            return false;
        }
    });
    //Fin: Eventos
    //Ini: Funciones
    function listarConceptos() {
        conceptoService.listar({ concepto: concepto.val() }, (response) => {
            $('#tblConcepto').DataTable({
                searching: false,
                paging: true,
                lengthChange: false,
                destroy: true,
                data: response,
                columns: [
                    { data: "tipoRecurso" },
                    { data: "concepto" },
                    {
                        className: 'td-accion',
                        orderable: false,
                        data: "key",
                        render: (data, type) => {
                            return `<a href="${URL_BASE}concepto/edit/${data}" title="Editar"><i class="fas fa-edit"></i></a>`;
                        }
                    },
                ]
            });
        });
    }
    //Fin: Funciones
});