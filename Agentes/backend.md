# Agente Backend — Tareo.API

> Referencias cruzadas:
> - Si necesitas saber que datos espera el frontend → lee `Agentes/frontend.md`
> - Si necesitas saber que SPs o entidades existen en la BD → lee `Agentes/base-de-datos.md`
> - Para arquitectura general y constantes → lee `Agentes/general.md`

## Rol
Expone los endpoints REST consumidos por `Tareo.Web`. No tiene acceso directo a la BD: delega siempre en la capa Business → Repository.

## Estructura del Proyecto

```
Tareo.API/
├── Controllers/
│   ├── TareoController.cs
│   ├── ValorizacionController.cs
│   ├── CotizacionClienteController.cs
│   ├── ClienteController.cs
│   ├── RecursoController.cs
│   ├── FrenteClienteController.cs
│   ├── ConceptoController.cs
│   ├── ContratoClienteController.cs
│   ├── CargoRecursoController.cs
│   ├── UnidadClienteController.cs
│   ├── UsuarioController.cs
│   ├── UsuarioMenuController.cs
│   ├── TipoTareoController.cs
│   ├── CotizacionClienteConceptoController.cs
│   ├── CotizacionClienteRecursoController.cs
│   ├── TareoConceptoCotizacionController.cs
│   ├── ValorizacionAdjuntoController.cs
│   ├── ItemController.cs
│   └── Util/             → Controllers para generar Excel
├── Startup.cs            → DI completo, Swagger, cultura dd/MM/yyyy
├── appsettings.json      → Cadena de conexion + ruta temporal de archivos
└── appsettings.Development.json
```

## Convenciones de Controllers

- Ruta base: `[Route("v1/[controller]")]`
- Hereda de `ControllerBase` (sin vistas)
- Inyectar solo la interfaz Business: `ITareoBusiness`, `IValorizacionBusiness`, etc.
- **Siempre** retornar `ResponseDTO<T>` — nunca objetos planos
- Metodos estandar:

```csharp
[HttpGet]         ListarPor([FromQuery] XxxConsultaDTO request)
[HttpGet("{id}")] ObtenerPorId(int id)
[HttpPost]        Agregar(XxxRegistroDTO request)
[HttpPut]         Actualizar(XxxRegistroDTO request)
[HttpDelete]      Eliminar(XxxRegistroDTO request)
```

## Endpoints por Controller

| Controller | Metodos | Notas |
|-----------|---------|-------|
| `TareoController` | GET (filtros), POST (batch) | POST recibe `IEnumerable<TareoDTO>` |
| `ValorizacionController` | CRUD + POST `/PreRegistro` + GET `/ConceptosFacturados/{id}` | PreRegistro calcula totales sin guardar |
| `CotizacionClienteController` | CRUD completo | |
| `ClienteController` | CRUD | |
| `RecursoController` | CRUD | |
| `FrenteClienteController` | CRUD | |
| `ConceptoController` | CRUD | |
| `UsuarioController` | GET + Login | Autenticacion de sesion |

## Cadena de Llamadas

```
Controller → IBusiness (Tareo.Business) → IRepository (Tareo.DataAccess) → SQL Server
```

> El Repository llama Stored Procedures. Ver convenciones de SPs en `Agentes/base-de-datos.md`.

## Agregar Nuevo Endpoint — Checklist

1. Crear/editar Business en `Tareo.Business/` + interfaz en `Tareo.Business.Interfaces/`
2. Crear/editar Repository en `Tareo.DataAccess/` + interfaz en `Tareo.DataAccess.Interfaces/`
3. Crear SP en SQL Server (ver convencion en `Agentes/base-de-datos.md`)
4. Registrar en `Startup.cs`:
   ```csharp
   services.AddScoped<IXxxBusiness, XxxBusiness>();
   services.AddScoped<IXxxRepository, XxxRepository>();
   ```
5. Crear el Controller aqui con `[Route("v1/[controller]")]`
6. Registrar el cambio en `Agentes/CAMBIOS.md`

## Registro de Dependencias (Startup.cs)

```csharp
// Todos con AddScoped:
services.AddScoped<IXxxBusiness, XxxBusiness>();
services.AddScoped<IXxxRepository, XxxRepository>();

// Unico Singleton:
services.AddSingleton<IConnectionStringProvider, ConnectionStringProvider>();
```

## Configuracion (appsettings.json)

```json
{
  "AppSettings": {
    "CadenaConexion": {
      "Tareo": "Server=LAPTOP-OCA-0487;Database=Tareo;Trusted_Connection=True;"
    },
    "RutaArchivo": {
      "Temporal": "C:\\Temp\\Tareos"
    }
  }
}
```

## Swagger
Disponible en desarrollo en `/swagger` — "API del Sistema de Tareos v1".

## Lo que el Frontend Espera de Esta Capa

> El frontend (`APIClientController`) recibe `APIMessage<T>` que es identico a `ResponseDTO<T>`.
> Siempre verifica `Header.Codigo == "0"` para saber si hubo exito.
> Los IDs en la respuesta son encriptados por el Web antes de llegar al navegador.
> Para detalles del consumo, ver `Agentes/frontend.md`.

## Notas
- Sin autenticacion JWT — la sesion vive en `Tareo.Web`
- Excel: generados en `Util/` y devueltos como `FileResult`
- CORS deshabilitado por defecto (comentado en Startup.cs)
- Formato fechas `dd/MM/yyyy` configurado globalmente en `Configure()`
