# ⏱️ RF 11 (Feature): Imputación de Horas y Control de Jornada (Time Tracking)

## 📌 1. Visión General y Priorización (MoSCoW)

Este módulo crítico (Legal & Compliance) permite a los usuarios registrar el tiempo exacto dedicado a cada tarea. Exige rangos horarios explícitos (Inicio/Fin), bloquea matemáticamente los solapamientos, prohíbe la imputación futura para garantizar la veracidad, y gestiona las excepciones de calendario (bajas/vacaciones).

| Funcionalidad | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Imputación por Rangos** | **Must-Have** | Cumplimiento legal del control horario. | C#: Entidad `TimeEntry` (Start, End). |
| **Bloqueo de Solapamiento** | **Must-Have** | Evita falsificaciones ("trabajar 16h en 8h reales"). | C#: Algoritmo de intersección en EF Core. |
| **Prevención Imputación Futura**| **Must-Have** | Evita inflar reportes. Solo se imputa el pasado/presente. | C#: Validación `StartTime <= DateTime.Now`. |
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

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Frontend (React 18+ / React Hook Form / Date-fns)
* **Validación de Fechas (UI):** En el componente `DatePicker` o `DateTimePicker`, la propiedad `maxDate` debe estar configurada estrictamente a `new Date()`. Esto impide visualmente que el usuario seleccione el día de mañana.
* **Codificación de Colores:** La lógica del semáforo debe ser puramente UI (ej. `className={totalHours > 8 ? 'text-orange-500' : 'text-green-500'}`).
* **Formulario Bloqueado:** Si el día actual se marca como "Ausencia" mediante una mutación, todo el grid de imputación de tareas de ese día debe renderizarse como `disabled`.

### 3.2. Backend (C# .NET 10 / CQRS / Entity Framework)
* **Validación de Imputación Futura (Fail-Fast):** En `FluentValidation`, añadir una regla inquebrantable: `RuleFor(x => x.StartTime).LessThanOrEqualTo(DateTime.UtcNow)` y `RuleFor(x => x.EndTime).LessThanOrEqualTo(DateTime.UtcNow)`.
* **Algoritmo de Solapamiento (CRÍTICO):** En el `CreateTimeEntryCommandHandler`, ejecutar la consulta a EF Core para comprobar colisiones matemáticas.
* **Fórmula de Intersección:** `_dbContext.TimeEntries.AnyAsync(t => t.UserId == request.UserId && t.StartTime < request.EndTime && t.EndTime > request.StartTime);`
* **Excepciones de Negocio:** Si se detecta solapamiento, lanzar `DomainRuleException`. El Middleware lo traducirá a `409 Conflict`.