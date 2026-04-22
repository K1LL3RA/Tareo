# Agente Seguridad — Cifrado, Sesión y Aislamiento por División

> Referencias cruzadas:
> - Constantes de sesión y monedas → `Agentes/infraestructura.md`
> - Cómo el APIClientController usa cifrado → `Agentes/frontend.md`
> - Para arquitectura general → `Agentes/general.md`

## Rol
Documenta el modelo de seguridad completo del sistema: autenticación por sesión, cifrado de IDs en tránsito, y aislamiento de datos por división de negocio.

---

## 1. Autenticación por Sesión

El sistema **no usa JWT**. La seguridad vive enteramente en la sesión de ASP.NET Core del lado del servidor.

### Flujo de Login

```
Usuario ingresa credenciales
  → LoginController.Login [POST]
      → usuario.ToLower() (normalización)
      → POST /v1/Usuario/Login (contraseña en Base64)
          → UsuarioBusiness valida contra BD
              → Retorna UsuarioModel si ok
      → SetSesion(USUARIO_LOGIN, usuario.Login)    ← clave de control de sesión
      → SetSesion(USUARIO, usuarioModel)
      → GET /v1/UsuarioMenu?usuario=xxx
      → SetSesion(MENU, menuItems)
      → Redirige a destino original (o Home/Index)
```

### Cierre de Sesión

```csharp
HttpContext.Session.Clear()  // elimina TODAS las variables de sesión
Redirect → /login/login
```

---

## 2. Filtro SessionCheck

**Archivo:** `Tareo.Web/SessionCheck.cs`
**Aplicación:** Atributo `[SessionCheck]` en todos los controllers excepto `LoginController`.

### Lógica de Validación

```
OnActionExecuting:
    Obtiene sesión[USUARIO_LOGIN]
    Si es null:
        ¿La ruta contiene "ApiClient"?
            SÍ → JSON { Success: false, Message: "Su sesión finalizó..." }
            NO → Redirect /login/login?arg={urlOriginal}
    Si no es null:
        Continúa con la acción normalmente
```

**Regla crítica:** Cualquier controller nuevo de vistas o de API proxy **debe** llevar `[SessionCheck]`. Sin este atributo, la ruta es accesible sin login.

---

## 3. Cifrado de IDs

**Propósito:** Los IDs numéricos de BD nunca llegan al navegador en texto plano. Esto previene enumeración de recursos y manipulación de IDs en URLs/formularios.

**Servicio:** `CipherService` — implementa `ICipherService`
**Algoritmo:** ASP.NET Core Data Protection API (DPAPI)
**Clave:** `"OcaGlobalTareos20210902."`

### Ciclo de vida de un ID

```
BD: Cod_Tareo = 42
    ↓
API retorna: CodTareo = 42  (entero, solo entre API y Web)
    ↓
APIClientController cifra:
    x.Key = cipherService.Encrypt("42")  → "DFGjklASD..."
    ↓
Navegador recibe: Key = "DFGjklASD..."  (nunca ve el 42)
    ↓
Navegador envía de vuelta: Key = "DFGjklASD..."
    ↓
APIClientController descifra:
    CodTareo = int.Parse(cipherService.Decrypt(model.Key))  → 42
    ↓
API recibe: id = 42
```

### Propiedades de cifrado en ViewModels

| Propiedad | Tipo | Qué contiene |
|-----------|------|--------------|
| `Key` | string | ID propio de la entidad (cifrado) |
| `KeyXxx` | string | FK hacia otra entidad (ej: `KeyCotizacionCliente`) |
| `NW-` (prefijo en Key) | string | Registro nuevo aún no guardado en BD |

### Patrón en APIClientController

```csharp
// Al retornar al navegador — SIEMPRE cifrar:
data.Respuesta.ToList().ForEach(x => {
    x.Key = cipherService.Encrypt(x.CodXxx.ToString());
    x.KeyOtraEntidad = cipherService.Encrypt(x.CodOtraEntidad.ToString());
});

// Al recibir del navegador — SIEMPRE descifrar antes de llamar a la API:
model.CodXxx = int.Parse(cipherService.Decrypt(model.Key));
```

**Regla:** Si se agrega una FK nueva en un ViewModel, hay que cifrarla al salir y descifrarla al entrar. Olvidar esto es una brecha de seguridad (ID real expuesto) o un bug (error de parseo).

---

## 4. Aislamiento por División

### Concepto

Cada usuario pertenece a una o más divisiones de negocio (Centro de Costo). Los listados de Clientes, Recursos y Conceptos solo muestran los datos de la división del usuario activo.

### Implementación Actual (2026-03-06)

**Tablas con columna `Cod_Division`:**
- `[Cliente].[dbo].[Cliente]`
- `[Tareo].[dbo].[Recurso]`
- `[Tareo].[dbo].[Concepto]`

