# Informe de Coherencia — HU-05.2 Ausencias y cómputo diario

## Resumen Ejecutivo
- Estado general: ⚠️ **Lista para implementación con advertencias no bloqueantes**.
- Bloqueantes encontrados: 0.
- Advertencias encontradas: 4.
- Alcance revisado: `spec.md`, `tasks.md`, instrucciones locales del clarifier/decomposer, arquitectura y estándares, código actual de tracking, DI, rutas, tests y asignación RF11 en HU-00.3.
- El PO validó esta HU el 2026-11-22 y las decisiones sobre reparto diario, redondeo, selector, solapamiento y alcance sin saldo global quedaron incorporadas en `spec.md` y `tasks.md`.

## Validaciones ✅

### Spec ↔ Tasks
- ✅ Los CA-1 a CA-10 tienen referencias en la matriz de trazabilidad.
- ✅ El registro de ausencia, tipo, rango inclusivo, ausencia de datos médicos, bloqueo de imputación por ausencia, total diario, colores y estados UI aparecen en las tasks.
- ✅ El pedido de ausencia y consultas quedan asociados al usuario/organización autenticados; no se acepta actor/tenant desde el payload.
- ✅ La task de Infrastructure especifica Dapper parametrizado para consultas y EF Core/repositorio para escritura.
- ✅ No se añaden entidades ni columnas: `UserAbsence`, `IUserAbsenceRepository`, su implementación/configuración y migración existen.

### Arquitectura Backend
- ✅ La Application expone servicios/puertos y la API delega en ellos; no se propone acceso directo a DbContext/SQL desde Controller.
- ✅ T01 y T02 incluyen registro manual de servicios en `Application/DependencyInjection.cs`.
- ✅ T04 incluye registro explícito de `IUserAbsenceRepository` y del nuevo `ITimeTrackingReadRepository` en Infrastructure.
- ✅ Las lecturas se asignan a Dapper parametrizado; los comandos usan el repositorio EF existente y la transacción/lock de usuario.
- ✅ No se requiere migración ni configuración EF adicional porque el esquema ya está creado.

### Arquitectura Frontend
- ✅ Los nuevos componentes y las modificaciones de servicio/tipos/hook usan `features/timeTracking/`.
- ✅ La UI consume el servicio, conserva `/time-tracking`, el shell, los permisos y la identidad visual privada indicada por RF11.
- ✅ La selección de fecha y los intervalos inclusivos se cubren con Vitest/React Testing Library existentes; no se añade dependencia de producción.

### Pruebas
- ✅ Existe proyecto xUnit y script frontend `test`; T02 y T08 especifican pruebas en esos harnesses.
- ✅ Se pide comprobar el reparto de la duración transcurrida exacta por fecha local, el redondeo ascendente único del agregado diario y que no haya doble conteo en intervalos que cruzan medianoche.

## Advertencias ⚠️

### Verificación de RNF
- ✅ CA-9 comparte el protocolo reproducible aprobado por el PO y descompuesto en EP05-HU051-T09. La ejecución y cumplimiento de umbrales permanecen pendientes.
- ⚠️ CA-10 requiere HTTPS; las tasks verifican consulta parametrizada, pero no especifican una validación de HTTPS. Puede ser una responsabilidad global del host/API.

### Contratos y pruebas de borde
- ⚠️ T05 no fija rutas HTTP ni el esquema exacto de respuesta para alta de ausencia y consulta diaria; deben quedar documentados antes de integrar el cliente.
- ⚠️ Las pruebas deben incluir, cuando sea práctico, fechas locales que coincidan con transiciones DST, pues la duración del día local puede diferir de 24 horas.
- ⚠️ T05 cubre autenticación, respuesta válida y conflicto, pero no exige una prueba negativa explícita de aislamiento entre tenants/usuarios para las lecturas.
- ⚠️ Los mappers, XML comments/OpenAPI y JSDoc contextual no se enumeran explícitamente; aplicar las convenciones del repositorio donde corresponda.

## Bloqueantes ❌

No quedan bloqueantes. Los tres bloqueantes de la revisión inicial se resolvieron el 2026-11-22:
- ✅ La spec está validada y registra el selector, reparto por fecha local, ausencia de cómputo global y traslado de los entregables RF11 a EP05.
- ✅ El solapamiento de ausencias responde con `400 Bad Request` genérico, según decisión PO.
- ✅ El total diario agrega duración transcurrida exacta por fecha y redondea hacia arriba una única vez a minutos enteros; no cambia el truncamiento persistido de `TimeEntry.DurationMinutes`.

## Preguntas ❓

### Funcionalidad
- ❓ ¿La vista debe listar imputaciones individuales además del total? T07 crea `TimeEntryList`, pero los criterios de aceptación solo exigen el total diario y la indicación de ausencia. Esta presentación adicional no bloquea la implementación.

## Contexto no disponible

No existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Se contrastaron los contextos disponibles: `architecture.md`, `coding-standards.md` y los diccionarios de datos bajo `.github/context/database/`. No se ejecutaron builds, lint ni tests; este informe evalúa planificación, no implementación.

**Acción requerida**: ninguna para planificación. No quedan bloqueantes; la pregunta sobre presentar una lista de imputaciones es una advertencia no bloqueante.
