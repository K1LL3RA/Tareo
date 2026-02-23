# Agente Base de Datos — Tareo.DataAccess

> Referencias cruzadas:
> - Si necesitas saber que datos usa el backend para armar los SPs → lee `Agentes/backend.md`
> - Si necesitas saber que datos muestra el frontend → lee `Agentes/frontend.md`
> - Para arquitectura general y constantes → lee `Agentes/general.md`

## Rol
Capa de acceso a datos: repositorios, entidades de dominio y SQL Server. Toda interaccion con la BD se hace via **Stored Procedures** — nunca SQL inline.

## Estructura

```
Tareo.DataAccess/
├── Base/BaseRepository.cs            → Conexion, transacciones, ExecuteReader/NonQuery/Scalar
├── TareoRepository.cs
├── ValorizacionRepository.cs
├── CotizacionClienteRepository.cs
├── ClienteRepository.cs
├── RecursoRepository.cs
├── FrenteClienteRepository.cs
├── ContratoClienteRepository.cs
├── ConceptoRepository.cs
├── CargoRecursoRepository.cs
├── UnidadClienteRepository.cs
├── UsuarioRepository.cs / UsuarioMenuRepository.cs
├── TipoTareoRepository.cs / TipoCambioRepository.cs
├── ItemRepository.cs
├── CotizacionClienteRecursoRepository.cs
├── CotizacionClienteConceptoRepository.cs
├── TareoConceptoCotizacionRepository.cs
├── ValorizacionConceptoCotizacionRepository.cs
├── ValorizacionAdjuntoRepository.cs
└── Reporte/
    ├── ReporteTareoRepository.cs
    └── ReporteValorizacionRepository.cs

Tareo.DataAccess.Entities/
├── Base/AuditoriaBase.cs             → Herencia obligatoria para todas las entidades
├── [todas las entidades del dominio]
└── Vistas/
    ├── VReporteTareo.cs
    ├── VReporteValorizacionRecurso.cs
    └── VConceptoValorizacion.cs

BD/
├── 01_Cliente.bak  → Backup inicial
├── 02-Tareo.bak    → Backup completo
└── Tareos_usuarios.sql

Tareo.Infrastructure/Helper/
├── DataAccessHelper.cs   → Conversores seguros de IDataReader (manejan DBNull)
└── BusinessHelper.cs     → MapEntity<TSource, TDest>()
```

## BaseRepository — Patrones de Uso

```csharp
// --- LECTURA (sin transaccion) ---
using (var cnn = GetConnection())
using (var cmd = new SqlCommand("Sp_Sel_Entidad", cnn))
{
    cmd.Parameters.Add("param", SqlDbType.Int).Value = valor;
    using (IDataReader odr = ExecuteReader(cmd))
    {
        while (odr.Read())
            retval.Add(new Entidad {
                Campo = DataAccessHelper.ToInt32(odr["Campo"])
            });
    }
}

// --- ESCRITURA SIMPLE (accion I/U/D en un solo SP) ---
using (var cmd = new SqlCommand("Sp_Entidad", GetConnection()))
{
    cmd.Parameters.Add("accion", SqlDbType.Char).Value = Constantes.AccionDB.INSERT;
    // ...otros parametros...
    return DataAccessHelper.ToInt32(ExecuteScalar(cmd)); // retorna el ID insertado
}

// --- ESCRITURA CON TRANSACCION (operaciones atomicas multiples) ---
var txn = repo1.BeginTransaction();
try {
    repo1.Agregar(entity1);            // usa la transaccion interna
    repo2.BeginTransaction(txn);       // comparte la misma transaccion
    repo2.Agregar(entity2);
    repo1.Commit();
} catch {
    repo1.Rollback();
    throw;
}
```

## Stored Procedures — Convencion de Nombres

| Patron | Ejemplo | Uso |
|--------|---------|-----|
| `Sp_[Entidad]` | `Sp_Tareo` | Mantenimiento: INSERT/UPDATE/DELETE segun param `accion` |
| `Sp_Sel_[Entidad]` | `Sp_Sel_Tareo` | SELECT con filtros |
| `Sp_Sel_[Entidad]_X_Cod` | `Sp_Sel_Tareo_X_Cod` | SELECT por ID primario |
| `Sp_Upd_[Entidad]_[Desc]` | `Sp_Upd_Tareo_Valorizacion` | UPDATE especifico parcial |
| `Sp_Sel_[Entidad]_[Desc]` | `Sp_Sel_Valorizacion_Conceptos_Facturados` | SELECT con logica especial |

**Parametro `accion`:** Un solo SP de mantenimiento maneja I/U/D:
- `"I"` = INSERT (`Constantes.AccionDB.INSERT`)
- `"U"` = UPDATE (`Constantes.AccionDB.UPDATE`)
- `"D"` = DELETE (`Constantes.AccionDB.DELETE`)

## Stored Procedures Clave

