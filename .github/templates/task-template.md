# Plantilla de Tarea

## TASK-XXX: [Título descriptivo de la tarea]

### Metadata

- **HU**: HU-X.X — [Título de la User Story]
- **Épica**: EPXX — [Nombre]
- **Capa**: Domain | Application | Infrastructure | WebUI
- **Tipo Azure DevOps**: Task
- **Story Points**: 1 | 2 | 3 | 5 | 8 | 13
- **Estado**: 🔲 Pendiente | 🔄 En progreso | ✅ Completada | 🔍 En revisión

### Objetivo

> Qué debe hacer exactamente esta tarea (una frase clara).

### Archivos a Crear

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `src/.../NombreArchivo.cs` | Domain | [Qué contiene] |

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| `src/.../DependencyInjection.cs` | Registrar [servicio] |

### Criterios de Aceptación

- [ ] CA-1: [Criterio verificable]
- [ ] CA-2: [Criterio verificable]

### Dependencias

- **Requiere completar antes**: TASK-XXX
- **Bloquea**: TASK-XXX

### Contexto Técnico Requerido

Archivos de `.github/context/` que DEBE leer el implementer antes de codificar:

- `architecture.md`
- `coding-standards.md`
- [otros que apliquen]

### Notas de Implementación

> [Indicaciones específicas si las hay — endpoints de API a usar, patrones a seguir, etc.]
