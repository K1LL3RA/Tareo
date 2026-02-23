# Tareo — Arquitectura General

> Leido por todos los agentes. Contiene el contexto compartido del sistema.

## Descripcion del Sistema
Sistema de gestion de proyectos de construccion y facturacion. Registra tareos (hojas de trabajo diarias), genera valuaciones (facturas mensuales) y gestiona cotizaciones por obra.

## Arquitectura en Capas

```
Tareos.sln
├── Tareo.API               → REST API  ← ver Agentes/backend.md
├── Tareo.Web               → Frontend MVC  ← ver Agentes/frontend.md
├── Tareo.Business          → Logica de negocio
├── Tareo.Business.Entities → DTOs (objetos de transferencia)
├── Tareo.Business.Interfaces
├── Tareo.DataAccess        → Repositorios con Stored Procedures  ← ver Agentes/base-de-datos.md
├── Tareo.DataAccess.Entities → Entidades de dominio
├── Tareo.DataAccess.Interfaces
├── Tareo.Infrastructure    → Config, cifrado, constantes, helpers
├── Tareo.Infrastructure.Interfaces
└── BD/                     → Backups y scripts SQL
```

## Flujo Completo de una Peticion

```
Navegador (JS/jQuery)
  → AJAX → Tareo.Web / APIClientController   [ver frontend.md]
      → HttpClient → Tareo.API / Controller  [ver backend.md]
          → IBusiness → IRepository          [ver base-de-datos.md]
              → SQL Server (Stored Procedures)
```

## Jerarquia del Dominio

```
Cliente
└── UnidadCliente
    └── FrenteCliente (obra/sitio)
        ├── ContratoCliente
        └── CotizacionCliente
            ├── CotizacionClienteRecurso
            ├── CotizacionClienteConcepto
            └── Tareo (registros diarios)
                ├── TareoConceptoCotizacion
                └── Valorizacion (factura mensual)
                    └── ValorizacionAdjunto
```

## Entidades Clave

| Entidad | Descripcion |
|---------|-------------|
| `Tareo` | Registro diario de trabajo de un recurso en un frente |
| `Valorizacion` | Facturacion mensual generada desde tareos |
| `CotizacionCliente` | Presupuesto del proyecto |
| `Recurso` | Persona o equipo que trabaja |
| `FrenteCliente` | Obra o sitio de trabajo |
| `Concepto` | Tipo de cargo de facturacion (T, NTR, FI) |

## Constantes Importantes (Tareo.Infrastructure/Constantes.cs)

```csharp
// Tipo de Concepto
TipoConcepto.TAREO_AUTOMATICO = "T"
TipoConcepto.TAREO_MANUAL     = "NTR"
TipoConcepto.VALORIZACION     = "FI"

// Moneda
Moneda.SOLES   = "PEN"
Moneda.DOLARES = "USD"

// Tipo de Precio de Recurso
TipoPrecio.DIARIO   = 1
TipoPrecio.MENSUAL  = 2
TipoPrecio.UNITARIO = 3

// Accion BD
AccionDB.INSERT = "I"
AccionDB.UPDATE = "U"
AccionDB.DELETE = "D"

// Variables de Sesion (solo Web)
VariablesSesion.USUARIO, MENU, CLIENTE, FRENTE_CLIENTE, COTIZACION_CLIENTE, TAREO, VALORIZACION...
```

## Patron de Respuesta API

Todas las respuestas usan `ResponseDTO<T>` (en API) = `APIMessage<T>` (en Web):
```csharp
{
  Header: { Codigo: "0", Descripcion: "La accion se ejecuto correctamente." },
  Respuesta: T  // dato tipado
}
```
- `Codigo "0"` = exito
- `Codigo != "0"` = error o inconsistencia

## Patron DTO

- `XxxDTO`          → DTO estandar para mostrar datos
- `XxxConsultaDTO`  → Filtros de busqueda / query params
- `XxxRegistroDTO`  → Datos de formulario para crear/editar

Mapeo automatico via: `BusinessHelper.MapEntity<TSource, TDest>(source)`

## Convenciones de Fecha
- Formato global: `dd/MM/yyyy`
- Configurado en `Startup.cs` de API y Web

## Seguridad
- Autenticacion por sesion ASP.NET Core
- Cifrado de IDs via `CipherService` (DPAPI, clave: `"OcaGlobalTareos20210902."`)
- Atributo `[SessionCheck]` en controladores Web
- La API no tiene JWT — la seguridad esta en la sesion del Web