| SP | Descripcion |
|----|-------------|
| `Sp_Tareo` | Mantenimiento tareos (I/U/D) |
| `Sp_Sel_Tareo` | Listar tareos por cotizacion/filtros |
| `Sp_Sel_Tareo_X_Cod` | Obtener tareo por ID |
| `Sp_Upd_Tareo_Valorizacion` | Asociar tareo a una valorizacion |
| `Sp_Valorizacion` | Mantenimiento valuaciones (I/U/D) |
| `Sp_Sel_Valorizacion` | Listar valuaciones con filtros |
| `Sp_Sel_Valorizacion_Conceptos_Facturados` | Conceptos facturados de una valorizacion |
| `Sp_CotizacionCliente` | Mantenimiento cotizaciones (I/U/D) |
| `Sp_Sel_CotizacionCliente` | Listar cotizaciones |
| `Sp_Recurso` | Mantenimiento recursos (I/U/D) |
| `Sp_Cliente` | Mantenimiento clientes (I/U/D) |
| `Sp_FrenteCliente` | Mantenimiento frentes (I/U/D) |

## Entidades de Dominio — Convenciones

```csharp
// Herencia obligatoria:
public class AuditoriaBase {
    public DateTime Fecha_Creacion { get; set; }
    public string Usuario_Creacion { get; set; }
    public DateTime? Fecha_Modificacion { get; set; }
    public string Usuario_Modificacion { get; set; }
}

// Nombres con underscore (snake_case):  Cod_Tareo, Cod_Cotizacion_Cliente
// IDs propios:   int  (ej: Cod_Tareo)
// IDs foraneos:  int  (ej: Cod_Cotizacion_Cliente)
// FKs opcionales: int? (ej: Cod_Valorizacion)
// Usuario en SPs: entity.Usuario_Creacion ?? entity.Usuario_Modificacion
```

## DataAccessHelper — Conversores Seguros (obligatorio usar)

```csharp
DataAccessHelper.ToInt32(odr["Campo"])       // int,      0 si null
DataAccessHelper.ToInt32Null(odr["Campo"])   // int?,     null si null
DataAccessHelper.ToDouble(odr["Campo"])      // double,   0 si null
DataAccessHelper.ToDoubleNull(odr["Campo"])  // double?,  null si null
DataAccessHelper.ToDateTime(odr["Campo"])    // DateTime, DateTime.MinValue si null
DataAccessHelper.ToDateTimeNull(odr["Campo"])// DateTime?,null si null
DataAccessHelper.ToBool(odr["Campo"])        // bool,     false si null
DataAccessHelper.ToBoolNull(odr["Campo"])    // bool?,    null si null
```

## Vistas de Reportes

| Entidad | SP / Vista | Descripcion |
|---------|-----------|-------------|
| `VReporteTareo` | Vista/SP de reporte | Tareos por periodo con detalle |
| `VReporteValorizacionRecurso` | Vista/SP de reporte | Valuacion por recurso |
| `VConceptoValorizacion` | `Sp_Sel_Valorizacion_Conceptos_Facturados` | Conceptos agrupados |

## Conexion a Base de Datos

- Provider: `IConnectionStringProvider` → `ConnectionStringProvider`
- Cadena: `AppSettings:CadenaConexion:Tareo` en `appsettings.json` del API
- BD: `Tareo` en SQL Server (instancia `LAPTOP-OCA-0487` en desarrollo)
- Sin ORM — solo `Microsoft.Data.SqlClient` puro
- `CommandType.StoredProcedure` por defecto en todos los comandos

## Cuando Usar Transacciones

Operaciones que tocan multiples tablas de forma atomica:
- Crear Valorizacion → actualizar Tareos asociados (`Cod_Valorizacion`)
- Crear CotizacionCliente → insertar Recursos + Conceptos
- Actualizar Cliente → sincronizar Unidades

## Agregar Nuevo Repositorio — Checklist

1. Crear entidad en `Tareo.DataAccess.Entities/NuevaEntidad.cs` (hereda `AuditoriaBase`)
2. Crear interfaz en `Tareo.DataAccess.Interfaces/INuevaEntidadRepository.cs`
3. Crear `NuevaEntidadRepository.cs` aqui (hereda `BaseRepository`)
4. Crear SPs en SQL Server: `Sp_NuevaEntidad`, `Sp_Sel_NuevaEntidad`, `Sp_Sel_NuevaEntidad_X_Cod`
5. Registrar en `Tareo.API/Startup.cs`:
   ```csharp
   services.AddScoped<INuevaEntidadRepository, NuevaEntidadRepository>();
   ```
6. Registrar el cambio en `Agentes/CAMBIOS.md`

## Lo que el Backend Necesita de Esta Capa

> El backend (`Tareo.Business`) llama a los repositorios via interfaces.
> Cada interfaz en `Tareo.DataAccess.Interfaces/` define que metodos debe implementar cada repo.
> El backend espera recibir entidades tipadas, no DataTables ni DataReaders.
> Para ver que metodos expone cada interface, leer los archivos en `Tareo.DataAccess.Interfaces/`.
> Para detalles del Business, ver `Agentes/backend.md`.
