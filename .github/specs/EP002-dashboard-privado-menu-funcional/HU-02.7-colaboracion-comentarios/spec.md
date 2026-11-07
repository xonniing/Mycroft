# Especificación Funcional

## Metadata

- **Épica**: EP002 — Dashboard privado y navegación funcional
- **Fuente**: Solicitud y aclaraciones del PO del 2026-11-06; RF16 (comentarios); RF03 (tareas); RF06; RNF02; RNF03
- **Fecha**: 2026-11-06
- **Estado**: Validada por el PO (2026-11-06)

---

## HU-02.7 — Hilo de colaboración en tareas

### Descripción

> Como colaborador, quiero intercambiar comentarios en una tarea, para documentar decisiones y problemas junto al trabajo relacionado.

### Precondiciones

- [ ] El usuario tiene sesión y acceso a la tarea del workspace activo.
- [ ] La tarea existe y no está purgada.

### Flujo Principal

1. El usuario abre el detalle de una tarea.
2. El sistema presenta los comentarios en orden cronológico, del más antiguo al más reciente.
3. El usuario crea un comentario.
4. El sistema guarda el comentario con autor y fecha.
5. El evento de actividad se registra al crear el comentario.
6. El autor puede editar o eliminar sus propios comentarios.

### Flujos Alternativos

**FA-1: Modificación por el autor**
1. El autor modifica o elimina su propio comentario.
2. El sistema aplica el cambio; no se genera evento en el feed de Home por edición o borrado de comentario.

### Flujos de Error

**FE-1: Modificación por otro usuario**
1. Un usuario distinto del autor intenta editar o borrar el comentario.
2. La operación se rechaza con `403 Forbidden`.

### Criterios de Aceptación

- [ ] CA-1: Los comentarios se presentan del más antiguo al más reciente.
- [ ] CA-2: El autor puede editar y eliminar sus comentarios; otros usuarios no ven esas acciones.
- [ ] CA-3: La API rechaza con `403 Forbidden` intentos de edición/borrado por una persona que no sea autora.
- [ ] CA-4: Cada comentario registra tarea, usuario, organización, contenido y fecha.
- [ ] CA-5: La creación de comentario genera una actividad con actor, tarea, acción y fecha; editar/borrar comentario no genera actividad en el feed de Home.
- [ ] CA-6: Los comentarios respetan el aislamiento de organización/workspace en todas las lecturas y escrituras; los ports/repositorios reciben y aplican explícitamente `OrganizationId` derivado de la sesión autenticada, sin depender de un global query filter aún no implementado ni comprobar membresía de proyecto en el MVP.
- [ ] CA-7: La lectura de comentarios proyecta el nombre completo del autor y usa Dapper contra la misma base SQL y la misma configuración `ConnectionStrings:DefaultConnection` que las escrituras EF Core; ambas tecnologías administran sus conexiones normalmente, sin compartir una instancia física `SqlConnection`. En el MVP no se usa réplica de lectura, como excepción específica a la topología objetivo de RNF02. Se conserva el objetivo de TTFB menor de 300 ms según las condiciones generales de RNF02.
- [ ] CA-8: `CommentThread` se integra en la misma vista separada del historial del ticket aprobada en HU-02.6 CA-11; la tarea se identifica por el ticket desde el que se abrió esa vista.
- [ ] CA-9: Los comentarios se tratan como texto simple, sin interpretar Markdown ni formato enriquecido. No se puede crear ni guardar un comentario con contenido vacío o compuesto solo por espacios, ni de más de 255 caracteres; la interfaz y la API rechazan el contenido e informan la validación. Si se persiste, el tipo acordado es `NVARCHAR(255)`.

### Mockups / Referencias Visuales

> No se proporcionan mockups. RF16 describe el hilo de comentarios; el manejo de archivos y Lightbox queda fuera del MVP de esta HU.

### Dependencias

- **Depende de**: HU-02.1 para shell; HU-02.3/RF03 para el contexto de tareas; HU-02.2 para actividad; HU-02.6 para la vista de historial del ticket que aloja `CommentThread`; RF16 para colaboración mediante comentarios dentro del alcance MVP.

### Notas del PO

