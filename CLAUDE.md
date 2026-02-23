# Tareo — Instrucciones para Claude Code

## Carpeta de Agentes
Todo el contexto del proyecto esta centralizado en `Agentes/`:

| Archivo | Contenido |
|---------|-----------|
| [`Agentes/general.md`](Agentes/general.md) | Arquitectura, dominio, constantes, patrones globales |
| [`Agentes/backend.md`](Agentes/backend.md) | Capa API REST: controllers, endpoints, DI, convenciones |
| [`Agentes/frontend.md`](Agentes/frontend.md) | Capa Web MVC: vistas, APIClient, ViewModels, JS/AJAX |
| [`Agentes/base-de-datos.md`](Agentes/base-de-datos.md) | Repositorios, Stored Procedures, entidades, transacciones |
| [`Agentes/CAMBIOS.md`](Agentes/CAMBIOS.md) | Registro de cambios y guia de impacto cruzado |

## Reglas de Trabajo

1. **Antes de modificar codigo** — leer el archivo del agente correspondiente a la capa que se va a tocar
2. **Si el cambio afecta a otra capa** — leer tambien el agente de esa capa y verificar compatibilidad
3. **Despues de cualquier cambio significativo** — actualizar `Agentes/CAMBIOS.md` con una entrada
4. **Si se detecta un error o inconsistencia** en el contexto de otro agente — corregir su archivo en `Agentes/`

## Que Agente Leer Segun la Tarea

| Tarea | Leer |
|-------|------|
| Agregar endpoint REST | `backend.md` + `base-de-datos.md` |
| Agregar pantalla/vista | `frontend.md` + `backend.md` |
| Agregar SP o tabla en BD | `base-de-datos.md` + `backend.md` |
| Cambiar un DTO compartido | `general.md` + `backend.md` + `frontend.md` |
| Corregir bug en cualquier capa | Leer el agente de esa capa primero |
