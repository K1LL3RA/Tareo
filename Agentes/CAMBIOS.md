# Registro de Cambios — Agentes Tareo

> Este archivo debe actualizarse cada vez que se realice un cambio significativo en cualquier capa.
> Formato: `[FECHA] [AGENTE] Descripcion del cambio`
> Agentes: BACKEND | FRONTEND | BD | GENERAL

---

## Como Registrar un Cambio

Cuando modifiques codigo en cualquier capa, agrega una entrada aqui siguiendo este formato:

```
## [YYYY-MM-DD]
### [AGENTE AFECTADO]
- **Que cambie:** descripcion breve
- **Archivo(s):** ruta del archivo modificado
- **Impacto en otros agentes:** si el cambio afecta a otra capa, indicar que debe revisar
```

---

## Historial

### [2026-02-22] — Sesion 3: Estilo visual cabeceras de tabla

#### FRONTEND
- **Que cambie:** Color de fondo de cabeceras en todas las tablas
- **Archivo(s):** `wwwroot/css/site.css`, `wwwroot/css/site.min.css`, `wwwroot/css/tareo.css`, `wwwroot/css/tareo.min.css`
- **Selector:** `.thead-dark th` y `.table .thead-dark th` (todas las vistas usan `<thead class="thead-dark">`)
- **Valor:** `background-color: #003366 !important; color: #ffffff !important; border-color: #004080 !important`
- **Nota:** Se requiere `!important` porque Bootstrap y DataTables Bootstrap5 CSS tienen reglas `.thead-dark th` con igual o mayor especificidad cargadas antes.
- **Impacto en otros agentes:** Ninguno — solo visual

---

### [2026-02-22] — Sesion 2: Correccion errores de ejecucion

#### BACKEND
- **Que cambie:** Comentar `app.UseHttpsRedirection()` en `Startup.cs` del API
- **Archivo(s):** `Tareo.API/Startup.cs` (linea 111)
- **Por que:** Al correr con `dotnet run` (sin IIS Express), el API hacia redirect 307 de HTTP→HTTPS. El `HttpClient` del Web seguia el redirect, fallaba por certificado SSL no confiado, y todas las llamadas a modulos retornaban error generico.
- **Impacto en otros agentes:** FRONTEND — las llamadas AJAX al API ahora funcionan correctamente sin SSL.

#### BACKEND
- **Que cambie:** Actualizar `applicationUrl` en `launchSettings.json` del API de `https://localhost:5001;http://localhost:5000` a `http://localhost:36454`
- **Archivo(s):** `Tareo.API/Properties/launchSettings.json`
- **Por que:** El Web espera al API en puerto 36454 (configurado en `appsettings.json`). Al usar `dotnet run` sin perfil IIS Express, el API levantaba en puertos 5001/5000.
- **Impacto en otros agentes:** FRONTEND — `Constantes.UrlServicios.API_TAREO` ahora apunta al puerto correcto.

#### FRONTEND
- **Que cambie:** Actualizar `applicationUrl` en `launchSettings.json` del Web de `https://localhost:5001;http://localhost:5000` a `http://localhost:29449`
- **Archivo(s):** `Tareo.Web/Properties/launchSettings.json`
- **Por que:** Puerto estandar para desarrollo local sin IIS Express, consistente con el puerto historico de la app.

#### BD
- **Que cambie:** Restaurar base de datos `Cliente` desde el backup `BD/01_Cliente.bak`
- **Archivo(s):** `BD/01_Cliente.bak` → SQL Server `KAORI`, base de datos `Cliente`
- **Por que:** El sistema usa DOS bases de datos: `Cliente` (datos de clientes, contratos, frentes) y `Tareo` (tareos, valorizaciones, usuarios). Los stored procedures en `Tareo` referencian tablas en `Cliente` con nombres de 3 partes (ej: `[Cliente].[dbo].[Cliente]`). La BD `Cliente` no estaba restaurada, lo que causaba "Invalid object name 'Cliente.dbo.Cliente'" en todos los modulos.
- **Impacto en otros agentes:** BACKEND — todos los endpoints de modulos ahora funcionan. FRONTEND — ya no aparece el error "Ocurrio un error inesperado".

---

### [2026-02-22] — Sesion 1: Migracion a .NET 8 y correcciones SSL
#### GENERAL
- **Que cambie:** Creacion inicial de la carpeta `Agentes/` con contexto completo de los 3 agentes
- **Archivos:** `Agentes/general.md`, `Agentes/backend.md`, `Agentes/frontend.md`, `Agentes/base-de-datos.md`
- **Impacto:** Ninguno — solo documentacion

#### GENERAL
- **Que cambie:** Migracion de todos los `.csproj` de `net5.0` a `net8.0-windows`, actualizacion de paquetes NuGet
- **Archivos:** Los 10 archivos `.csproj` del proyecto
- **Impacto:** TODOS — el proyecto ahora compila y ejecuta con .NET 8

#### BD
- **Que cambie:** Agregar `TrustServerCertificate=True` a la cadena de conexion
- **Archivo(s):** `Tareo.API/appsettings.json`
- **Por que:** `Microsoft.Data.SqlClient` 5.x exige SSL encriptado por defecto. El servidor local no tiene cert SSL de confianza.

#### FRONTEND
- **Que cambie:** Cambiar URL del API de HTTPS a HTTP
- **Archivo(s):** `Tareo.Web/appsettings.json`
- **Valor:** `"Tareo": "http://localhost:36454"`
- **Por que:** Evitar error de certificado SSL no confiado en llamadas Web→API.

---

## Guia Rapida de Impacto Cruzado

Usa esta tabla para saber a que agente afecta tu cambio:

| Si cambias... | Debes avisar a... | Que revisar |
|--------------|-------------------|-------------|
| Un SP en SQL Server | BACKEND | El Repository que lo llama y sus parametros |
| Una entidad en `DataAccess.Entities` | BACKEND | El DTO equivalente en `Business.Entities` |
| Un DTO en `Business.Entities` | FRONTEND | El ViewModel equivalente en `Web/Models/` |
| Un endpoint en `Tareo.API` | FRONTEND | El metodo en `APIClientController` que lo consume |
| Un ViewModel en `Web/Models` | FRONTEND | El JS que serializa/deserializa el modelo |
| La cadena de conexion | BD | `appsettings.json` del API |
| Una ruta de archivo | FRONTEND + BD | `appsettings.json` del Web y del API |
| `Constantes.cs` | TODOS | Cualquier capa que use la constante cambiada |
