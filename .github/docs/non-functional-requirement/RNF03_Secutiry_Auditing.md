# 🛡️ RNF 03 (Non-Functional): Seguridad y Auditoría de Sistema (Logging)
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## Estado de implementación — 2026-11-22

**Parcial.** El sistema cuenta con autenticación, aislamiento organizacional y consultas Dapper parametrizadas. Esta nota no certifica el cumplimiento integral de TLS/HSTS, logging de cada excepción ni permisos append-only en producción.

## 📌 1. Visión General y Priorización (MoSCoW)

Este requisito define las capas de protección de Mycroft contra ataques externos y la capacidad de diagnóstico interno. El sistema debe ser un búnker contra la manipulación de datos y, a su vez, una "caja negra" que registre cualquier fallo técnico o de integración (especialmente con Azure DevOps) para permitir auditorías rápidas y corrección de errores.

| Atributo | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Prevención SQL Injection** | **Must-Have** | Evita la extracción o borrado masivo de datos. | Dapper (Consultas parametrizadas). |
| **Cifrado de Credenciales** | **Must-Have** | Seguridad de identidad y cumplimiento legal. | BCrypt + HTTPS (HSTS). |
| **Logging de Errores** | **Must-Have** | Diagnóstico rápido y soporte técnico eficiente. | Tabla `SystemLogs` en SQL Server. |
| **Auditoría de Integración**| **Should-Have** | Control de fallos en el flujo con Azure DevOps. | C#: Middleware de excepciones. |

---

## 📖 2. Criterios de Aceptación (Gherkin)

### US-RNF-03.1: Protección de Datos y Tráfico
**Criterios de Aceptación:**

* **CA 1.1: Parametrización estricta (Caja Blanca).**
  * **Dado** que se desarrolla una consulta en Dapper.
  * **Cuando** se pasan variables del usuario (IDs, nombres, filtros).
  * **Entonces** el sistema prohíbe la concatenación de strings y obliga al uso de objetos anónimos o `DynamicParameters` para asegurar que el motor de BD limpie los datos.

* **CA 1.2: Encriptación y Transporte Seguro.**
  * **Dado** que un usuario se registra o cambia su clave.
  * **Cuando** el dato llega al servidor.
  * **Entonces** se aplica un hash con **BCrypt** (coste mínimo de 12).
  * **Y** el servidor rechaza cualquier petición que no venga por canal **HTTPS** (TLS 1.2 o superior).

### US-RNF-03.2: Sistema de Trazabilidad (Logging)
**Criterios de Aceptación:**

* **CA 2.1: Registro de fallos técnicos.**
  * **Dado** que ocurre una excepción no controlada (500 Internal Server Error).
  * **Cuando** el sistema captura el fallo.
  * **Entonces** registra en la tabla `SystemLogs`: Timestamp, UserId, Mensaje de error, StackTrace y la URL de la petición.

* **CA 2.2: Auditoría de Sincronización (ADO).**
  * **Dado** que el servicio de integración intenta comunicar con Azure DevOps.
  * **Cuando** la API externa devuelve un error (ej: 401, 404, 503).
  * **Entonces** el sistema persiste el error detallado para que el administrador pueda re-intentar la acción manualmente tras corregir la causa.

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Seguridad (C# .NET 10)
* **BCrypt implementation:** Utilizar la librería `BCrypt.Net-Next`. Nunca guardar la "salt" por separado, ya que la librería la incluye en el hash resultante.
* **HTTPS Enforcement:** Configurar `app.UseHsts()` y `app.UseHttpsRedirection()` en el pipeline de `Program.cs`.
* **Dapper Guardrails:** Evitar estrictamente el uso de `connection.Execute($"SELECT ... WHERE Id = {id}")`. Usar siempre `connection.QueryAsync(sql, new { id })`.

### 3.2. Estrategia de Logging
* **Estructura de Tabla `SystemLogs`:**
  * `Id` (GUID)
  * `CreatedAt` (DateTime UTC)
  * `Level` (Error, Warning, Info)
  * `Source` (App, AzureDevOpsService, Database)
  * `Message` (TEXT)
  * `ExceptionDetails` (LONGTEXT)
  * `UserId` (Nullable GUID)
* **Global Exception Filter:** Implementar un `IExceptionFilter` o un Middleware de excepciones que capture automáticamente cualquier error no gestionado y lo persista en la tabla antes de devolver la respuesta al frontend.

### 3.3. Aislamiento Multi-tenant
* **Tenant Logging:** Los logs deben incluir el `CustomerId` siempre que sea posible para que el Administrador Global pueda filtrar errores por cliente específico.