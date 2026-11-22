# 👤 RF 12 (Feature): Directorio y Buscador Privado de Usuarios
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## Estado de implementación — 2026-11-22

**Parcial.** Existe lectura de directorio en backend y una ruta de perfil propio. No se encontró una página de búsqueda del directorio en las rutas actuales de la SPA.

## 📌 1. Visión General y Priorización (MoSCoW)

Este módulo facilita la localización de colaboradores dentro de la misma organización para asignar tareas o consultar disponibilidad. La prioridad absoluta es la **protección de datos sensibles**; el sistema actúa como un filtro que solo expone información profesional, manteniendo la privacidad de los datos personales del empleado (cumplimiento de **GDPR**).

| Funcionalidad | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Buscador por Nombre/Email** | **Must-Have** | Necesario para asignar tareas en el Kanban. | C#: Dapper Query (Lectura rápida). |
| **Filtro de Privacidad** | **Must-Have** | Cumplimiento de protección de datos (GDPR). | C#: DTO de perfil limitado. |
| **Aislamiento por Organización**| **Must-Have** | Seguridad Multi-Tenant estricta. | C#: Global Query Filter (`CustomerId`). |
| **Avatar / Foto de Perfil** | **Should-Have** | Mejora la identificación visual en el Kanban. | React: Componente `<Avatar />`. |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-USR-01: Localización de Colaboradores
> **Como** Usuario de la plataforma,
> **Quiero** buscar a mis compañeros por su nombre o correo electrónico,
> **Para** identificarlos rápidamente y trabajar de forma coordinada.

**Criterios de Aceptación:**

* **CA 1.1: Resultados restringidos por Organización (Caja Blanca).**
  * **Dado** que realizo una búsqueda en el directorio
  * **Cuando** el sistema procesa la consulta
  * **Entonces** solo se muestran resultados de usuarios que pertenecen a mi misma `OrganizationId`.
  * **Y** cualquier intento de acceso directo por ID a un usuario de otra empresa debe devolver un error `404 Not Found`.

* **CA 1.2: Limitación de campos públicos (Privacidad).**
  * **Dado** que visualizo los resultados de una búsqueda o un perfil ajeno
  * **Cuando** el sistema renderiza la información en pantalla
  * **Entonces** solo se permite ver: **Nombre completo, Email profesional y Equipo/Departamento**.
  * **Y** el número de teléfono y la fecha de nacimiento deben quedar totalmente excluidos de la respuesta JSON de la API.

### US-USR-02: Autogestión de Perfil
> **Como** Usuario,
> **Quiero** ver mis propios datos privados (teléfono, fecha de nacimiento),
> **Para** verificar que mi ficha de empleado en el sistema es correcta.

**Criterios de Aceptación:**

* **CA 2.1: Acceso a datos privados propios.**
  * **Dado** que accedo a mi sección personal de "Mi Perfil"
  * **Cuando** el sistema carga mis datos desde el servidor
  * **Entonces** visualizo la totalidad de mis campos, incluyendo teléfono y fecha de nacimiento.

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Frontend (React 19 / TanStack Query)
* **Componente de Búsqueda:** Implementar un buscador tipo *Typeahead* o *Combobox* (ej. usando **Headless UI** o **Radix UI**) para las asignaciones de tareas en el Kanban y el Grid.
* **Seguridad en la UI:** No confiar en que el CSS oculte los datos. El frontend nunca debe recibir los campos privados (`Phone`, `BirthDate`) de otros usuarios.
* **Caché de Directorio:** Utilizar **TanStack Query** con un `staleTime` largo (ej. 5-10 minutos), ya que el directorio de compañeros es una información relativamente estática.

### 3.2. Backend (C# .NET 10 / CQRS con Dapper)
* **Separación de DTOs (Crítico):**
  * **`PublicUserDto`**: Contiene únicamente `Id`, `FullName`, `Email` y `Team`. Es el DTO por defecto para búsquedas y visualización de terceros.
  * **`PrivateUserProfileDto`**: Contiene el esquema completo. Se utiliza **exclusivamente** cuando el `UserId` solicitado coincide con el `sub` (UserId) extraído del Token JWT.
* **Implementación con Dapper:**
  * El query de búsqueda debe proyectar directamente al DTO público para evitar cargar datos innecesarios en memoria:
  ```sql
  SELECT Id, FullName, Email, Team 
  FROM Users 
  WHERE CustomerId = @TenantId 
    AND IsDeleted = 0
    AND (FullName LIKE @Search OR Email LIKE @Search)