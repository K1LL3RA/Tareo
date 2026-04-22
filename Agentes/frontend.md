# Agente Frontend — Tareo.Web

> Referencias cruzadas:
> - Si necesitas saber que endpoint llamar en la API → lee `Agentes/backend.md`
> - Si necesitas entender la estructura de datos que viene de la BD → lee `Agentes/base-de-datos.md`
> - Para arquitectura general y constantes → lee `Agentes/general.md`

## Rol
Capa de presentacion MVC. Las vistas Razor se renderizan en servidor. La interaccion dinamica usa jQuery/AJAX llamando al propio servidor Web (nunca directamente a la API).

## Estructura del Proyecto

```
Tareo.Web/
├── Controllers/
│   ├── Base/
│   │   ├── BaseController.cs          → JsonOk(), JsonError(), SetSesion(), GetSesion()
│   │   └── BaseSesionController.cs    → GetCurrentUserLogin(), SetTempMessage()
│   ├── ApiClient/
│   │   ├── APIClientController.cs     → Proxy HTTP hacia Tareo.API (todas las entidades)
│   │   ├── APIFileClientController.cs → Descarga de archivos adjuntos
│   │   └── APIUtilExcelController.cs  → Descarga de reportes Excel
│   ├── LoginController.cs
│   ├── HomeController.cs
│   ├── TareoController.cs             → Solo retorna Views y PartialViews
│   ├── ValorizacionController.cs
│   ├── CotizacionClienteController.cs
│   ├── ClienteController.cs
│   ├── RecursoController.cs
│   ├── FrenteClienteController.cs
│   ├── ContratoClienteController.cs
│   ├── ConceptoController.cs
│   └── ReporteController.cs
├── Views/
│   ├── Shared/   → _Layout.cshtml
│   ├── Tareo/    → Index.cshtml, _Valorizacion.cshtml (partial), _Concepto.cshtml (partial)
│   ├── Valorizacion/, CotizacionCliente/, Cliente/, Recurso/
│   ├── FrenteCliente/, ContratoCliente/, Concepto/, Reporte/, Login/
├── Models/                            → ViewModels espejo de DTOs de la API
│   └── APIMessage.cs                  → { Header: { Codigo, Descripcion }, Respuesta: T }
├── wwwroot/
│   ├── js/
│   │   ├── constantes.js              → URLs del APIClient
│   │   ├── ajax.js                    → Wrapper $.ajax con loading y errores
│   │   ├── util.js, convert.js, loading.js, message-box.js
│   │   ├── service/                   → Servicios JS por entidad
│   │   ├── tareo/, valorizacion/, cotizacion-cliente/, etc.
│   │   └── *.min.js                   → NO editar — generados por BuildBundlerMinifier
│   └── css/  → editar .css y .min.css en pareja (BuildBundlerMinifier NO se ejecuta automaticamente)
├── SessionCheck.cs                    → ActionFilter: redirige a login si sesion nula
├── bundleconfig.json                  → Config de minificacion
└── appsettings.json
```

## Flujo de una Operacion CRUD

```
Navegador (jQuery AJAX)
  → GET/POST /ApiClient/ListarXxx
      → APIClientController: descifra IDs, llama HttpClient
          → GET/POST /v1/Xxx (Tareo.API)  [ver backend.md para endpoints]
              → Response ResponseDTO<T>
          → Cifra IDs en la respuesta con CipherService
          → return JsonOk(data)
  → Actualiza tabla DataTables / formulario en la vista
```

**REGLA:** Los controllers de vista (`TareoController`, etc.) **solo retornan Views**. Todo dato va por `APIClientController`.

## Patron Controllers de Vista

```csharp
[SessionCheck]
public class TareoController : BaseSesionController
{
    public IActionResult Index()
    {
        TempData["sesion"] = GetSesion<dynamic>(Constantes.VariablesSesion.CLIENTE);
        return View();
    }
    public IActionResult _NombreParcial() => PartialView();
}
```

## Patron APIClientController

