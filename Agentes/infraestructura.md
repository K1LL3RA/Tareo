# Agente Infraestructura — Tareo.Infrastructure

> Referencias cruzadas:
> - Para cómo se usa el cifrado en el frontend → `Agentes/seguridad.md`
> - Para cómo se usa DataAccessHelper en repositorios → `Agentes/base-de-datos.md`
> - Para arquitectura general → `Agentes/general.md`

## Rol
Capa transversal: constantes, cifrado, configuración, helpers y proveedores. No tiene lógica de negocio ni acceso a BD — solo utilidades compartidas por todas las capas.

## Estructura

```
Tareo.Infrastructure/
├── Constantes.cs                    → Todas las constantes del sistema
├── AppSettings.cs                   → Lectura de appsettings.json
├── Service/
│   └── CipherService.cs             → Cifrado/descifrado con DPAPI
├── Provider/
│   └── ConnectionStringProvider.cs  → Cadena de conexión
├── Helper/
│   ├── DataAccessHelper.cs          → Conversores seguros desde IDataReader
│   └── BusinessHelper.cs            → MapEntity y GetValueEntity
└── Enum/
    ├── HeaderEnum.cs                → Estados de respuesta API
    └── TipoItemEnum.cs              → Tipos de items del sistema

Tareo.Infrastructure.Interfaces/
├── Service/ICipherService.cs
└── Provider/IConnectionStringProvider.cs
```

---

## Constantes.cs — Catálogo Completo

Todas las constantes del sistema están en `Tareo.Infrastructure/Constantes.cs`.

### UrlServicios
```csharp
API_TAREO  →  AppSettings.GetValue("Api:Tareo")   // URL base de la API (ej: http://localhost:36454)
```

### RutaArchivos
```csharp
COTIZACION   →  AppSettings.GetValue("RutaArchivo:Cotizacion")
VALORIZACION →  AppSettings.GetValue("RutaArchivo:Valorizacion")
TEMPORAL     →  AppSettings.GetValue("RutaArchivo:Temporal")
```

### TipoRutaArchivo
```csharp
COTIZACION   = 1
VALORIZACION = 2
```

### Mensajes
```csharp
EXISTEN_INCONSISTENCIAS = "Se encontraron inconsistencias."
ACCION_OK               = "La acción se ejecutó correctamente."
```

### VariablesSesion
```csharp
USUARIO_LOGIN       = "usuario_login"       // clave de control de sesión
USUARIO             = "usuario"
MENU                = "menu"
CLIENTE             = "cliente"
CONTRATO_CLIENTE    = "contrato_cliente"
RECURSO             = "recurso"
CARGO_RECURSO       = "cargo_recurso"
FRENTE_CLIENTE      = "frente_cliente"
COTIZACION_CLIENTE  = "cotizacion_cliente"
TAREO               = "tareo"
VALORIZACION        = "valorizacion"
CONCEPTO            = "concepto"
```

### VariablesTempData
```csharp
MENSAJE = "mensaje"
```

### AccionDB
```csharp
INSERT = "I"
UPDATE = "U"
DELETE = "D"
```

### Moneda
```csharp
SOLES   = "PEN"
DOLARES = "USD"
```

### TipoPrecio
```csharp
DIARIO   = 1    // se factura por día
MENSUAL  = 2    // se prorratea en 30 días (o 28 en febrero)
UNITARIO = 3    // se factura por unidad de trabajo
```

### TipoConcepto
```csharp
TAREO_AUTOMATICO = "T"    // se aplica automáticamente según tipo de recurso
TAREO_MANUAL     = "NTR"  // cargo manual por día, no viene de tareo
VALORIZACION     = "FI"   // facturación interna / concepto de valorización
```

---

## CipherService

**Archivo:** `Tareo.Infrastructure/Service/CipherService.cs`
**Interfaz:** `ICipherService`
**Algoritmo:** ASP.NET Core Data Protection (DPAPI)
**Clave:** `"OcaGlobalTareos20210902."`

```csharp
string Encrypt(string text)   // cifra texto plano → cadena encriptada
string Decrypt(string text)   // descifra cadena encriptada → texto plano
```

**Registro en DI:** Se registra como Scoped en `Tareo.Web/Startup.cs`.
**Uso:** Solo en la capa Web (`APIClientController`). La API nunca cifra — recibe y retorna IDs numéricos.

---

## ConnectionStringProvider

