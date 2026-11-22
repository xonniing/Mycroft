# ⏱️ RF 11 (Feature): Imputación de Horas y Control de Jornada (Time Tracking)
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## Estado de implementación — 2026-11-22

**Implementado en el flujo principal de HU-05.1 a HU-05.3.** La SPA ofrece registro de imputaciones y ausencias, controles de fecha/hora separados, modales independientes y una grilla mensual con agregados diarios. Las dos pruebas de integración SQL Server requieren `MYCROFT_TEST_SQLSERVER_CONNECTION_STRING` y no se ejecutaron en la última validación.

**Aclaración de cómputo:** el resumen mensual reutiliza las reglas diarias vigentes: distribuye intervalos por fecha local y redondea una vez el agregado de cada día; las ausencias marcan justificación sin eliminar el total.

## 📌 1. Visión General y Priorización (MoSCoW)

Este módulo crítico (Legal & Compliance) permite a los usuarios registrar el tiempo exacto dedicado a cada tarea. Exige rangos horarios explícitos (Inicio/Fin), bloquea matemáticamente los solapamientos, prohíbe la imputación futura para garantizar la veracidad, y gestiona las excepciones de calendario (bajas/vacaciones).

| Funcionalidad | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Imputación por Rangos** | **Must-Have** | Cumplimiento legal del control horario. | C#: Entidad `TimeEntry` (Start, End). |
| **Bloqueo de Solapamiento** | **Must-Have** | Evita falsificaciones ("trabajar 16h en 8h reales"). | C#: Algoritmo de intersección en EF Core. |
| **Prevención Imputación Futura**| **Must-Have** | Evita inflar reportes. Solo se imputa el pasado/presente. | C#: Comparación del instante persistido en UTC. |
| **Permisividad Imputación Pasada**| **Must-Have** | Reduce fricción si el usuario olvida fichar un día. | React: Selector de fechas habilitado hacia atrás. |
| **Excepciones de Calendario** | **Must-Have** | Vital para los reportes (Vacaciones, Bajas). | C#: Entidad `UserAbsence`. |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-TT-01: Registro Horario y Reglas de Temporalidad
> **Como** Usuario,
> **Quiero** registrar mis horas introduciendo la hora de inicio y fin (incluso de días anteriores),
> **Para** llevar un control preciso de mi jornada real sin generar inconsistencias.

**Criterios de Aceptación:**

* **CA 1.1: Guardado exitoso de rango válido.**
  * **Dado** que selecciono una tarea activa y un día válido (hoy o pasado)
  * **Cuando** introduzco un rango sin conflictos (ej. `08:00` a `10:00`)
  * **Entonces** el sistema guarda la imputación y calcula automáticamente la duración.

* **CA 1.2: Prevención estricta de imputación futura.**
  * **Dado** que intento crear un registro horario
  * **Cuando** selecciono una fecha de inicio o fin que es posterior al momento actual (futuro)
  * **Entonces** el frontend desactiva esas fechas en el calendario
  * **Y** el backend rechaza la petición con un error de validación `400 Bad Request`.

* **CA 1.3: Bloqueo matemático de colisiones (Caja Blanca).**
  * **Dado** que ya tengo una imputación de `08:00` a `10:00`
  * **Cuando** intento guardar una nueva imputación de `09:30` a `11:00`
  * **Entonces** el backend rechaza la petición con un error `409 Conflict` mostrando: *"Conflicto de horario: Ya tienes una tarea en este rango"*.

* **CA 1.4: Conflictos concurrentes.**
  * **Dado** que dos solicitudes del mismo usuario intentan registrar intervalos que se solapan al mismo tiempo.
  * **Cuando** ambas operaciones se procesan concurrentemente.
  * **Entonces** el sistema no acepta ambas imputaciones y la que entra en conflicto recibe `409 Conflict`.

* **CA 1.5: Imputaciones inmutables.**
  * **Dado** que una imputación ya fue registrada.
  * **Cuando** se intenta modificarla o eliminarla.
  * **Entonces** el sistema rechaza la operación y conserva el registro original.

### US-TT-02: Excepciones (Días No Imputables) y Cómputo Visual
> **Como** Usuario,
> **Quiero** poder marcar días como vacaciones o bajas y ver un sumatorio de mis horas diarias,
> **Para** saber si he cumplido mi jornada sin ser penalizado por mis ausencias.

**Criterios de Aceptación:**

* **CA 2.1: Codificación de color diaria.**
  * **Dado** que estoy viendo mi hoja de horas del día
  * **Cuando** el sumatorio total es menor o igual a 8 horas
  * **Entonces** el indicador se pinta de color **Verde**, y de color **Naranja** si supera las 8 horas.

* **CA 2.2: Días no imputables (Ausencias).**
  * **Dado** que reporto un día como "Vacaciones" o "Baja Médica"
  * **Cuando** intento registrar horas de trabajo en esa misma fecha
  * **Entonces** el sistema bloquea la acción y considera ese día como justificado para el cómputo global.

* **CA 2.3: Rango de ausencia.**
  * **Dado** que registro una ausencia de vacaciones o baja médica
  * **Cuando** indico sus fechas de inicio y fin
  * **Entonces** ambas fechas se consideran días completos inclusivos, no se admiten rangos solapados para el mismo usuario y no se almacenan detalles médicos.

* **CA 2.4: Ausencia en imputación que cruza medianoche.**
  * **Dado** que una imputación cruza uno o más días locales
  * **Cuando** cualquiera de esos días está cubierto por una ausencia
  * **Entonces** se rechaza la imputación completa.

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Frontend (React 19 / React Hook Form / Date-fns)
* **Validación de Fechas (UI):** La entrada y presentación usan la zona local configurada del servidor; el backend convierte a UTC para persistir y comparar. La UI impide seleccionar instantes futuros de acuerdo con la hora comunicada por el servidor.
* **Codificación de Colores:** La lógica del semáforo debe ser puramente UI (ej. `className={totalHours > 8 ? 'text-orange-500' : 'text-green-500'}`).
* **Formulario Bloqueado:** Los días completos cubiertos por `Vacation` o `SickLeave` se muestran como no imputables. Los intervalos de ausencia son inclusivos y se rechazan si se solapan con otro rango del mismo usuario.

### 3.2. Backend (C# .NET 10 / CQRS / Entity Framework)
* **Validación temporal:** Interpretar la entrada en la zona local configurada explícitamente del servidor, persistir instantes UTC, exigir `EndTime > StartTime` y rechazar cualquier instante futuro mediante comparación UTC. Rechazar horas locales inexistentes o ambiguas por DST con `400 Bad Request`; no recurrir a la zona horaria del host. `DurationMinutes` es la diferencia transcurrida en minutos completos, truncando fracciones.
* **Algoritmo de Solapamiento (CRÍTICO):** Comprobar colisiones matemáticas y hacer que la comprobación/inserción sea segura ante concurrencia. Un índice por usuario e intervalo no garantiza por sí solo la exclusión de escrituras simultáneas.
* **Fórmula de Intersección:** `existing.StartTime < requested.EndTime && existing.EndTime > requested.StartTime`, filtrada por el usuario autenticado y su tenant.
* **Excepciones de Negocio:** Si se detecta solapamiento, lanzar `DomainRuleException`. El Middleware lo traducirá a `409 Conflict`.