/**
 * TourGuide — Tours interactivos por modulo usando Intro.js
 * Uso: TourGuide.iniciarTareo(), TourGuide.iniciarCotizacion(), TourGuide.iniciarValorizacion()
 * Auto-inicio en primera visita via localStorage flag.
 */
const TourGuide = {

    _iniciar: function (pasos, flagKey) {
        if (!pasos || pasos.length === 0) return;
        introJs()
            .setOptions({
                steps: pasos,
                nextLabel: 'Siguiente &rarr;',
                prevLabel: '&larr; Anterior',
                doneLabel: 'Entendido',
                skipLabel: 'Saltar',
                showProgress: true,
                showBullets: false,
                exitOnOverlayClick: false,
                scrollToElement: true,
                overlayOpacity: 0.5,
                tooltipClass: 'tour-tooltip-oca'
            })
            .oncomplete(function () {
                if (flagKey) localStorage.setItem(flagKey, '1');
            })
            .onexit(function () {
                if (flagKey) localStorage.setItem(flagKey, '1');
            })
            .start();
    },

    iniciarTareo: function () {
        var pasos = [
            {
                intro: '<strong>Bienvenido al modulo de Tareos</strong><br>Esta guia te mostrara como registrar el trabajo diario en pocos pasos.'
            },
            {
                element: document.querySelector('#CodCliente'),
                intro: '<strong>Paso 1: Selecciona el Cliente</strong><br>Elige la empresa para la que se realizo el trabajo.',
                position: 'bottom'
            },
            {
                element: document.querySelector('#CodUnidadCliente'),
                intro: '<strong>Paso 2: Selecciona la Unidad</strong><br>Cada cliente puede tener varias unidades o divisiones. Elige la correcta.',
                position: 'bottom'
            },
            {
                element: document.querySelector('#CodFrenteCliente'),
                intro: '<strong>Paso 3: Selecciona el Frente</strong><br>El frente es el sitio fisico de trabajo (ej: Zona Norte, Planta 2).',
                position: 'bottom'
            },
            {
                element: document.querySelector('#CodCotizacionCliente'),
                intro: '<strong>Paso 4: Selecciona la Cotizacion</strong><br>La cotizacion es el presupuesto del proyecto. Los recursos disponibles dependen de ella.',
                position: 'bottom'
            },
            {
                element: document.querySelector('#btnBuscar') || document.querySelector('[id*="Buscar"]'),
                intro: '<strong>Paso 5: Haz clic en Buscar</strong><br>Se cargara la grilla con todos los recursos de la cotizacion y los dias del periodo.',
                position: 'bottom'
            },
            {
                element: document.querySelector('#tblTareo'),
                intro: '<strong>Paso 6: La grilla de Tareos</strong><br>Cada <strong>fila</strong> es un recurso (persona o equipo).<br>Cada <strong>columna</strong> es un dia del mes.<br>Haz clic derecho en una celda para registrar o editar el trabajo de ese dia.',
                position: 'top'
            }
        ].filter(function (p) { return !p.element || p.element !== null; });

        TourGuide._iniciar(pasos, 'tour_tareo_visto');
    },

    iniciarCotizacion: function () {
        var pasos = [
            {
                intro: '<strong>Bienvenido al modulo de Cotizaciones</strong><br>Aqui se crea el presupuesto de cada proyecto. Sin cotizacion no se pueden registrar tareos.'
            },
            {
                element: document.querySelector('[href*="cotizacioncliente/create"], [href*="CotizacionCliente/Create"], a[href*="Nuevo"]') || document.querySelector('.acciones-index a'),
                intro: '<strong>Paso 1: Crear nueva cotizacion</strong><br>Haz clic en "Nuevo" para crear el presupuesto de un nuevo proyecto.',
                position: 'bottom'
            },
            {
                element: document.querySelector('#tblCotizacionCliente') || document.querySelector('table'),
                intro: '<strong>Paso 2: Lista de cotizaciones</strong><br>Aqui aparecen todas las cotizaciones. Haz clic en el icono de edicion para agregar recursos y conceptos a cada una.',
                position: 'top'
            },
            {
                intro: '<strong>Dentro de una cotizacion</strong><br>Una vez creada, debes agregar:<br>1. <strong>Recursos</strong> — las personas o equipos que trabajaran<br>2. <strong>Conceptos</strong> — el tipo de facturacion que aplicara<br><br>Sin recursos no hay tareo. Sin conceptos no hay facturacion.'
            }
        ].filter(function (p) { return !p.element || p.element !== null; });

        TourGuide._iniciar(pasos, 'tour_cotizacion_visto');
    },

    iniciarValorizacion: function () {
        var pasos = [
            {
                intro: '<strong>Bienvenido al modulo de Valorizaciones</strong><br>La valorizacion es la factura mensual generada a partir de los tareos del periodo.'
            },
            {
                element: document.querySelector('.acciones-index a') || document.querySelector('[href*="Nuevo"]'),
                intro: '<strong>Paso 1: Crear nueva valorizacion</strong><br>Haz clic en "Nuevo". Debes tener tareos registrados en el periodo a facturar.',
                position: 'bottom'
            },
            {
                element: document.querySelector('#tblValorizacion') || document.querySelector('table'),
                intro: '<strong>Paso 2: Lista de valorizaciones</strong><br>Aqui aparece el historial de valorizaciones por proyecto y periodo.',
                position: 'top'
            },
            {
                intro: '<strong>Flujo de valorizacion</strong><br>1. Selecciona el proyecto y periodo<br>2. Usa <strong>Pre-Registro</strong> para ver el calculo sin guardar<br>3. Si los montos son correctos, confirma y guarda<br>4. Opcionalmente adjunta documentos de soporte<br><br>Una vez guardada, los tareos del periodo quedan marcados como "valorizados".'
            }
        ].filter(function (p) { return !p.element || p.element !== null; });

        TourGuide._iniciar(pasos, 'tour_valorizacion_visto');
    },

    // Verifica si se debe mostrar el tour automaticamente (primera visita)
    autoIniciar: function (modulo) {
        var flagKey = 'tour_' + modulo + '_visto';
        if (!localStorage.getItem(flagKey)) {
            setTimeout(function () {
                if (modulo === 'tareo') TourGuide.iniciarTareo();
                else if (modulo === 'cotizacion') TourGuide.iniciarCotizacion();
                else if (modulo === 'valorizacion') TourGuide.iniciarValorizacion();
            }, 800);
        }
    }
};