**Archivo:** `Tareo.Infrastructure/Provider/ConnectionStringProvider.cs`
**Interfaz:** `IConnectionStringProvider`

```csharp
string GetConnectionString()
// Lee: AppSettings.GetValue("CadenaConexion:Tareo")
// Retorna la cadena de conexión a SQL Server
```

**Registro en DI:** `services.AddSingleton<IConnectionStringProvider, ConnectionStringProvider>()` — único Singleton del sistema.

---

## AppSettings.cs

Clase interna que lee `appsettings.json` usando `ConfigurationBuilder`.

```csharp
static string GetValue(string key)
// 1. Crea ConfigurationBuilder con directorio base actual
// 2. Carga appsettings.json
// 3. Agrega variables de entorno (override si existen)
// 4. Retorna valor de "AppSettings:{key}"
```

**Claves disponibles:**
```
Api:Tareo
RutaArchivo:Cotizacion
RutaArchivo:Valorizacion
RutaArchivo:Temporal
CadenaConexion:Tareo
```

---

## DataAccessHelper — Conversores Seguros

**Archivo:** `Tareo.Infrastructure/Helper/DataAccessHelper.cs`

**Uso obligatorio al leer de IDataReader** — manejan `DBNull`, `null`, y strings `"null"`.

```csharp
DataAccessHelper.ToInt32(odr["Campo"])        // → int,       0 si null
DataAccessHelper.ToInt32Null(odr["Campo"])    // → int?,      null si null
DataAccessHelper.ToDouble(odr["Campo"])       // → double,    0 si null
DataAccessHelper.ToDoubleNull(odr["Campo"])   // → double?,   null si null
DataAccessHelper.ToDateTime(odr["Campo"])     // → DateTime,  MinValue si null
DataAccessHelper.ToDateTimeNull(odr["Campo"]) // → DateTime?, null si null
DataAccessHelper.ToBool(odr["Campo"])         // → bool,      false si null
DataAccessHelper.ToBoolNull(odr["Campo"])     // → bool?,     null si null
```

**Regla:** Nunca usar cast directo `(int)odr["Campo"]` — explota con DBNull. Usar siempre `DataAccessHelper.ToXxx()`.

---

## BusinessHelper

**Archivo:** `Tareo.Infrastructure/Helper/BusinessHelper.cs`

### MapEntity\<TSource, TDest\>(source)

Mapeo automático de propiedades entre tipos. Solo mapea propiedades cuyos tipos están en el namespace `System` (primitivos: int, string, double, DateTime, bool, etc.).

```csharp
var dto = BusinessHelper.MapEntity<TareoEntity, TareoDTO>(entidad);
```

**Limitaciones:**
- No mapea propiedades de tipos complejos (otras clases del dominio)
- Mapea por nombre coincidente (case-sensitive)
- No mapea colecciones

### GetValueEntity(string fieldName, object entity)

Búsqueda de propiedad por nombre, incluyendo propiedades anidadas (recursiva):

```csharp
var valor = BusinessHelper.GetValueEntity("Cod_Tareo", entidadCompleja);
// Busca en propiedades directas (case-insensitive, ignora guiones bajos)
// Si no encuentra, busca en propiedades de tipo complejo recursivamente
```

---

## Enumerados

### HeaderEnum
```csharp
Correcto      = 0  // operación exitosa
Incorrecto    = 1  // error en operación
Inconsistencia = 2 // datos inconsistentes
```

Uso en Web: `data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString())` → compara contra `"0"`.

### TipoItemEnum

**IMPORTANTE: El orden no debe cambiar — es consumido por JavaScript.**

```csharp
Cliente          = 0
CentroCosto      = 1
Moneda           = 2
TipoRecurso      = 3
TipoPrecio       = 4
UnidadCliente    = 5
ContratoCliente  = 6
CargoRecurso     = 7
FrenteCliente    = 8
Concepto         = 9
TipoConcepto     = 10
CotizacionCliente = 11
```

El `ItemController` de la API sirve listas de selección usando este enum. El JS envía el índice numérico como `tipo`.

---

## Agregar una Nueva Constante — Checklist

1. Agregar la constante en la sección correspondiente de `Constantes.cs` (o crear nueva sección si aplica)
2. Si es una variable de sesión nueva: documentarla en `Agentes/seguridad.md`
3. Si cambia el orden de `TipoItemEnum`: revisar el JS que lo consume
4. Registrar el cambio en `Agentes/CAMBIOS.md`