```csharp
// 1. Recibir IDs cifrados
// 2. Descifrar antes de llamar a la API
// 3. Cifrar IDs en la respuesta
// 4. Retornar JsonOk / JsonError

var data = JsonSerializer.Deserialize<APIMessage<IEnumerable<XxxModel>>>(
    await response.Content.ReadAsStringAsync(),
    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
{
    data.Respuesta.ToList().ForEach(x => x.Key = cipherService.Encrypt(x.CodXxx.ToString()));
    SetSesion<dynamic>(Constantes.VariablesSesion.XXX, new { filtro1, filtro2 }); // guardar ultimo filtro
    return JsonOk(data.Respuesta);
}
else
    return JsonError(data.Header.Descripcion);
```

## ViewModels — Tipos

| Tipo | Uso | Propiedades clave |
|------|-----|-------------------|
| `XxxModel` | Listados/tablas | `Key` (ID cifrado) |
| `XxxViewModel` | Formularios crear/editar | `Key`, `KeyXxx` (FKs cifradas) |
| `XxxIndexViewModel` | Indices con columnas | `Key` |

- `Key`: ID cifrado — **nunca** enviar IDs numericos reales al navegador
- `KeyXxx` (ej: `KeyCotizacionCliente`): FK cifrada
- Prefijo `NW-` en Key: registro nuevo aun no guardado en BD

## Seguridad — Cifrado de IDs

```csharp
// Al retornar al navegador:
x.Key = cipherService.Encrypt(x.CodXxx.ToString());

// Al recibir del navegador:
model.CodXxx = int.Parse(cipherService.Decrypt(model.Key));

// Usuario autenticado:
GetCurrentUserLogin() // retorna login de sesion
```

## Autenticacion

- `[SessionCheck]` en **todos** los controllers excepto Login
- Sesion nula → redirige a `/login/login`
- Peticion AJAX → retorna `{ Success: false, Message: "Su sesion finalizo..." }`
- Sesion se guarda con `SetSesion<dynamic>(Constantes.VariablesSesion.XXX, objeto)`

## Rutas Configuradas en Startup.cs

```
{controller=login}/{action=login}/{id?}              → Inicio: Login
{controller=APIFileClient}/{action=Index}/{tipo}/{id} → Descarga archivos
```

## CSS — Convenciones

- Editar siempre el `.css` original **Y** su `.min.css` en paralelo (el bundler no se ejecuta automaticamente)
- `site.css` / `site.min.css`: estilos globales del layout (cargados en todas las paginas)
- `tareo.css` / `tareo.min.css`: estilos de la tabla de tareo y contexto de tareos
- `valorizacion.min.css`, `reporte-*.min.css`: estilos especificos de esos modulos

### Paleta de Colores de Cabeceras de Tabla

Todas las tablas del sistema usan `<thead class="thead-dark">` (Bootstrap). Para sobreescribir ese estilo se debe apuntar a `.thead-dark th` con `!important`.

| Elemento | Color | Archivo |
|----------|-------|---------|
| Todas las tablas (`.thead-dark th`) | `#003366` fondo, `#fff` texto | `site.css`, `site.min.css` |
| Tabla tareo (`.table-tareo .thead-dark th`) | `#003366` fondo, `#fff` texto | `tareo.css`, `tareo.min.css` |

```css
/* En site.css — aplica a todas las tablas del sistema */
.table .thead-dark th,
.thead-dark th {
    background-color: #003366 !important;
    color: #ffffff !important;
    border-color: #004080 !important;
}
```

> **IMPORTANTE:** Se requiere `!important` porque Bootstrap y DataTables Bootstrap5 CSS definen `.thead-dark th { background-color: #343a40 }` y se cargan en cascada con igual o mayor especificidad.

## JS — Convenciones

- Editar solo `.js` original, **nunca** `.min.js` (son generados)
- `constantes.js` → URLs base del APIClient
- `ajax.js` → wrapper de $.ajax con spinner y manejo de errores
- `wwwroot/js/service/` → funciones de llamada por entidad
- Para agregar JS a una nueva entidad: crear carpeta en `wwwroot/js/[entidad]/`

## Configuracion (appsettings.json)

```json
{
  "AppSettings": {
    "Api": { "Tareo": "http://localhost:36454" },  // HTTP (no HTTPS) — API no usa redirect SSL en dev
    "RutaArchivo": {
      "Cotizacion":  "D:\\FileServer\\Tareos\\Adjuntos",
      "Valorizacion": "D:\\FileServer\\Tareos\\Adjuntos",
      "Temporal":    "D:\\FileServer\\Tareos\\Temporal"
    }
  }
}
```

