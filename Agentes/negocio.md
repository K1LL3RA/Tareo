# Agente Negocio — Tareo.Business

> Referencias cruzadas:
> - Para ver los DTOs que recibe y retorna → lee `Agentes/backend.md`
> - Para ver cómo el repositorio ejecuta los SPs → lee `Agentes/base-de-datos.md`
> - Para constantes de tipos (TipoPrecio, TipoConcepto, AccionDB) → lee `Agentes/infraestructura.md`
> - Para arquitectura general → lee `Agentes/general.md`

## Rol
Capa intermedia entre Controllers y Repositories. **No es un pass-through**: aquí vive toda la lógica de cálculo, validación y orquestación transaccional del sistema.

## Estructura

```
Tareo.Business/
├── ValorizacionBusiness.cs          → Cálculo de facturación mensual (26 KB — el más complejo)
├── TareoBusiness.cs                 → Procesamiento batch de tareos diarios
├── CotizacionClienteBusiness.cs     → Gestión de presupuestos con recursos y conceptos
├── TareoConceptoCotizacionBusiness.cs → Conceptos manuales por día de tareo
├── ContratoCLienteBusiness.cs       → Contratos con cargos de recursos
├── ClienteBusiness.cs               → Clientes con unidades de negocio
├── RecursoBusiness.cs               → CRUD recursos
├── ConceptoBusiness.cs              → CRUD conceptos
├── FrenteClienteBusiness.cs         → CRUD frentes de trabajo
├── UsuarioBusiness.cs               → Autenticación (contraseña en Base64)
└── UsuarioMenuBusiness.cs           → Menú por usuario

Tareo.Business.Entities/
├── AuditoriaBaseDTO.cs              → FechaCreacion, UsuarioCreacion, FechaModificacion, UsuarioModificacion
├── ResponseDTO.cs                   → { Header: HeaderDTO, Respuesta: T }
└── [XxxDTO / XxxConsultaDTO / XxxRegistroDTO por entidad]
```

---

## Reglas de Cálculo — Valorización

### Fórmula de Monto por Tareo

```
diasMes = 30  (28 si el período es febrero)

Si tareo.Facturable == true:
    MontoTareo = Precio / (TipoPrecio == DIARIO || UNITARIO ? 1 : diasMes)
    diasFacturables++

Si tareo.Facturable == false:
    MontoTareo = 0  (el día existe pero no se factura)
```

- `TipoPrecio.DIARIO (1)` → se cobra el precio completo por día
- `TipoPrecio.MENSUAL (2)` → se prorratea: Precio / 30 (o 28 en febrero)
- `TipoPrecio.UNITARIO (3)` → se cobra el precio completo por unidad

### Fórmula de Concepto Manual por Tareo

Conceptos que el coordinador agrega manualmente a un día/recurso específico:

```
MontoConcepto = Cantidad * Precio / (TipoPrecio == DIARIO || UNITARIO ? 1 : diasMes)
```

### Fórmula de Concepto Automático por Tareo

Conceptos de tipo `T` definidos en la cotización, que se aplican automáticamente a cada tareo:

```
Filtro: Cod_Tipo_Concepto == "T" AND Cod_Tipo_Recurso == recurso.Cod_Tipo_Recurso
Cantidad = 1 (siempre fijo)
MontoConcepto = Precio / (TipoPrecio == DIARIO || UNITARIO ? 1 : diasMes)
```

### Fórmula de Utilidad

```
montoBase = Sum(MontoTareo + MontoConceptoTareo + MontoConceptoManual)  ← solo tareos, no conceptos de valorización
Utilidad = montoBase * 0.155  → 15.5% fijo
```

### Monto Total de la Valorización

```
MontoTotal = Sum por recurso(MontoTareo + MontoConceptoTareo + MontoConceptoManual)
           + Sum(Concepto de Valorización: Cantidad * Precio)
```

> Los conceptos de valorización son adicionales (ej: movilización, herramientas) y no entran en el cálculo de utilidad.

---

## Método ObtenerValorizacionPorRecurso (ValorizacionBusiness.cs)

Este método privado es el núcleo del cálculo. Se llama una vez por cada recurso distinto:

```
Entrada:
  recurso:          CotizacionClienteRecurso  (precio y tipo de precio)
  tareosUsuario:    TareoDTO[]                (tareos enviados desde el frontend)
  tareosLocal:      Tareo[]                   (tareos en BD, para validación)
  conceptosManuales: por recurso/día
  conceptos:        conceptos de la cotización
  codMoneda:        "PEN" o "USD"

Proceso:
  Para cada tareo del recurso:
    1. Incrementar diasValorizados
    2. Si Facturable → calcular MontoTareo y aumentar diasFacturables
    3. Calcular conceptos manuales del día
    4. Calcular conceptos automáticos del día

Salida: ValorizacionRecursoDTO {
    MontoTareo, MontoConceptoTareo, MontoConceptoManual,
    DiasFacturables, DiasValorizados,
    Lista de conceptos para persistencia
}
```

---

## Validaciones Críticas