**Lookup de división:**
```
Usuario → Usuario_Centro_Costo → Centro_Costo → Cod_Division
```

**SPs modificados con filtro de usuario:**
- `Sp_Sel_Cliente` — recibe `@usuario varchar(20) = null`
- `Sp_Sel_Recurso` — idem
- `Sp_Sel_Concepto` — idem

**Lógica del SP:**
```sql
Si @usuario IS NULL → retorna todos (backward compatible, para uso interno)
Si @usuario tiene valor → filtra por Cod_Division IN (divisiones del usuario)
```

**Frontend — envío del usuario:**
```csharp
// En APIClientController:
ListarCliente:  queryString += $"&Usuario={GetCurrentUserLogin()}"
ListarRecurso:  queryString += $"&Usuario={GetCurrentUserLogin()}"
ListarConcepto: queryString += $"&Usuario={GetCurrentUserLogin()}"
```

### Regla Crítica para Nuevos Listados

**Si se agrega un nuevo listado de datos sensibles (Clientes, Recursos, Conceptos, o cualquier entidad asociada a una división):**

1. Agregar `@usuario varchar(20) = null` al SP de SELECT
2. Implementar el filtro por división en el SP
3. Agregar `string Usuario` al DTO de consulta correspondiente
4. Pasar `Usuario_Creacion = request.Usuario` en el Business
5. Agregar param `@usuario` en el Repository
6. Enviar `&Usuario={GetCurrentUserLogin()}` desde el APIClientController

**Si se omite este paso, el usuario puede ver datos de otras divisiones.**

---

## 5. Variables de Sesión — Catálogo Completo

Definidas en `Constantes.VariablesSesion`:

| Clave | Valor | Tipo | Contenido |
|-------|-------|------|-----------|
| `USUARIO_LOGIN` | `"usuario_login"` | string | Login del usuario (clave de control de sesión) |
| `USUARIO` | `"usuario"` | UsuarioModel | Datos completos del usuario autenticado |
| `MENU` | `"menu"` | IEnumerable\<MenuModel\> | Menú disponible para el usuario |
| `CLIENTE` | `"cliente"` | dynamic | Datos del cliente seleccionado en sesión |
| `FRENTE_CLIENTE` | `"frente_cliente"` | dynamic | Frente activo (`codFrenteCliente`, `codUnidadCliente`) |
| `COTIZACION_CLIENTE` | `"cotizacion_cliente"` | dynamic | Cotización activa (`codCotizacionCliente`) |
| `CONTRATO_CLIENTE` | `"contrato_cliente"` | dynamic | Contrato activo |
| `RECURSO` | `"recurso"` | dynamic | Recurso seleccionado |
| `CARGO_RECURSO` | `"cargo_recurso"` | dynamic | Cargo del recurso |
| `TAREO` | `"tareo"` | dynamic | Filtros del último tareo consultado |
| `VALORIZACION` | `"valorizacion"` | dynamic | Filtros de la última valorización |
| `CONCEPTO` | `"concepto"` | dynamic | Concepto seleccionado |

**Variables de TempData** (mensajes de una sola vez):

| Clave | Uso |
|-------|-----|
| `MENSAJE` | Mensaje a mostrar en la siguiente request (éxito/error tras redirect) |

### Uso de Sesión en Controllers de Vista

```csharp
// Guardar filtros para que la vista los reciba:
TempData["sesion"] = GetSesion<dynamic>(Constantes.VariablesSesion.CLIENTE);
return View();

// Guardar selección para persistir entre navegaciones:
SetSesion<dynamic>(Constantes.VariablesSesion.COTIZACION_CLIENTE, 
    new { codCotizacionCliente = id });
```

---

## 6. Respuestas de Seguridad desde el Web

### Para peticiones AJAX sin sesión

```json
{ "Success": false, "Message": "Su sesión finalizó, por favor inicie sesión nuevamente.", "Data": "" }
```

El JS cliente (`ajax.js`) detecta `Success: false` y muestra el mensaje o redirige al login.

### Para peticiones normales sin sesión

```
HTTP 302 → /login/login?arg={urlOriginal}
```

Después del login exitoso, redirige de vuelta a la URL original guardada en `arg`.

---

## 7. Checklist de Seguridad al Agregar Funcionalidad

| Tarea | Verificar |
|-------|-----------|
| Nuevo controller de vistas | ¿Lleva `[SessionCheck]`? ¿Hereda `BaseSesionController`? |
| Nuevo método en APIClientController | ¿Cifra los IDs de salida? ¿Descifra los IDs de entrada? |
| Nuevo listado de datos de negocio | ¿Pasa `&Usuario=` si la entidad tiene aislamiento por división? |
| Nueva FK en ViewModel | ¿Se cifra al serializar y se descifra al recibir? |
| Nuevo endpoint público (sin sesión) | ¿Está en `LoginController` o excluido explícitamente de `[SessionCheck]`? |