> El feed compartido registra comentarios nuevos, no sus ediciones o borrados. Los comentarios se leen en orden cronológico e incluyen el nombre completo del autor.
>
> Decisión del PO del 2026-11-06 para el MVP: el usuario tiene acceso a comentarios de tareas en todos los proyectos de la organización autenticada. No se aplica autorización por membresía de proyecto; se conservan el aislamiento por `OrganizationId` y las restricciones de autoría de comentarios. La gestión de acceso por proyecto de RF13 queda fuera del MVP.
>
> Decisión del PO del 2026-11-06: `CommentThread` se muestra en la misma vista separada del historial del ticket aprobada en HU-02.6; no se crea otra pantalla o panel de comentarios.
>
> Decisión del PO del 2026-11-06: los comentarios son texto simple, sin Markdown ni formato enriquecido; no se aceptan comentarios vacíos ni compuestos solo por espacios; la longitud máxima es 255 caracteres y, si se persiste, el tipo es `NVARCHAR(255)`.
>
> Decisión del PO del 2026-11-06 para el MVP: las lecturas Dapper y escrituras EF Core usan la misma base SQL y la misma configuración `ConnectionStrings:DefaultConnection`; cada tecnología administra sus conexiones normalmente y no comparte una instancia física `SqlConnection`. No se usa réplica de lectura en el MVP, como excepción al despliegue objetivo de RNF02. Esta decisión no confirma que la cadena esté configurada o implementada.

> Decisión del PO del 2026-11-06 para el MVP: el almacenamiento y manejo de adjuntos queda fuera de alcance porque el PO no alojará archivos en ningún servidor. La colaboración de esta HU se limita a comentarios: no incluye carga, lectura, previsualización, descarga ni almacenamiento de archivos. No se define un proveedor ni mecanismo temporal alternativo.
> Decisión técnica aceptada para la actividad compartida de HU-02.2: solo la creación de un comentario genera un evento de feed; editarlo o borrarlo nunca genera un evento. El evento de creación se guarda en la misma transacción SQL que el comentario, en el almacenamiento append-only dedicado al feed y separado de `UserActionLogs`; se mantienen los campos funcionales de CA-8 y no se amplía `TaskSnapshot` v1.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|---|
| — | HU-02.7 | Alcance de comentarios, propiedad y eventos confirmado por los documentos y el PO. | Resuelta |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---|
| 1 | HU-02.7 | Falta confirmar los bindings DI de la consulta Dapper de comentarios y completar su montaje en la vista de historial aprobada en HU-02.6. | 🟡 Pendiente técnico |
| 2 | HU-02.7 | La decisión PO del 2026-11-06 cierra el gate de réplica para el MVP. Sigue pendiente configurar y verificar que la lectura Dapper y escrituras EF Core usen efectivamente `ConnectionStrings:DefaultConnection`; no se presupone que esa configuración o implementación ya exista. | 🟡 Pendiente técnico |
| 3 | HU-02.7 | El estándar fija `[Route("api/v1/[controller]")]` para `CommentsController`, pero no determina las rutas/verbos de acción ni los contratos HTTP de comentarios. | 🟡 Pendiente técnico |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| 1 | ¿Se admite Markdown/formato enriquecido en los comentarios? | No; los comentarios son texto simple, sin Markdown ni formato enriquecido. | 2026-11-06 |
| 2 | ¿En qué pantalla o flujo de tarea debe abrirse el detalle/panel que alojará el hilo? La HU-02.3 actual no define una vista de detalle. | En la misma vista separada del historial del ticket aprobada en HU-02.6; no se crea otra pantalla o panel. | 2026-11-06 |

### Decisiones técnicas pendientes

- Aplicar `OrganizationId` como ámbito explícito en los ports/repositorios de consulta y mutación, derivado de la sesión; el global query filter no se considera implementado.
- Definir el binding manual del repositorio/query Dapper.
- Configurar y verificar el uso efectivo de `ConnectionStrings:DefaultConnection` por Dapper y EF Core, sin asumir que la cadena ya está implementada; la decisión PO del 2026-11-06 descarta una réplica de lectura en el MVP.
- Definir rutas/verbos de acción y contratos HTTP. Las rutas base de ambos controllers seguirán `[Route("api/v1/[controller]")]` conforme al estándar local.