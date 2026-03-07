# Agente de Seguimiento — Mejoras UX para Coordinadores

> Este agente documenta el plan, estado y archivos afectados de las mejoras de experiencia de usuario implementadas para los coordinadores de servicio.
>
> Referencias cruzadas: `Agentes/frontend.md`, `Agentes/backend.md`, `Agentes/CAMBIOS.md`

---

## Objetivo

Reducir la friccion del sistema para los coordinadores de servicio:
- De 4 pasos para llegar al tareo → 1 clic desde el dashboard
- Tour guiado que ensenha el flujo correcto en cada modulo
- Autocargar la ultima seleccion en Tareos

---

## Mejoras Planificadas

| # | Mejora | Estado | Modulo |
|---|--------|--------|--------|
| 1 | Dashboard de inicio con proyectos activos | ✅ Completado | Home |
| 2 | Boton "Ir al Tareo" con navegacion directa | ✅ Completado | Home → Tareo |
| 3 | Tour guiado por modulo (Intro.js) | ✅ Completado | Tareo, Cotizacion, Valorizacion |

---

## Mejora 1 — Dashboard de Inicio

**Estado:** ✅ Completado

### Descripcion
Reemplaza la pagina de bienvenida vacia con un dashboard que muestra todas las cotizaciones activas del sistema, con barras de progreso de presupuesto y acceso directo a cada modulo.

### Archivos Modificados

| Archivo | Tipo de cambio |
|---------|----------------|
| `Tareo.Web/Views/Home/Index.cshtml` | Reescritura completa — nuevo dashboard |
| `Tareo.Web/Controllers/HomeController.cs` | Agregado metodo `IrATareo(string key)` |
| `Tareo.Web/Controllers/ApiClient/APIClientController.cs` | Agregado `ListarCotizacionDashboard()` |
| `Tareo.Web/wwwroot/js/service/dashboard-service.js` | Nuevo archivo — servicio de datos |
| `Tareo.Web/wwwroot/js/home/dashboard.js` | Nuevo archivo — logica del dashboard |
| `Tareo.Web/wwwroot/css/site.css` | Agregados estilos `.dashboard-*` |
| `Tareo.Web/wwwroot/css/site.min.css` | Minificado equivalente |
| `Tareo.Web/bundleconfig.json` | Registrado bundle `home/dashboard.min.js` |

### Como Funciona

```
Usuario hace login
  → Ve dashboard con todas las cotizaciones
  → Cada tarjeta muestra: cliente, frente, presupuesto, barra de progreso
  → Click "Ir al Tareo" → HomeController.IrATareo(key)
      → Descifra ID cotizacion
      → Obtiene datos via API
      → Guarda en sesion: CLIENTE, FRENTE_CLIENTE, COTIZACION_CLIENTE
      → Redirige a /Tareo/Index (con seleccion preestablecida)
```

### Endpoint Nuevo en APIClientController

```csharp
[HttpGet]
public async Task<IActionResult> ListarCotizacionDashboard()
// Llama: GET /v1/CotizacionCliente (sin filtros)
// Retorna: IEnumerable con Key cifrada, razonSocial, frenteCliente,
//          montoTotal, montoUsado, montoFacturado, descripcion, codMoneda
```

### Accion Nueva en HomeController

```csharp
public async Task<IActionResult> IrATareo(string key)
// 1. Descifra key → CodCotizacionCliente
// 2. GET /v1/CotizacionCliente/{id}
// 3. SetSesion(CLIENTE, { codCliente })
// 4. SetSesion(FRENTE_CLIENTE, { codFrenteCliente, codUnidadCliente })
// 5. SetSesion(COTIZACION_CLIENTE, { codCotizacionCliente })
// 6. return Redirect("/Tareo/Index")
```

---

## Mejora 2 — Tour Guiado (Intro.js)

**Estado:** ✅ Completado

### Descripcion
Tour interactivo paso a paso que resalta los elementos correctos de la pantalla y explica que hacer en cada modulo. Se activa automaticamente la primera vez que el coordinador visita cada modulo, y manualmente con el boton "Guia".

### Libreria Usada
- **Intro.js v7** — ligera, sin dependencias, compatible con jQuery
- Archivos: `wwwroot/lib/intro.js/intro.min.js` y `intro.min.css`

### Archivos Modificados

| Archivo | Tipo de cambio |
|---------|----------------|
| `Tareo.Web/Views/Shared/_Layout.cshtml` | Agregados CSS y JS de Intro.js |
| `Tareo.Web/wwwroot/lib/intro.js/intro.min.js` | Nuevo archivo (libreria) |
| `Tareo.Web/wwwroot/lib/intro.js/introjs.min.css` | Nuevo archivo (estilos libreria) |
| `Tareo.Web/wwwroot/js/tour-guide.js` | Nuevo archivo — tours por modulo |
| `Tareo.Web/Views/Tareo/Index.cshtml` | Agregados `data-intro`, `data-step`, boton Guia |
| `Tareo.Web/Views/CotizacionCliente/Index.cshtml` | Agregados `data-intro`, `data-step`, boton Guia |
| `Tareo.Web/Views/Valorizacion/Index.cshtml` | Agregados `data-intro`, `data-step`, boton Guia |

### Tours Implementados

| Modulo | Funcion JS | Pasos |
|--------|-----------|-------|
| Tareo | `TourGuide.iniciarTareo()` | 6 pasos: cliente → frente → cotizacion → buscar → grilla → guardar |
| Cotizacion | `TourGuide.iniciarCotizacion()` | 4 pasos: nuevo → recurso → concepto → guardar |
| Valorizacion | `TourGuide.iniciarValorizacion()` | 5 pasos: nuevo → periodo → pre-registro → confirmar → adjunto |

### Comportamiento

- **Primera visita:** Tour se inicia automaticamente (se guarda flag en `localStorage`)
- **Visitas siguientes:** Tour solo si usuario hace clic en boton "Guia"
- **Boton Guia:** Aparece en el encabezado de cada modulo con el icono `?`

---

## Como Probar

```
1. dotnet run (API en puerto 36454)
2. dotnet run (Web en puerto 29449)
3. Abrir http://localhost:29449
4. Login con cualquier usuario
5. Verificar dashboard con cotizaciones y barras de progreso
6. Click "Ir al Tareo" en una cotizacion
7. Verificar que Tareo/Index carga con cliente/frente/cotizacion ya seleccionados
8. Click boton "Guia" en Tareo → verificar tour paso a paso
9. Navegar a Cotizacion y Valorizacion → verificar boton "Guia" y tour
```

---

## Notas Tecnicas

- Los IDs en el dashboard viajan cifrados (patron estandar del sistema)
- `IrATareo` usa `HttpClient` interno para obtener datos de la cotizacion antes de guardar sesion
- El tour de Tareo espera 800ms antes de iniciarse (los selectores cargan via AJAX)
- `localStorage` key usada: `tour_[modulo]_visto` (ej: `tour_tareo_visto`)