### En ValorizacionBusiness.Agregar()
| Condición | Error |
|-----------|-------|
| Tareo enviado sin ID | Rechaza — inconsistencia |
| Tareo ya tiene valorización asignada | Rechaza — no se puede revalorizar |
| Tareo enviado no existe en BD | Rechaza — inconsistencia |
| `(cotizacion.Monto_Total - cotizacion.Monto_Usado) < request.MontoTotal` | Rechaza — saldo insuficiente |

### En TareoBusiness.Agregar()
| Condición | Error |
|-----------|-------|
| Mismo recurso + misma fecha ya existe y está valorizado | Rechaza — no se puede editar |
| CodTareo = 0 en actualización | Rechaza |

### En TareoConceptoCotizacionBusiness.Agregar()
| Condición | Error |
|-----------|-------|
| El tareo no existe en BD | Rechaza |
| El tareo ya está valorizado | Rechaza |
| El concepto no pertenece a la cotización | Rechaza |

---

## Procesamiento Batch de Tareos (TareoBusiness)

El frontend envía toda la grilla de tareos en un solo POST (`IEnumerable<TareoDTO>`).

```
Para cada tareo en el batch:
    Si CodTareo == 0                      → Crear nuevo
    Si CodTareo > 0 && TipoTareo != null  → Actualizar
    Si CodTareo > 0 && TipoTareo == null  → Eliminar

Todo en una sola transacción → rollback si falla cualquier operación.
```

### Construcción del Grid (TareoBusiness.ListarPor)

Al listar tareos para mostrar la grilla:
1. Parsea fechas con formato `dd/MM/yyyy` (CultureInfo.InvariantCulture)
2. Por cada recurso de la cotización: obtiene tareos en el rango de fechas
3. Rellena todas las fechas del rango (incluso días sin tareo) — para que la grilla muestre celdas vacías
4. Suma cantidades de conceptos por día

---

## Gestión de Cotizaciones (CotizacionClienteBusiness)

### Agregar
1. Crea encabezado de cotización
2. Registra recursos en batch (con precio cotizado, puede diferir del precio base)
3. Registra conceptos en batch

### Actualizar (con baja lógica)
```
Para cada recurso/concepto en el request:
    Si no existe en BD     → Agregar
    Si existe y Vigente    → Actualizar
    Si existe y !Vigente   → Eliminar (baja lógica)
```
Los datos históricos de tareos y valorizaciones no se afectan al bajar un recurso.

### Enriquecimiento en ListarPor
```csharp
data.Contrato = x.FrenteCliente.Cod_Contrato_Cliente + " - " + x.FrenteCliente.ContratoCliente.Descripcion;
```

---

## PreAgregar — Vista Previa de Valorización

`ValorizacionBusiness.PreAgregar()` ejecuta el mismo cálculo que `Agregar()` pero **sin persistir nada en BD**.

Flujo:
1. Carga cotización, tareos, conceptos, tipos de cambio
2. Llama a `ObtenerValorizacionPorRecurso()` por cada recurso
3. Calcula Utilidad
4. Valida saldo de contrato
5. **Retorna** `ValorizacionPreregistroDTO` con todos los totales calculados

El frontend muestra este preview antes de que el usuario confirme la valorización.

---

## Conceptos de Valorización vs Conceptos de Tareo

| Tipo | Origen | Afecta utilidad | Fórmula |
|------|--------|-----------------|---------|
| Concepto automático de tareo (tipo `T`) | Cotización, aplicado por tipo de recurso | ✅ Sí | Precio / diasMes |
| Concepto manual de tareo (tipo `NTR`) | Coordinador los agrega manualmente por día | ✅ Sí | Cantidad * Precio / diasMes |
| Concepto de valorización (tipo `FI`) | Se agregan al crear la valorización (ej: movilización) | ❌ No | Cantidad * Precio (sin prorratear) |

---

## Autenticación (UsuarioBusiness)

```csharp
ObtenerUsuarioLogin(usuario, contrasena):
    // La contraseña llega en Base64 desde el frontend
    // El SP valida usuario + contraseña convertida
```

---

## Patrón Transaccional Estándar

Toda operación que toca más de una tabla usa este patrón:

```csharp
var txn = repository1.BeginTransaction();
try {
    repository1.Operacion1(entity1);        // usa transacción interna
    repository2.BeginTransaction(txn);      // comparte la misma transacción
    repository2.Operacion2(entity2);
    repository1.Commit();
    response.Header = HeaderOk();
}
catch (Exception ex) {
    repository1.Rollback();
    response.Header = HeaderError(ex);
}
```

---

## Agregar Nueva Lógica de Negocio — Checklist

1. Crear/editar `XxxBusiness.cs` en `Tareo.Business/`
2. Crear/editar interfaz `IXxxBusiness` en `Tareo.Business.Interfaces/`
3. Registrar en `Tareo.API/Startup.cs`:
   ```csharp
   services.AddScoped<IXxxBusiness, XxxBusiness>();
   ```
4. Si el cálculo es complejo: documentar la fórmula en este archivo bajo una nueva sección
5. Registrar el cambio en `Agentes/CAMBIOS.md`
