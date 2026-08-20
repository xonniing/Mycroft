# Patrones de Prompts Reutilizables

Este documento contiene prompts optimizados para cada fase del workflow. Úsalos como referencia para obtener resultados consistentes.

---

## 1. Análisis de Spec (Agente: analyzer)

```
Analiza el siguiente documento de especificación del PO para la épica [EPXX - Nombre].
Sigue las instrucciones del agente analyzer (.github/agents/analyzer.md).
Genera el spec.md en .github/specs/EPXX-nombre/.

Documento del PO:
[pegar contenido o referencia]
```

## 2. Descomposición en Tareas (Agente: decomposer)

```
Descompón la especificación de la épica [EPXX] en tareas atómicas.
Lee primero .github/specs/EPXX-nombre/spec.md y sigue las instrucciones
del agente decomposer (.github/agents/decomposer.md).
Genera el tasks.md en la misma carpeta.
```

## 3. Clarificación (Agente: clarifier)

```
Ejecuta la verificación de coherencia para la épica [EPXX].
Lee el spec.md, tasks.md y todos los archivos de contexto.
Sigue las instrucciones del agente clarifier (.github/agents/clarifier.md).
Presenta el informe de coherencia.
```

## 4. Implementación Backend (Agente: backend-implementer)

```
Implementa la tarea TASK-XXX de la épica [EPXX].
Lee primero:
1. La tarea en .github/specs/EPXX-nombre/tasks.md
2. Los archivos de contexto indicados en la tarea
3. .github/agents/backend-implementer.md

No inventes nada. Pregunta si algo no está claro.
```

## 5. Implementación Frontend (Agente: frontend-implementer)

```
Implementa la tarea TASK-XXX de la épica [EPXX].
Lee primero:
1. La tarea en .github/specs/EPXX-nombre/tasks.md
2. Los archivos de contexto indicados en la tarea
3. .github/agents/frontend-implementer.md

No inventes nada. Pregunta si algo no está claro.
```

## 6. Revisión de Código (Agente: code-reviewer)

```
Revisa el código implementado para la tarea TASK-XXX de [EPXX].
Compara contra los criterios de aceptación del tasks.md y
todas las convenciones en .github/context/.
Sigue .github/agents/code-reviewer.md.
```

## 7. Azure DevOps (Agente: devops-integrator)

```
Genera los work items de Azure DevOps para la épica [EPXX].
Lee .github/specs/EPXX-nombre/tasks.md y sigue
.github/agents/devops-integrator.md.
Genera CSV y script CLI en la carpeta de la épica.
```
