# Informe de Coherencia — HU-02.7 Hilo de colaboración en tareas

## Resumen ejecutivo
- Revisión documental: 2026-11-06. Se leyeron completos el spec, las tareas actuales y los contextos disponibles; solo se actualiza este informe.
- Estado: ❌ Bloqueada por **2 gates**: contratos HTTP de comentarios y discrepancia persistida de `Comment.Content`. La vista, el endpoint y la consulta del historial están definidos en HU-02.6; HU-02.6-T10 es solo una dependencia de implementación para que T09 monte `CommentThread` en `TaskHistoryPage`, no un gate de esta HU. El feed append-only, separado de `UserActionLogs` y transaccional, está aprobado; T06 implementa su uso. La topología de misma base SQL y `ConnectionStrings:DefaultConnection`, con conexiones separadas y sin réplica MVP, está decidida; HU-02.3-T05 y HU-02.7-T05 son trabajo de implementación y verificación, no gates de diseño.
- Tareas activas: **9/9** (T01–T09); criterios actuales: **9/9**; estimación: **9–18 h**; archivos: **15 crear, 4 modificar**.
- Se conserva el acceso de toda la organización autenticada, aislamiento por `OrganizationId` y autoría. `CommentThread` sigue cubierto en `TaskHistoryPage`; el contenido es texto simple, sin Markdown/formato enriquecido, obligatorio y de hasta 255 caracteres.
- Bloqueantes/gates técnicos: **2**; advertencias: **3**; preguntas PO abiertas: **0**.

## Trazabilidad CA → tareas
| CA | Tareas activas | Resultado |
|---|---|---|
| CA-1 | T05, T07, T08 | Cubierto; lectura Dapper usa la fábrica y conexión común aprobadas, pendientes de implementación/verificación |
| CA-2 | T03, T04, T07, T08 | Cubierto |
| CA-3 | T03, T04, T07 | Cubierto; contrato HTTP pendiente |
| CA-4 | T03, T04, T05, T07, T08 | Cubierto |
| CA-5 | T06, T07 | Semántica aprobada; T06 captura al crear el comentario el nombre visible histórico del actor y lo registra en la misma transacción mediante el append común, sin resolverlo desde una cuenta posterior |
| CA-6 | T01, T03, T04, T05, T07, T08 | Cubierto con `OrganizationId` explícito |
| CA-7 | T05, T07 | Cubierto; objetivo TTFB <300 ms conservado; HU-02.3-T05 implementa la fábrica y EP02-HU02.7-T05 verifica su consumo |
| CA-8 | T09 | `CommentThread` se monta en `TaskHistoryPage`; la vista, el endpoint y la consulta del historial están definidos en HU-02.6 T10–T13. HU-02.6-T10 es una dependencia de implementación para disponer de la página, no un gate |
| CA-9 | T02, T03, T04, T07, T08 | Validación de contenido cubierta; mapeo físico `NVARCHAR(255)` inconsistente |

Las nueve tareas cubren los nueve CA. T08 valida tanto creación como edición en UI y mantiene el contenido como texto simple; T02/T03/T07 contemplan validación de API/servicio. T09 pasa a `CommentThread` el `TaskId` de la vista del historial y no crea otra pantalla.

