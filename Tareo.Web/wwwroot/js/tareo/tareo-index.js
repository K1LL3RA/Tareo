$(document).ready(function () {
    let tareoService = new TareoService();
    let itemService = new ItemService();
    let tipoTareoService = new TipoTareoService();
    let cotizacionClienteConceptoService = new CotizacionClienteConceptoService();
    let tareoConceptoCotizacionService = new TareoConceptoCotizacionService();
    let registroValorizacionModel = null;
    let registroConceptoTareoModal = null;
    let itemInit = '<option value="">--Seleccione--</option>';
    let codCliente = $("#CodCliente");
    let codUnidadCliente = $("#CodUnidadCliente");
    let codFrenteCliente = $("#CodFrenteCliente");
    let codCotizacionCliente = $("#CodCotizacionCliente");
    let fechas = $("#Fechas");
    let tblTareo = $("#tblTareo");
    let contextMenu = $("#ulMenu");
    let frmTareo = $("#frmTareo");
    let tareos = null;
    let dataTable = null;
    let tiposTareo = null;
    let conceptos = null;
    let fechaDesde = moment().subtract(7, 'days');
    let fechaHasta = moment().add(1, 'days');
    const AccionesMenu = { Valorizar: "V", Eliminar: "E", NoFacturable: "NF", Tareo: "T", Concepto: "C", SinAccion: "XX" };
    const TipoConcepto = { Tareo: "T", TareoManual: "NTR", Valorizacion: "FI" };
    //Ini: Inicio
    fechas.daterangepicker({
        opens: 'left',
        startDate: fechaDesde,
        endDate: fechaHasta,
        autoUpdateInput: true,
        locale: {
            applyLabel: 'Aceptar',
            cancelLabel: 'Cancelar'
        }
    }, (start, end) => {
        fechaHasta = end;
        fechaDesde = start;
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
    tipoTareoService.listar(null, (response) => {
        tiposTareo = response;
    }, false);
    //Fin: Inicio
    //Ini: Eventos
    codCliente.on("change", (e) => {
        //$(".dp-cliente").hide(); -->
        if (e.currentTarget.value === "") {
            codUnidadCliente.empty();
            codUnidadCliente.selectpicker("refresh").trigger('change'); //-->
        } else {
            itemService.listar(TipoItemEnum.UnidadCliente, e.currentTarget.value, (response) => {
                let item = itemInit;
                response.forEach(x => {
                    item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
                });
                codUnidadCliente.empty().append(item);

                if (response.length == 1) //-->
                    codUnidadCliente.val(response[0].codigo).trigger('change'); //-->

                if (model !== null)
                    codUnidadCliente.val(model.codUnidadCliente);
                codUnidadCliente.selectpicker("refresh");
                //codUnidadCliente.closest(".dp-cliente").show(); -->
            }, false);
        }
    });
    codUnidadCliente.on("change", (e) => {
        //$(".dp-unidad").hide(); -->
        if (e.currentTarget.value === "") {
            codFrenteCliente.empty();
            codFrenteCliente.selectpicker("refresh").trigger('change'); //-->
        } else {
            itemService.listar(TipoItemEnum.FrenteCliente, `|${e.currentTarget.value}`, (response) => {
                let item = itemInit;
                response.forEach(x => {
                    item += '<option value="' + x.codigo + '">' + x.valor + '</option>';
                });
                codFrenteCliente.empty().append(item);

                if (response.length == 1) //-->
                    codFrenteCliente.val(response[0].codigo).trigger('change');

                if (model !== null)
                    codFrenteCliente.val(model.codFrenteCliente);
                codFrenteCliente.selectpicker("refresh");
                //codFrenteCliente.closest(".dp-cliente").show(); -->
            }, false);
        }
    });
    codFrenteCliente.on("change", (e) => {
        if (e.currentTarget.value === "") {
            codCotizacionCliente.empty();
            //codCotizacionCliente.closest(".dp-cliente").hide(); -->
            //codFrenteCliente.selectpicker("refresh");
            codCotizacionCliente.selectpicker("refresh").trigger('change'); //-->
        } else {
            itemService.listar(TipoItemEnum.CotizacionCliente, e.currentTarget.value, (response) => {
                let item = itemInit;
                response.forEach(x => {
                    item += '<option key="' + x.key + '" value="' + x.codigo + '">' + x.valor + '</option>';
                });
                codCotizacionCliente.empty().append(item);

                if (response.length == 1) //-->
                    codCotizacionCliente.val(response[0].codigo).trigger('change');

                if (model !== null)
                    codCotizacionCliente.val(model.codCotizacionCliente);
                codCotizacionCliente.selectpicker("refresh");
                //codCotizacionCliente.closest(".dp-cliente").show(); -->
            }, false);
        }
    });
    codCotizacionCliente.on("change", (e) => {
        if (e.currentTarget.value) {
            let key = e.currentTarget.options[e.currentTarget.selectedIndex].getAttribute("key");
            cotizacionClienteConceptoService.listar({ keyCotizacionCliente: key }, (response) => {
                response = response.filter(x => x.vigente);
                conceptos = response;
                let item = "";
                tiposTareo.forEach(x => {
                    item += `<li class="dropdown-item cursor-pointer" accion="${AccionesMenu.Tareo}" facturable="${x.facturable}" cod-tipo-tareo="${x.codTipoTareo}">${x.tipoTareo}</li>`;
                });
                item += '<li><hr class="linea linea-menu-context" /></li>';
                item += `<li class="dropdown-item dropleft" accion="${AccionesMenu.SinAccion}"><span style="font-weight:bold;" class="dropdown-toggle" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">Otros Gastos</span>`;
                item += `<ul class="submenu dropdown-menu dropdown-menu-context dropdown-menu-lg-right">`;
                response.filter(x => x.codTipoConcepto === TipoConcepto.TareoManual).forEach(x => {
                    item += `<li class="dropdown-item cursor-pointer" accion="${AccionesMenu.Concepto}" precio="${x.precio}" cod-concepto="${x.codConcepto}">${x.concepto}</li>`;
                });
                item += `</ul></li>`;
                item += '<li><hr class="linea linea-menu-context" /></li>';
                item += `<li class="dropdown-item cursor-pointer" accion="${AccionesMenu.Valorizar}">Valorizar</li>`;
                item += '<li><hr class="linea linea-menu-context" /></li>';
                item += `<li class="dropdown-item cursor-pointer" accion="${AccionesMenu.Eliminar}">Eliminar</li>`;
                item += '<li><hr class="linea linea-menu-context" /></li>';
                item += `<li class="dropdown-item cursor-pointer" accion="${AccionesMenu.NoFacturable}">No Facturable</li>`;
                contextMenu.empty().append(item);
            }, false);
        }
    });
    tblTareo.on("contextmenu", ".seleccionable", (e) => {
        e.preventDefault();
        if (e.ctrlKey) return;
        let data = dataTable.cells({ selected: true });
        if (data[0].length === 0)
            dataTable.cell(e.currentTarget).node().click();
        contextMenu
            .show()
            .css({
                position: "absolute",
                left: getMenuPosition(e.clientX, 'width', 'scrollLeft') - 260,
                top: getMenuPosition(e.clientY, 'height', 'scrollTop') - 160
            });
    });
    contextMenu.on("click", "li", (e) => {
        let accion = e.currentTarget.getAttribute("accion");
        let codTipoTareo = e.currentTarget.getAttribute("cod-tipo-tareo");
        let facturable = e.currentTarget.getAttribute("facturable");
        let codConcepto = e.currentTarget.getAttribute("cod-concepto");
        if (accion !== AccionesMenu.SinAccion) {
            let data = dataTable.cells({ selected: true });
            tareos = [];
            let ok = true;
            for (let cell of data[0]) {
                let nodoCelda = dataTable.cell(cell.row, cell.column).node();
                if (nodoCelda.getAttribute("key") === "" && (accion === AccionesMenu.Eliminar || accion === AccionesMenu.NoFacturable || accion === AccionesMenu.Concepto || accion === AccionesMenu.Valorizar)) {
                    MessageBox.alert("Debe seleccionar solo días tareados");
                    ok = false;
                    break;
                }
                if (accion === AccionesMenu.NoFacturable && nodoCelda.getAttribute("facturable") === "false") {
                    ok = false;
                    break;
                }
                let tareo = new Object();
                tareo.key = nodoCelda.getAttribute("key");
                tareo.keyRecurso = nodoCelda.getAttribute("key-recurso");
                tareo.codCotizacionCliente = codCotizacionCliente.val();
                tareo.keyCotizacionCliente = nodoCelda.getAttribute("key-cotizacion");
                if (accion !== AccionesMenu.Eliminar)
                    tareo.codTipoTareo = codTipoTareo ? codTipoTareo : nodoCelda.getAttribute("tipo-tareo");
                tareo.fecha = nodoCelda.getAttribute("fecha");
                if (accion === AccionesMenu.NoFacturable)
                    tareo.facturable = false;
                else
                    tareo.facturable = facturable ? facturable : nodoCelda.getAttribute("facturable");
                tareos.push(tareo);
            }
            //ejecutamos la operacion en la BD
            if (ok) {
                if (accion === AccionesMenu.Tareo || accion === AccionesMenu.NoFacturable || accion === AccionesMenu.Eliminar) {
                    tareoService.agregar({ model: tareos }, (response) => {
                        if (response.header.codigo === HeaderEnum.Correcto) {
                            MessageBox.info("Tareo registrado correctamente");
                            listarTareos();
                        } else {
                            MessageBox.alert("Se encontró las siguientes incosistencias al procesar operación: <br/>" + response.header.descripcion);
                        }
                    });
                } else if (accion === AccionesMenu.Concepto) {
                    let concepto = e.currentTarget.textContent;
                    let precio = e.currentTarget.getAttribute("precio");
                    let data = { concepto: concepto, precio: precio };
                    if (registroConceptoTareoModal) {
                        registroConceptoTareoModal.cargarData(data);
                    } else {
                        new UtilService().obtenerHtml("tareo/_Concepto", (html) => {
                            $("#divConenedor").after(html);
                            registroConceptoTareoModal = new RegistroConceptoTareoModal();
                            registroConceptoTareoModal.configurarVentana(data, (cantidad) => {
                                let conceptos = [];
                                tareos.forEach(x => {
                                    conceptos.push({
                                        keyTareo: x.key,
                                        keyCotizacionCliente: x.keyCotizacionCliente,
                                        codConcepto: codConcepto,
                                        cantidad: cantidad
                                    });
                                });
                                tareoConceptoCotizacionService.agregar({ model: conceptos }, (response) => {
                                    if (response.header.codigo === HeaderEnum.Correcto) {
                                        MessageBox.info("Gasto registrado correctamente");
                                        listarTareos();
                                    } else {
                                        MessageBox.alert("Se encontró las siguientes incosistencias al procesar operación: <br/>" + response.header.descripcion);
                                    }
                                });
                            });
                        });
                    }
                } else if (accion === AccionesMenu.Valorizar) {
                    if (registroValorizacionModel) {
                        registroValorizacionModel.cargarData(tareos);
                    } else {
                        new UtilService().obtenerHtml("tareo/_Valorizacion", (html) => {
                            $("#divConenedor").after(html);
                            registroValorizacionModel = new RegistroValorizacionModel();
                            console.log(conceptos);
                            registroValorizacionModel.configurarVentana(tareos, conceptos.filter(c => c.codTipoConcepto.trim() === TipoConcepto.Valorizacion), () => {
                                listarTareos();
                            });
                        });
                    }
                }
            }
            //else {
            //refrescamos la tabla
            //dataTable.cells({ selected: true }).deselect();
            //}
            contextMenu.hide();
        } else {
            e.stopPropagation();
            e.preventDefault();
        }
    });
    $('body').click(() => {
        contextMenu.hide();
    });
    $("#btnBuscar").on("click", () => {
        if (frmTareo.valid()) {
            listarTareos();
            return false;
        } else
            frmTareo.addClass("was-validated");
    });
    //Fin: Eventos
    //Ini: Funciones
    function listarTareos() {
        let request = new Object();
        request.codCliente = codCliente.val();
        request.codUnidadCliente = codUnidadCliente.val();
        request.codFrenteCliente = codFrenteCliente.val();
        request.codCotizacionCliente = codCotizacionCliente.val();
        request.fechaDesde = fechaDesde.format("DD/MM/YYYY");
        request.fechaHasta = fechaHasta.format("DD/MM/YYYY");

        //Nombre del dia
        /*const nombreDia = [ 'domingo', 'lunes', 'martes', 'miércoles', 'jueves', 'viernes', 'sábado', ];*/
        const nombreDia = ['D', 'L', 'M', 'X', 'J', 'V', 'S',];

        tareoService.listar(request, (response) => {
            if (response.length > 0) {
                let meses = [...new Set(response[0].tareos.map(item => item.fecha.substr(0, 7)))];
                let thead = '<tr><th rowspan="2" class="th-titulo-width">Empleado</th><th rowspan="2" class="th-titulo-width">Posicion</th>';
                meses.forEach(x => {
                    let cantidadDias = response[0].tareos.filter(t => t.fecha.substr(0, 7) === x).length;
                    thead += `<th class="text-center" colspan="${cantidadDias}">${x}</th>`;
                });
                thead += `</tr><tr>`;
                response[0].tareos.forEach(x => {
                    /*thead += `<th class="text-center" style="min-width:40px;">${x.fecha.substr(8, 2)}</th>`;*/
                    //Agregar nombre del dia 
                    thead += `<th class="text-center" style="min-width:40px;">${nombreDia[new Date(x.fecha).getDay()]} <br/> ${x.fecha.substr(8, 2)}</th>`;
                });
                thead += '</tr>';
                let tbody = '';
                response.forEach(x => {
                    tbody += `<tr><td>${x.nombres}</td><td>${x.posicion}</td>`;
                    x.tareos.forEach(t => {
                        tbody += `<td key="${t.key}" key-cotizacion="${t.keyCotizacionCliente}" facturable="${t.facturable}" key-recurso="${x.key}" tipo-tareo="${t.codTipoTareo}" fecha="${Convert.dateAsString(t.fecha)}" class="seleccionable text-center ${t.codTipoTareo ? (t.facturable ? "estado-3" : "estado-7") : "estado-8"}">${t.codTipoTareo ? t.codTipoTareo : ""}${t.codValorizacion ? '<i class="fas fa-check-circle valorizado"></i>' : ""}${t.cantidadConcepto > 0 ? `<span class="estado-4 otro-gasto">${t.cantidadConcepto}</span>`: ""}</td>`;
                    });
                    tbody += '</tr>';
                });
                if (dataTable) {
                    dataTable.clear().destroy();
                }
                tblTareo.find("thead").empty().append(thead);
                tblTareo.find("tbody").empty().append(tbody);
                dataTable = $(`#${tblTareo.attr("id")}`).DataTable({
                    searching: false,
                    paging: false,
                    info: false,
                    ordering: false,
                    destroy: true,
                    select: {
                        //blurable: true,
                        style: 'os',
                        items: 'cell',
                        className: 'cell-selected',
                        info: false,
                        selector: '.seleccionable'
                    }
                });
                //Ini: prevenir errores de seleccion
                dataTable.cell({ row: 0, column: 2 }).node().click();
                dataTable.cells({ selected: true }).deselect();
                //Fin: prevenir errores de seleccion
            }
        });
    }
    function getMenuPosition(mouse, direction, scrollDir) {
        let win = $(window)[direction](),
            scroll = $(window)[scrollDir](),
            menu = contextMenu[direction](),
            position = mouse + scroll;
        if (mouse + menu > win && menu < mouse)
            position -= menu;
        return position;
    }
    //Fin: Funciones
});