# 🏗️ RF 13 (Feature): Administración de Proyectos y Control de Presupuesto
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## 📌 1. Visión General y Priorización (MoSCoW)

Este módulo es de uso exclusivo para el rol **Administrador** o **Project Manager**. Permite la creación de contenedores lógicos (Proyectos), la asignación de recursos económicos/temporales (Presupuesto de horas) y la gestión del equipo autorizado. Es el nivel superior de la jerarquía de Mycroft que garantiza el aislamiento de la información y el control de costes.

| Funcionalidad | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Alta de Proyectos** | **Must-Have** | Base para organizar el trabajo y las tareas. | C#: Entidad `Project`. |
| **Presupuesto de Horas** | **Must-Have** | Control de rentabilidad y alertas de desviación. | C#: Propiedad `EstimatedHours` en `Project`. |
| **Gestión de Accesos** | **Must-Have** | Seguridad: Solo los usuarios asignados ven el proyecto. | C#: Tabla intermedia `ProjectUser`. |
| **Asociación de Cliente** | **Should-Have** | Permite facturación y reportes por cliente externo. | C#: Relación con `ExternalClient`. |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-PRJ-01: Creación de Proyectos y Presupuestación
> **Como** Administrador,
> **Quiero** dar de alta nuevos proyectos asignando un presupuesto de horas,
> **Para** establecer el marco de trabajo y controlar que no excedamos los costes previstos.

**Criterios de Aceptación:**

* **CA 1.1: Registro de metadata obligatoria.**
  * **Dado** que estoy en el formulario de "Nuevo Proyecto"
  * **Cuando** ingreso el Nombre, Cliente y el Presupuesto (en horas)
  * **Entonces** el sistema valida que el presupuesto sea un número positivo.
  * **Y** guarda el proyecto vinculado a mi `OrganizationId` (Multi-tenant).

* **CA 1.2: Control de integridad (Borrado Lógico).**
  * **Dado** que un proyecto tiene tareas o imputaciones de horas asociadas
  * **Cuando** intento eliminar el proyecto
  * **Entonces** el sistema bloquea el borrado físico y aplica la regla de **Borrado Lógico (RF 05)** para preservar el histórico de costes y auditoría.

### US-PRJ-02: Control de Accesos y Privacidad
> **Como** Administrador,
> **Quiero** decidir qué usuarios de mi organización tienen acceso a cada proyecto,
> **Para** proteger la confidencialidad de proyectos sensibles.

**Criterios de Aceptación:**

* **CA 2.1: Asignación de equipo.**
  * **Dado** que estoy editando un proyecto
  * **Cuando** selecciono usuarios mediante el buscador de colaboradores (RF 12)
  * **Entonces** solo esos usuarios podrán visualizar el proyecto en sus Dashboards, Kanban y Listados.

* **CA 2.2: Denegación de acceso (Caja Blanca).**
  * **Dado** que soy un usuario que NO pertenece al equipo del "Proyecto Secreto"
  * **Cuando** intento acceder a su ID vía URL o petición directa a la API
  * **Entonces** el sistema devuelve un error `403 Forbidden` o `404 Not Found` para evitar confirmar la existencia del recurso.

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Frontend (React 19 / TanStack Query)
* **Formulario de Creación:** Implementar un modal o vista dedicada utilizando validación de esquemas (ej. **Zod** o **Yup**) para asegurar que `BudgetHours > 0`.
* **Multi-Select de Usuarios:** Utilizar un componente de etiquetas (*chips*) que consuma el endpoint de búsqueda del **RF 12** para gestionar la tabla de miembros del proyecto.
* **Seguridad Visual:** Implementar un Guard en las rutas y componentes de navegación para que, si el usuario logueado no ostenta el rol **Admin**, el acceso a la gestión de proyectos esté deshabilitado u oculto.

### 3.2. Backend (C# .NET 10 / Entity Framework Core)
* **Modelo de Datos:**
  * **Entidad `Project`**: `Id`, `Name`, `BudgetHours`, `CustomerId` (Multi-tenant), `IsDeleted`.
  * **Entidad `ProjectUser`** (Relación M:N): `ProjectId`, `UserId`.
* **Seguridad por Middleware/Filtro:**
  * Además del **Global Query Filter** por `CustomerId`, los endpoints de tareas y proyectos deben incluir una cláusula adicional de filtrado: 
    `WHERE p.Users.Any(u => u.Id == currentUserId)`.
  * **Excepción:** Los usuarios con el rol `Admin` deben omitir este filtro para gestionar la totalidad de los proyectos de su organización.
* **Validación de Presupuesto:** Implementar un `ProjectValidator` con **FluentValidation** que asegure la coherencia de los datos económicos antes de persistir la entidad en la base de datos SQL Server.