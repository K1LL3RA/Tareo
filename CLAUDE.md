# Tareo — Instrucciones para Claude Code

## Carpeta de Agentes
Todo el contexto del proyecto esta centralizado en `Agentes/`:

| Archivo | Contenido |
|---------|-----------|
| [`Agentes/general.md`](Agentes/general.md) | Arquitectura, dominio, jerarquia, flujo de peticion |
| [`Agentes/backend.md`](Agentes/backend.md) | Capa API REST: controllers, endpoints, DI, convenciones |
| [`Agentes/negocio.md`](Agentes/negocio.md) | Reglas de calculo, validaciones, logica de Business |
| [`Agentes/frontend.md`](Agentes/frontend.md) | Capa Web MVC: vistas, APIClient, ViewModels, JS/AJAX, dashboard, tours |
| [`Agentes/base-de-datos.md`](Agentes/base-de-datos.md) | Repositorios, Stored Procedures, entidades, transacciones |
| [`Agentes/infraestructura.md`](Agentes/infraestructura.md) | Constantes, helpers, cifrado, configuracion, enumerados |
| [`Agentes/seguridad.md`](Agentes/seguridad.md) | Autenticacion, cifrado de IDs, sesion, aislamiento por division |
| [`Agentes/CAMBIOS.md`](Agentes/CAMBIOS.md) | Registro de cambios y guia de impacto cruzado |

> `Agentes/manual-flujo.md` es documentacion de usuario final, no de desarrollo.

## Reglas de Trabajo

1. **Antes de modificar codigo** — leer el archivo del agente correspondiente a la capa que se va a tocar
2. **Si el cambio afecta a otra capa** — leer tambien el agente de esa capa y verificar compatibilidad
3. **Despues de cualquier cambio significativo** — actualizar `Agentes/CAMBIOS.md` con una entrada
4. **Si se detecta un error o inconsistencia** en el contexto de otro agente — corregir su archivo en `Agentes/`

## Que Agente Leer Segun la Tarea

| Tarea | Leer |
|-------|------|
| Agregar endpoint REST | `backend.md` + `negocio.md` + `base-de-datos.md` |
| Agregar pantalla/vista | `frontend.md` + `backend.md` + `seguridad.md` |
| Agregar logica de calculo o validacion | `negocio.md` + `base-de-datos.md` |
| Agregar SP o tabla en BD | `base-de-datos.md` + `backend.md` |
| Cambiar un DTO compartido | `general.md` + `backend.md` + `negocio.md` + `frontend.md` |
| Tocar cifrado, sesion o aislamiento | `seguridad.md` + `infraestructura.md` |
| Agregar constante, helper o enum | `infraestructura.md` |
| Corregir bug en cualquier capa | Leer el agente de esa capa primero |
| Agregar entidad nueva (full stack) | `general.md` + `negocio.md` + `backend.md` + `base-de-datos.md` + `frontend.md` + `seguridad.md` |
