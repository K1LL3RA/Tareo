# Manual de Flujo — Sistema Tareos OCA

> Guia completa de uso del sistema: desde la configuracion inicial hasta la generacion de una valorizacion.

---

## Indice

1. [Arrancar el Sistema](#1-arrancar-el-sistema)
2. [Conceptos Clave](#2-conceptos-clave)
3. [Flujo Completo Paso a Paso](#3-flujo-completo-paso-a-paso)
   - 3.1 [Configuracion Base](#31-configuracion-base-hacerlo-una-sola-vez)
   - 3.2 [Configuracion por Proyecto](#32-configuracion-por-proyecto)
   - 3.3 [Operacion Diaria — Tareo](#33-operacion-diaria--tareo)
   - 3.4 [Cierre Mensual — Valorizacion](#34-cierre-mensual--valorizacion)
   - 3.5 [Reportes](#35-reportes)
4. [Jerarquia de Datos](#4-jerarquia-de-datos)
5. [Referencia de Modulos](#5-referencia-de-modulos)
6. [Errores Comunes](#6-errores-comunes)

---

## 1. Arrancar el Sistema

El sistema tiene dos componentes que deben correr en paralelo en dos terminales separadas:

### Terminal 1 — API (backend)

```bash
cd "d:\tareos - copia\Tareo.API"
dotnet run
```

Debe quedar escuchando en: `http://localhost:36454`

### Terminal 2 — Web (frontend)

```bash
cd "d:\tareos - copia\Tareo.Web"
dotnet run
```

Debe quedar escuchando en: `http://localhost:29449`

### Abrir en el navegador

```
http://localhost:29449
```

### Credenciales de acceso

| Usuario | Contrasena |
|---------|------------|
| `billston.apaza` | `oca$2022` |
| `fernando.cipriani` | `oca$2022` |
| `romina.melo` | `oca$2022` |
| `jordan.meza` | `oca$2022` |

### Requisitos previos

- SQL Server con instancia `KAORI` corriendo
- Base de datos `Tareo` restaurada desde `BD/02-Tareo.bak`
- Base de datos `Cliente` restaurada desde `BD/01_Cliente.bak`
- .NET 8 instalado

---

## 2. Conceptos Clave

Antes de entender el flujo, es importante conocer estas entidades:

| Termino | Que es |
|---------|--------|
| **Cliente** | Empresa contratante (ej: empresa de mineria) |
| **Unidad** | Division interna del cliente (ej: una obra especifica) |
| **Frente** | Sitio fisico de trabajo dentro de la unidad |
| **Contrato** | Documento legal del acuerdo comercial |
| **Cotizacion** | Presupuesto del proyecto: define que recursos y a que costo |
| **Recurso** | Persona o equipo que realiza el trabajo |
| **Concepto** | Tipo de cargo de facturacion (tareo, no tareo, facturacion interna) |
| **Tareo** | Registro diario: quien trabajo, donde, cuantos dias/horas |
| **Valorizacion** | Factura mensual generada a partir de los tareos |

### Tipos de Precio de Recurso

| Codigo | Significado |
|--------|-------------|
| `1` — Diario | El recurso se factura por dia |
| `2` — Mensual | El recurso se factura por mes |
| `3` — Unitario | El recurso se factura por unidad de trabajo |

### Tipos de Concepto

| Codigo | Significado |
|--------|-------------|
| `T` | Tareo automatico (se calcula desde los dias/horas del tareo) |
| `NTR` | No tareo (cargo manual, no automatico) |
| `FI` | Facturacion interna |

### Monedas

- `PEN` — Soles
- `USD` — Dolares

---

## 3. Flujo Completo Paso a Paso

### Diagrama General

```
[Configuracion Base]          [Configuracion por Proyecto]      [Operacion]
      |                                   |                          |
  Clientes                            Contratos                   Tareos
  Recursos          --------→          Frentes        --------→  (diarios)
  Conceptos                           Cotizaciones                   |
                                                                      ↓
                                                               Valorizaciones
                                                               (mensuales)
                                                                      |
                                                                      ↓
                                                                 Reportes
```

---

### 3.1 Configuracion Base (hacerlo una sola vez)

Estos datos son globales y se crean antes de empezar cualquier proyecto.

---

#### A. Registrar Recursos

**Modulo:** Menu → Recursos

Un **Recurso** es cualquier persona o equipo que trabaja en un proyecto.

**Campos requeridos al crear:**
- Nombre del recurso
- Tipo de precio: Diario / Mensual / Unitario
- Precio unitario
- Moneda (Soles / Dolares)
- Cargo (categoria/rol)

**Cuando necesitas crear recursos:**
- Al incorporar un nuevo personal al proyecto
- Al agregar equipos o maquinaria

---

#### B. Registrar Conceptos (Mantenimiento)

**Modulo:** Menu → Conceptos

Un **Concepto** define como se categoriza un cargo en la facturacion.

**Tipos:**
- `T` (Tareo): concepto que se calcula automaticamente desde los dias trabajados
- `NTR` (No Tareo): cargo manual que no viene de un tareo
- `FI` (Facturacion Interna): uso interno

**Nota:** Los conceptos de tipo `T` son los mas comunes — representan el trabajo diario registrado en tareos.

---

#### C. Registrar Clientes

**Modulo:** Menu → Clientes

Crear la empresa contratante con su:
- RUC
- Razon Social

Cada cliente puede tener multiples **Unidades** (divisiones internas).

---

### 3.2 Configuracion por Proyecto

Una vez que tienes clientes y recursos registrados, configuras el proyecto especifico.

---

#### D. Crear Frentes de Trabajo

**Modulo:** Menu → Frentes

Un **Frente** es el sitio fisico donde se realiza el trabajo (ej: "Zona Norte", "Planta 2", "Piso 5").

Cada frente pertenece a un cliente/unidad.

**Datos a completar:**
- Nombre del frente
- Cliente y unidad asociada
- Fechas de inicio/fin (si aplica)

---

#### E. Crear Contratos

**Modulo:** Menu → Contratos

El **Contrato** formaliza el acuerdo con el cliente.

Queda vinculado a un frente especifico.

---

#### F. Crear Cotizaciones

**Modulo:** Menu → Cotizaciones

La **Cotizacion** es el presupuesto del proyecto. Define:
- Que recursos van a trabajar (con su precio acordado)
- Que conceptos de facturacion aplican

**Pasos para crear una cotizacion:**

1. Crear la cotizacion (encabezado con fechas y moneda)
2. Agregar **Recursos** a la cotizacion
   - Seleccionar el recurso
   - Definir precio cotizado (puede diferir del precio base del recurso)
   - Definir tipo de precio aplicable
3. Agregar **Conceptos** a la cotizacion
   - Seleccionar el concepto
   - Definir si aplica a todos los recursos o a uno especifico

**IMPORTANTE:** Los tareos se registran SIEMPRE dentro de una cotizacion. Sin cotizacion no hay tareo.

---

### 3.3 Operacion Diaria — Tareo

**Modulo:** Menu → Tareos

Esta es la operacion central del sistema. Cada dia, el responsable registra quien trabajo y cuanto.

#### Como funciona la pantalla de Tareos

La pantalla de tareos presenta una **grilla** (tabla) con:
- **Filas:** Recursos (personas/equipos) de la cotizacion
- **Columnas:** Dias del mes

Cada celda representa "recurso X en dia Y" y puede tener un valor de horas o dias trabajados.

#### Pasos para registrar un tareo

1. Seleccionar el Cliente
2. Seleccionar el Frente
3. Seleccionar la Cotizacion
4. En la grilla, hacer clic en la celda del recurso y dia correspondiente
5. Ingresar la cantidad trabajada (dias o horas segun el tipo de precio del recurso)
6. Guardar

#### Conceptos adicionales en tareo

Ademas del valor principal, en cada celda de tareo se pueden registrar:
- **Otros gastos** (cargos adicionales vinculados a ese dia/recurso)
- **Observaciones**

#### Estados del tareo

- Un tareo puede quedar **sin valorizacion** (pendiente) o **asociado a una valorizacion**
- Una vez asociado a una valorizacion, no se puede modificar

---

### 3.4 Cierre Mensual — Valorizacion

**Modulo:** Menu → Valorizaciones

La **Valorizacion** es la factura mensual. Se genera tomando los tareos del mes y calculando el monto total a cobrar al cliente.

#### Como crear una Valorizacion

1. Ir al modulo Valorizaciones
2. Crear nueva valorizacion indicando:
   - Periodo (mes y año)
   - Cliente y frente
   - Cotizacion asociada
3. El sistema calcula automaticamente los totales desde los tareos del periodo
4. Revisar el **Pre-Registro** (calculo previo sin guardar) para verificar montos
5. Confirmar y guardar la valorizacion
6. El sistema marca automaticamente los tareos del periodo como "valorizados"

#### Adjuntos de Valorizacion

Puedes adjuntar documentos de soporte a cada valorizacion:
- Facturas
- Sustento de gastos
- Reportes

Los archivos se guardan en: `D:\FileServer\Tareos\Adjuntos\`

#### Conceptos Facturados

Dentro de una valorizacion puedes ver el detalle de **Conceptos Facturados**:
- Que concepto genero que monto
- Cuantos dias/unidades se facturaron por recurso

---

### 3.5 Reportes

**Modulo:** Menu → Reportes

El sistema tiene dos reportes principales:

| Reporte | Descripcion |
|---------|-------------|
| **Reporte de Tareo** | Detalle de tareos por periodo: quien trabajo, cuantos dias, en que frente |
| **Reporte de Valorizacion** | Detalle de la facturacion: montos por recurso y concepto |

Ambos reportes se pueden **exportar a Excel**.

**Filtros disponibles:**
- Rango de fechas
- Cliente
- Frente
- Cotizacion
- Recurso

---

## 4. Jerarquia de Datos

Este diagrama muestra como se relacionan todas las entidades. Siempre debes crear en orden de arriba hacia abajo:

```
CLIENTE
└── UNIDAD CLIENTE
    └── FRENTE CLIENTE  ←──── CONTRATO CLIENTE
        └── COTIZACION CLIENTE
            ├── COTIZACION RECURSO  (que recursos trabajan y a que precio)
            ├── COTIZACION CONCEPTO (que conceptos de facturacion aplican)
            └── TAREO (registro diario: recurso + dia + cantidad)
                ├── TAREO CONCEPTO COTIZACION (cargos adicionales)
                └── VALORIZACION (factura mensual)
                    └── VALORIZACION ADJUNTO (documentos de soporte)
```

**Regla:** No puedes crear un elemento hijo sin tener el elemento padre creado primero.

---

## 5. Referencia de Modulos

| Modulo (Menu) | Que gestiona | Datos que necesita antes |
|---------------|--------------|--------------------------|
| Clientes | Empresas contratantes | Nada |
| Recursos | Personal y equipos | Nada |
| Conceptos | Tipos de facturacion | Nada |
| Frentes | Sitios de trabajo | Cliente |
| Contratos | Acuerdos legales | Cliente + Frente |
| Cotizaciones | Presupuestos de proyecto | Cliente + Frente + Recursos + Conceptos |
| Tareos | Registro diario de trabajo | Cotizacion (con recursos) |
| Valorizaciones | Factura mensual | Tareos del periodo |
| Reportes | Consultas e informes | Datos existentes |

---

## 6. Errores Comunes

### "Ocurrio un error inesperado"

**Causas posibles:**

1. **La API no esta corriendo** — Verificar que el Terminal 1 (API) este activo en `http://localhost:36454`
2. **La base de datos `Cliente` no esta restaurada** — Los stored procedures del modulo de Clientes necesitan esta BD
3. **Sesion expirada** — La pagina pide que se vuelva a iniciar sesion

**Solucion rapida:** Abrir `http://localhost:36454/v1/Cliente` en el navegador. Si da error de conexion, reiniciar la API.

### El color de la sesion o datos no aparecen

Cerrar sesion y volver a ingresar. La sesion se guarda en cookies del navegador.

### Los tareos no aparecen en la valorizacion

Verificar que:
1. Los tareos son del **mismo periodo** que la valorizacion
2. Los tareos pertenecen a la **misma cotizacion** seleccionada
3. Los tareos **no esten ya asociados** a otra valorizacion

### El precio calculado no coincide con lo esperado

Revisar en la cotizacion:
- El **tipo de precio** del recurso (Diario / Mensual / Unitario)
- El **precio cotizado** del recurso (puede ser diferente al precio base)
- La **moneda** (Soles vs Dolares)

---

## Flujo Minimo para Probar el Sistema

Si estas en un entorno nuevo y quieres hacer una prueba completa rapida:

```
1. Crear un CLIENTE          (ej: "Empresa ABC", RUC: 20123456789)
2. Crear un RECURSO          (ej: "Juan Perez", precio diario: S/. 200)
3. Crear un CONCEPTO         (ej: "Trabajo en Campo", tipo: T)
4. Crear un FRENTE           (ej: "Zona Norte", cliente: Empresa ABC)
5. Crear una COTIZACION      (frente: Zona Norte)
   → Agregar RECURSO a la cotizacion  (Juan Perez, S/. 200/dia)
   → Agregar CONCEPTO a la cotizacion (Trabajo en Campo)
6. Ir a TAREOS
   → Seleccionar: Empresa ABC → Zona Norte → Cotizacion
   → Registrar dias trabajados para Juan Perez
7. Crear una VALORIZACION    (periodo: mes actual)
   → Verificar que los tareos se incluyen
   → Confirmar y guardar
8. Ver REPORTES para confirmar los datos
```

---

*Generado: 2026-02-22 — Agentes/manual-flujo.md*
