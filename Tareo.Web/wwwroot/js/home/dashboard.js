$(document).ready(function () {
    let dashboardService = new DashboardService();

    dashboardService.listar(function (data) {
        $('#divCargando').hide();

        if (!data || data.length === 0) {
            $('#divSinProyectos').show();
            actualizarStats([], 0, 0);
            return;
        }

        // Calcular estadisticas
        let totalPresupuestadoPEN = 0;
        let totalPresupuestadoUSD = 0;
        let totalFacturadoPEN = 0;
        let totalFacturadoUSD = 0;
        let tieneMixtas = false;

        data.forEach(function (c) {
            if (c.codMoneda === 'USD') {
                totalPresupuestadoUSD += c.montoTotal || 0;
                totalFacturadoUSD += c.montoFacturado || 0;
                if (totalPresupuestadoPEN > 0 || totalFacturadoPEN > 0) tieneMixtas = true;
            } else {
                totalPresupuestadoPEN += c.montoTotal || 0;
                totalFacturadoPEN += c.montoFacturado || 0;
                if (totalPresupuestadoUSD > 0 || totalFacturadoUSD > 0) tieneMixtas = true;
            }
        });

        // Mostrar stats
        $('#statProyectos').text(data.length);
        if (totalPresupuestadoUSD > 0 && totalPresupuestadoPEN > 0) {
            $('#statPresupuesto').html('S/. ' + formatMonto(totalPresupuestadoPEN) + '<br>$ ' + formatMonto(totalPresupuestadoUSD));
            $('#statFacturado').html('S/. ' + formatMonto(totalFacturadoPEN) + '<br>$ ' + formatMonto(totalFacturadoUSD));
        } else if (totalPresupuestadoUSD > 0) {
            $('#statPresupuesto').text('$ ' + formatMonto(totalPresupuestadoUSD));
            $('#statFacturado').text('$ ' + formatMonto(totalFacturadoUSD));
        } else {
            $('#statPresupuesto').text('S/. ' + formatMonto(totalPresupuestadoPEN));
            $('#statFacturado').text('S/. ' + formatMonto(totalFacturadoPEN));
        }

        // Renderizar tarjetas
        let html = '';
        data.forEach(function (c) {
            let simbolo = c.codMoneda === 'USD' ? '$' : 'S/.';
            let montoUsado = c.montoUsado || 0;
            let montoFacturado = c.montoFacturado || 0;
            let montoTotal = c.montoTotal || 0;
            let pctUsado = montoTotal > 0 ? Math.min(Math.round((montoUsado / montoTotal) * 100), 100) : 0;
            let pctFacturado = montoTotal > 0 ? Math.min(Math.round((montoFacturado / montoTotal) * 100), 100) : 0;

            let colorBarra = pctUsado < 60 ? '#1a6b3a' : (pctUsado < 85 ? '#8a6200' : '#c0392b');

            html += `
            <div class="col-xl-4 col-lg-6 col-md-6 mb-4">
                <div class="card dashboard-project-card h-100">
                    <div class="card-header dashboard-project-header">
                        <div class="dashboard-project-cliente">${c.razonSocial || ''}</div>
                        <div class="dashboard-project-frente">
                            <i class="fas fa-map-marker-alt"></i> ${c.frenteCliente || ''}
                        </div>
                    </div>
                    <div class="card-body">
                        <div class="mb-1">
                            <small class="text-muted">Cotizacion:</small>
                            <strong>${c.numero || ''}</strong>
                            <span class="badge dashboard-badge-moneda">${c.codMoneda || ''}</span>
                        </div>
                        <div class="mb-1">
                            <small class="text-muted">${c.descripcion || ''}</small>
                        </div>
                        <hr class="my-2">
                        <div class="d-flex justify-content-between mb-1">
                            <small class="text-muted">Presupuesto total</small>
                            <strong>${simbolo} ${formatMonto(montoTotal)}</strong>
                        </div>
                        <div class="d-flex justify-content-between mb-1">
                            <small class="text-muted">Usado en tareos</small>
                            <span>${simbolo} ${formatMonto(montoUsado)} (${pctUsado}%)</span>
                        </div>
                        <div class="progress mb-2" style="height:8px;">
                            <div class="progress-bar" role="progressbar"
                                style="width:${pctUsado}%; background-color:${colorBarra};"
                                title="Presupuesto usado: ${pctUsado}%">
                            </div>
                        </div>
                        <div class="d-flex justify-content-between mb-2">
                            <small class="text-muted">Facturado</small>
                            <span>${simbolo} ${formatMonto(montoFacturado)} (${pctFacturado}%)</span>
                        </div>
                    </div>
                    <div class="card-footer dashboard-project-footer">
                        <a href="${URL_BASE}Home/IrATareo?key=${c.key}"
                           class="btn btn-primary btn-sm dashboard-btn-tareo">
                            <i class="fas fa-calendar-check"></i> Ir al Tareo
                        </a>
                        <a href="${URL_BASE}Valorizacion/Index"
                           class="btn btn-outline-secondary btn-sm dashboard-btn-val">
                            <i class="fas fa-file-invoice"></i> Valorizaciones
                        </a>
                    </div>
                </div>
            </div>`;
        });

        $('#divProyectos').html(html);
    });

    function formatMonto(n) {
        if (!n) return '0.00';
        return parseFloat(n).toLocaleString('es-PE', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    }
});