## Archivos Adjuntos

- Se guardan fisicamente en `RutaArchivos.COTIZACION` o `RutaArchivos.VALORIZACION`
- Nombre: `{codCliente}_{codUnidad}_{codFrente}_{numero}_{yyyyMMddHHmmss}.ext`
- URL enmascarada al browser: `{tipoRuta}/{codValorizacion}&{filename}`
- Descarga via `APIFileClientController/{tipo}/{id}` (tipo 1=Cotizacion, 2=Valorizacion)

## Lo que Esta Capa Necesita del Backend

> El frontend espera que cada endpoint de `Tareo.API` retorne `ResponseDTO<T>` con `Header.Codigo = "0"` en exito.
> Los endpoints base son `/v1/[NombreController]`.
> Para la lista completa de endpoints disponibles, ver `Agentes/backend.md`.

## Agregar Nueva Pantalla — Checklist

1. Crear controller de vista con `[SessionCheck]` heredando `BaseSesionController`
2. Crear metodos en `APIClientController` para cada operacion (con cifrado de IDs)
3. Crear ViewModels en `Models/[Entidad]/`
4. Crear vistas Razor en `Views/[Entidad]/`
5. Agregar JS en `wwwroot/js/[entidad]/`
6. Registrar el cambio en `Agentes/CAMBIOS.md`

---

## Dashboard de Inicio (Home/Index)

**Archivo:** `Views/Home/Index.cshtml`
**JS:** `wwwroot/js/home/dashboard.js` + `wwwroot/js/service/dashboard-service.js`

Muestra todas las cotizaciones activas con tarjetas, barras de progreso de presupuesto y acceso directo al tareo.

### Endpoint en APIClientController

```csharp
[HttpGet]
public async Task<IActionResult> ListarCotizacionDashboard()
// Llama: GET /v1/CotizacionCliente (sin filtros)
// Retorna: Key cifrada, razonSocial, frenteCliente,
//          montoTotal, montoUsado, montoFacturado, descripcion, codMoneda
```

### Accion IrATareo (HomeController)

```csharp
public async Task<IActionResult> IrATareo(string key)
// 1. Descifra key → CodCotizacionCliente
// 2. GET /v1/CotizacionCliente/{id}
// 3. SetSesion(CLIENTE, { codCliente })
// 4. SetSesion(FRENTE_CLIENTE, { codFrenteCliente, codUnidadCliente })
// 5. SetSesion(COTIZACION_CLIENTE, { codCotizacionCliente })
// 6. return Redirect("/Tareo/Index")
```

El bundle del dashboard esta registrado en `bundleconfig.json` como `home/dashboard.min.js`.

---

## Tour Guiado (Intro.js)

**Libreria:** Intro.js v7 — `wwwroot/lib/intro.js/intro.min.js` y `introjs.min.css`
**Cargado en:** `Views/Shared/_Layout.cshtml`
**Logica de tours:** `wwwroot/js/tour-guide.js`

### Tours Implementados

| Modulo | Funcion JS | Pasos |
|--------|-----------|-------|
| Tareo | `TourGuide.iniciarTareo()` | 6 pasos: cliente → frente → cotizacion → buscar → grilla → guardar |
| Cotizacion | `TourGuide.iniciarCotizacion()` | 4 pasos: nuevo → recurso → concepto → guardar |
| Valorizacion | `TourGuide.iniciarValorizacion()` | 5 pasos: nuevo → periodo → pre-registro → confirmar → adjunto |

### Comportamiento

- **Primera visita:** Tour se inicia automaticamente (flag guardado en `localStorage` como `tour_[modulo]_visto`)
- **Visitas siguientes:** Solo si el usuario hace clic en el boton "Guia" (icono `?`)
- El tour de Tareo espera 800ms antes de iniciarse (los selectores cargan via AJAX)

### Vistas con Tour

`Views/Tareo/Index.cshtml`, `Views/CotizacionCliente/Index.cshtml`, `Views/Valorizacion/Index.cshtml` — todas tienen atributos `data-intro` y `data-step` en los elementos clave, y el boton "Guia de uso".
