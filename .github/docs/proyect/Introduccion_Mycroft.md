# Documento de requisitos - Mycroft

## Introducción
Mycroft es un sistema web de gestión de incidencias, tareas y proyectos para negocios y empresas. El sistema permite crear tareas y subtareas basadas en proyectos, también permite que otros usuarios generen incidencias(tickets) para su resolución. Permite gestionar equipos y a su vez los proyectos que estos pueden visualizar. El sistema permite generar boards en forma de calendario y las tareas creadas se podrán sincronizar con Azure DevOps. El sistema también implementa una gestión de horas para que el usuario impute las horas que está con cada tarea y se podrá exportar a otros sistemas.

## 1. Actores

### Administrador de Organización
Este actor es el punto de entrada de una nueva empresa en Mycroft. Su responsabilidad no es gestionar tareas del día a día, sino asegurar que el ecosistema corporativo esté configurado correctamente. El administrador puede:
* La gestión de dominios y el acceso corporativo/SSO quedan fuera del MVP actual.
* Alta, baja y modificación de Managers y Empleados. Es quien decide quien entra y quien sale del sistema.
* Configura el Organization URL de Azure DevOps y los tokens de acceso globales (PAT) si la integración no es a nivel de usuario individual.
* Visualiza el uso total de la plataforma.
* Capacidad para visualizar y, si es necesario, restaurar elementos que han sufrido un borrado lógico.

### Empleado
Usuario principal al que va dirigida la plataforma Mycroft para la gestión de sus tareas y proyectos. El Empleado puede:
* Gestionar su perfil de usuario, cambio de foto e información.
* Buscar tareas creadas por él, asignadas a él y a su equipo o a proyectos a los que tenga permiso para acceder.
* Crear tareas nuevas.
* Modificar tareas a las que tenga permiso acceder.
* Eliminar tareas.
* Imputar las horas de las tareas que tenga asignadas y en curso.
* Visualizar un Board con las tareas que tiene el clásico Backlog.

### Manager
Usuario con permisos superiores al empleado, este sería el responsable del empleado. Puede hacer todo lo mencionado en el actor empleado y aparte estas funcionalidades:
* Gestionar los equipos a los que él tiene permiso para acceder. Añadir usuarios a su equipo, eliminarlos, modificarlos.
* Puede ver las imputaciones de los empleados a su cargo y también los Boards.
* Puede crear Proyectos y equipos.
* Tiene permisos para visualizar tareas o tickets marcados como "eliminados" dentro de su ámbito de gestión para evitar pérdida de información.

### Sistema
Actor técnico que representa la lógica automatizada y el motor de Mycroft. Sus responsabilidades incluyen:
* **Persistencia y Aislamiento:** Almacenar datos asegurando la separación lógica entre organizaciones (Multi-tenancy). Implementa el borrado lógico mediante flags (ej. is_deleted) para que los datos no se destruyan físicamente.
* **Integridad Externa:** Orquestar la sincronización bidireccional con Azure DevOps y resolver conflictos de duplicidad.
* **Auditoría:** Mantener un log inalterable de cambios críticos en tareas, proyectos y configuraciones de seguridad.
* **Automatización de Negocio:** Calcular horas, gestionar el cierre de tareas en cascada y disparar alertas de presupuesto de tiempo.
* **Interoperabilidad:** Proveer la lógica para la exportación de datos a formatos estándar (CSV/Excel/API).
* **Control de Acceso:** Bloquea cualquier intento de visualización o edición si el usuario no tiene una sesión activa y validada.

## 2. Glosario de Términos: Proyecto Mycroft

### Conceptos de Dominio (Negocio)
* **Mycroft:** Sistema web orientado a empresas para la gestión integral de incidencias, tareas y proyectos.
* **Proyecto:** Estructura organizativa superior que agrupa tareas y define la visibilidad para equipos específicos.
* **Tarea / Subtarea:** Unidades de trabajo mínimas del sistema; las subtareas permiten desglosar una tarea principal en pasos ejecutables.
* **Incidencia (Ticket)**: Tipo de tarea específica generada por un usuario para reportar un problema o solicitar una resolución.
* **Imputación de Horas:** Registro del tiempo real que un empleado dedica a una tarea asignada en curso.
* **Board (Tablero)**: Interfaz visual que permite ver el estado de las tareas, ya sea en formato de lista (Backlog) o vista temporal (Calendario).