## Validación A–K
- **A. Spec ↔ Tasks:** cobertura CA-1…CA-9 completa en las nueve tareas activas. T06 captura el nombre visible histórico del actor en el evento al crear el comentario; no depende de consultar la cuenta después. La actividad se genera solo al crear un comentario, no al editarlo ni borrarlo.
- **B. Arquitectura backend:** Domain, Application, Infrastructure y API permanecen separados; EF Core ejecuta comandos y Dapper el listado.
- **C–D. Frontend y convenciones:** servicio, hook, tipos y `CommentThread` están bajo `features/tasks`; T09 integra el hilo en `TaskHistoryPage` según CA-8. HU-02.6-T10–T13 definen la vista, el endpoint y la consulta del historial; la dependencia de T09 respecto de HU-02.6-T10 es de implementación/montaje, no un gate.
- **E. Acceso a datos:** HU-02.7-T05 define SQL parametrizado, orden cronológico ascendente, `CancellationToken`, `TaskId` y `OrganizationId`; se conserva el objetivo RNF02 de TTFB <300 ms. Dapper/EF Core usan la misma base y `ConnectionStrings:DefaultConnection` por decisión PO; EP02-HU02.3-T05 implementa la fábrica y EP02-HU02.7-T05 la consume/verifica. Esto es trabajo pendiente, no una decisión abierta. T01/T04 limitan la lectura EF a comandos.
- **F. EF Core:** se reutilizan la entidad y configuración existentes; no se crea otra entidad ni otro `DbContext`, y no se propone auto-migración. Hay una discrepancia real del tipo de `Content` detallada en bloqueantes.
- **G. DI:** T03 registra servicio/validator en Application; T04 y T05 definen los bindings manuales de repositorios en Infrastructure.
- **H. Validación:** T02/T03/T07 contemplan rechazo de contenido vacío, solo espacios o mayor a 255 caracteres; T08 impide enviar esas entradas desde UI.
- **I. Mappers:** el read repository proyecta un DTO plano con `FullName`; no se requiere mapper privado en un servicio.
- **J. Contratos/documentación:** T07 deja explícitamente pendientes las rutas, verbos y contratos HTTP de comentarios; el controller delega y no accede a persistencia.
- **K. Dependencias/gaps:** T06 captura el nombre visible histórico del actor cuando se crea el comentario y lo entrega al append compartido, sin resolverlo posteriormente desde la cuenta; su integración transaccional sigue pendiente de implementación. HU-02.6-T10–T13 definen la vista, el endpoint y la consulta del historial. T09 conserva HU-02.6-T10 como dependencia de implementación para disponer de `TaskHistoryPage` y montar `CommentThread`; no es un gate de HU-02.7. Sí siguen pendientes los contratos HTTP de comentarios y la decisión/tarea que alinee el esquema persistido con CA-9. No se observa ciclo entre tareas.

## Advertencias ⚠️
1. No existen los contextos referenciados `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Se consultaron `architecture.md`, `coding-standards.md` y el diccionario modular Core Tracking disponible.
2. No hay global query filters implementados; verificar el aislamiento explícito por `OrganizationId` en todas las lecturas y escrituras de comentarios.
3. Las tareas no detallan pruebas para autorización 403, aislamiento tenant, validaciones de longitud/contenido ni ausencia de actividad al editar/borrar; los contratos OpenAPI se mantienen como gate separado.

## Bloqueantes ❌ y gates técnicos
1. **Contratos HTTP de comentarios:** T07 no fija rutas, verbos ni payloads de lectura, creación, edición y borrado; T08 también mantiene el flujo sujeto a esos contratos. No integrar API/cliente con contratos supuestos.
2. **Tipo persistido de `Content`:** CA-9 y T04 fijan `NVARCHAR(255)`, pero `.github/context/database/DB_Module_Core_Tracking.md` y `CommentConfiguration` mapean `Comments.Content` a `NVARCHAR(MAX)`. T04 no incluye explícitamente actualizar la configuración ni resolver el cambio de esquema. Se requiere decisión y tarea que reconcilien el contrato con el mapeo/esquema antes de aceptar CA-9; no aplicar migraciones desde este informe.

## Preguntas PO abiertas (0)
Las decisiones funcionales de texto simple, límites de contenido, eventos y vista host están resueltas. Los dos puntos anteriores son gates técnicos; no quedan preguntas PO abiertas. La configuración efectiva de la conexión sigue como trabajo de EP02-HU02.3-T05 y verificación de uso en EP02-HU02.7-T05; no se considera implementada ni es un gate.

**Acción requerida:** resolver los dos gates indicados antes de aceptar las integraciones afectadas: acordar y documentar los contratos HTTP de comentarios, y tomar una decisión/tarea para alinear `Comment.Content` con `NVARCHAR(255)`. Completar HU-02.3-T05 y verificar su consumo en HU-02.7-T05 con `ConnectionStrings:DefaultConnection` como trabajo de implementación, no como decisión abierta ni gate. T09 montará `CommentThread` en `TaskHistoryPage` cuando esté disponible por HU-02.6-T10; esa dependencia no bloquea la definición funcional de esta HU. El append de actividad ya está diseñado; T06 debe implementarlo. No se incluyen gates de archivos ni necesidades ajenas al alcance MVP.