### Definiciones de Actores (Roles)
* **Administrador de Organización:** Rol responsable de la configuración global del ecosistema corporativo, gestión de accesos y conectividad externa.
* **Manager:** Rol de supervisión con capacidad para gestionar equipos, crear proyectos y auditar las horas imputadas por los empleados a su cargo.
* **Empleado:** Usuario operativo de la plataforma encargado de la ejecución de tareas, gestión de su perfil y reporte de tiempos.
* **Sistema:** Actor técnico autónomo que garantiza la integridad, seguridad y automatización de los procesos de la aplicación.

### Términos Técnicos e Integraciones
* **Azure DevOps:** Plataforma externa de desarrollo con la que Mycroft sincroniza bidireccionalmente sus tareas y estados.
* **Multi-tenancy (Aislamiento)**: Arquitectura que permite que múltiples empresas compartan la misma infraestructura asegurando que sus datos estén lógicamente separados e inaccesibles entre sí.
* **SSO (Single Sign-On)**: Método de autenticación que permite a los usuarios acceder con sus credenciales corporativas autorizadas por dominio.
* **PAT (Personal Access Token)**: Token de seguridad utilizado para autenticar la conexión entre Mycroft y la organización de Azure DevOps.
* **Audit Log (Registro de Auditoría)**: Historial inalterable que almacena quién realizó cambios críticos en el sistema y en qué momento.
* **Interoperabilidad**: Capacidad del sistema para exportar datos en formatos estándar como CSV, Excel o mediante una API.

## 3. Flujo de Acceso y Seguridad (MVP)
* **Login Obligatorio**: El sistema requiere autenticación previa para cualquier acción protegida. No existen vistas públicas para tickets ni tareas.
* **Registro Personal**: Cualquier visitante puede registrarse con un email de formato válido y una contraseña que cumpla la política vigente. Cada cuenta obtiene un workspace personal aislado; no se agrupan usuarios por dominio.
* **Email no verificado**: El formato del email se valida, pero no se comprueba la titularidad del buzón. El dominio no autoriza acceso a una organización.
* **Login**: Se autentica con email y contraseña. No se exige segundo factor ni se envían códigos o enlaces por email.
* **Capacidades diferidas**: Acceso corporativo/SSO, recuperación de contraseña por email y notificaciones por correo no están disponibles en el MVP.

## 4. Puntos de Duda o Ambigüedades

### Fuente de la Verdad en Sincronización
* Sigue pendiente definir qué sistema tiene prioridad en caso de cambios simultáneos sobre un mismo campo en Mycroft y Azure DevOps.
* **Riesgo:** Inconsistencia de datos entre plataformas.
* **Acción:** Definir si el Sistema aplicará la política de "el último cambio gana" o si Mycroft será soberano en campos de gestión de tiempos.

### Verificación del email y acceso a organizaciones
* **Decisión del PO (2026-10-24):** no se verifica la titularidad del email ni se usa el dominio para otorgar acceso corporativo. Cada cuenta nueva obtiene un workspace personal aislado. El login no requiere 2FA por correo.

### Política de Notificaciones tras Login
* Al ser obligatorio estar logeado para ver cambios en los tickets, se debe definir la frecuencia de avisos.
* **Opción A:** Notificaciones inmediatas por cada cambio de estado.
* **Opción B:** Resumen diario de actividad para evitar la fatiga de notificaciones en un volumen de 300 tickets/día.

### Rendimiento por Acumulación de Datos "Borrados"
* Al usar borrado lógico, los datos nunca salen de la base de datos.
* **Riesgo:** Con 300 tickets diarios, la tabla de tickets crecerá indefinidamente, lo que puede ralentizar las consultas de los Managers y Admins que sí ven estos datos.
* **Acción:** Evaluar una política de purga física automática de elementos borrados tras un periodo largo (ej. 1 o 2 años).