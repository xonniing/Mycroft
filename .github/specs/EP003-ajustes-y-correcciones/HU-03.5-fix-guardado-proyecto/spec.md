# Especificación Funcional

## Metadata

- **Épica**: EP003 — Ajustes y correcciones
- **Fuente**: Solicitud del PO y captura de la pantalla de gestión de proyectos compartidas el 2026-11-14; HU-03.4; RF13
- **Fecha**: 2026-11-14
- **Estado**: Validada por el PO (2026-11-14)

---

## HU-03.5 — Corregir el guardado de proyectos

### Descripción

> Como Administrador o Project Manager, quiero crear un proyecto y comprobar que queda guardado en mi organización, para poder seleccionarlo posteriormente al crear tareas.

### Precondiciones

- [ ] El usuario tiene una sesión autenticada y el rol Administrador o Project Manager.
- [ ] La pantalla de gestión de proyectos de HU-03.4 está disponible.
- [ ] El usuario pertenece a una organización activa.
- [ ] El nombre introducido cumple las reglas vigentes de HU-03.4 y RF13.

### Flujo Principal

1. El usuario abre «Gestión de proyectos».
2. Introduce el nombre de un proyecto y solicita crearlo.
3. El sistema guarda el proyecto en la organización autenticada conforme a RF13 y al contrato definido por HU-03.4.
4. El sistema confirma la creación y el proyecto aparece en el listado.
5. Al volver a cargar la pantalla, el proyecto continúa apareciendo en el listado.
6. El proyecto queda disponible para seleccionarse al crear una tarea, conforme a HU-02.3.

### Flujos Alternativos

**FA-1: El nombre no es válido**
1. El usuario introduce un nombre vacío o que excede el límite vigente.
2. El sistema rechaza la solicitud de acuerdo con las validaciones de HU-03.4 y comunica el error sin crear el proyecto.

### Flujos de Error

**FE-1: No se puede completar el guardado**
1. La operación de creación falla.
2. El sistema informa que el proyecto no se ha podido guardar, conserva el nombre introducido y permite corregirlo o reintentar.
3. El proyecto no se presenta como creado si no quedó persistido.

### Criterios de Aceptación

- [ ] CA-1: Al enviar un nombre válido, el proyecto se guarda en la organización de la sesión autenticada; el usuario no proporciona ni controla `OrganizationId`.
- [ ] CA-2: Tras una respuesta satisfactoria, el proyecto aparece en el listado de gestión sin requerir una recarga manual de la página.
- [ ] CA-3: El proyecto sigue apareciendo en el listado después de recargar la pantalla y consultar nuevamente los datos.
- [ ] CA-4: Un proyecto creado correctamente queda disponible para la selección de proyectos al crear una tarea, conforme a HU-02.3.
- [ ] CA-5: Si el guardado falla, la pantalla informa el fallo, conserva el nombre introducido y no comunica una creación satisfactoria.
- [ ] CA-6: Se mantienen las reglas de HU-03.4 y RF13: solo se solicita el nombre, se conserva el aislamiento por organización, el identificador GUID se genera en servidor, y se respetan los permisos vigentes.

### Mockups / Referencias Visuales

> La captura adjunta muestra la pantalla «Gestión de proyectos» con el mensaje «No se pudo crear el proyecto. Revisa la conexión e inténtalo de nuevo.» y el listado en cero proyectos tras el intento. Es evidencia del síntoma, no determina la causa técnica. La vista conserva las decisiones funcionales y visuales aprobadas en HU-03.4.

### Dependencias

- **Depende de**: HU-03.4 — Ajustes de creación de tareas y gestión de proyectos; HU-02.3 — creación de tareas y selección de proyecto; RF13 — Gestión básica de proyectos.
- **Bloqueada por**: Ninguna decisión funcional pendiente. Para la verificación local de extremo a extremo, configurar JWT de desarrollo manteniendo autenticación y autorización activas.

### Notas del PO

> La solicitud reporta que los proyectos no se guardan al crearlos y aporta una captura del mensaje de error. En la comprobación local inicial del 2026-11-14, SQL Server estaba iniciado, pero la API terminó durante el arranque con `JWT configuration is required`. Para habilitar la verificación local sin debilitar la seguridad, en `Development` se genera una clave RSA efímera cuando no hay configuración JWT; autenticación y autorización permanecen activas. La clave no se persiste y los tokens locales dejan de ser válidos al reiniciar la API.
>
> La base local confirma `Projects.ClientId.is_nullable = 1` y conserva `FK_Projects_Clients_ClientId_OrganizationId`; esta FK es esperada. No se requiere otra migración por nulabilidad.
>
> Verificación funcional del 2026-11-14: la cuenta de prueba pudo iniciar sesión; el POST de creación respondió `201`, la lectura posterior respondió `200`, y la fila persistió con el GUID devuelto, el nombre enviado, el `OrganizationId` de la sesión y `ClientId = NULL`. El proyecto se mostró en Gestión de proyectos y en el selector de «Nueva tarea». La causa del mensaje original fue que la API local no arrancaba al faltar configuración JWT; al estar detenida, el cliente mostraba su mensaje genérico de error de red.
>
> La consulta del historial de migraciones de Azure del 2026-11-14 mostró como última aplicada `20261017101730_AddAuthenticationChallenges`. El workflow de despliegue se actualizó para aplicar las migraciones versionadas pendientes antes del despliegue de la nueva revisión. Esa actualización de esquema solo ocurrirá cuando se ejecute el workflow; no se aplicaron migraciones desde este entorno.
>
> Esta HU se limita a corregir y verificar la creación/persistencia del proyecto. No amplía campos, permisos, operaciones de edición/borrado ni reglas de negocio ya aprobadas en HU-03.4 y RF13.
>
> Aclaraciones del PO del 2026-11-14: la historia se identifica como HU-03.5; la carpeta vacía HU-03.4-fix-guardado-proyecto se deja intacta; se conserva el mensaje genérico vigente cuando falla la operación.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| 1 | HU-03.5 | La captura presenta un error genérico; no permite distinguir si falla la petición de creación, la escritura en base de datos o la actualización del listado. | Diagnóstico técnico pendiente |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| 1 | HU-03.5 | La API no arrancaba al faltar configuración JWT. Se añadió JWT efímero solo en `Development` y se verificó el flujo autenticado de creación. | Resuelto el 2026-11-14; autenticación y autorización siguen activas |
| 2 | HU-03.5 | La nulabilidad de `ClientId` y la FK se verificaron en SQL Server. La prueba automatizada del repositorio sigue usando EF InMemory y no cubre SQL Server. | Esquema y persistencia real verificados manualmente; cobertura SQL automatizada pendiente |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| 1 | ¿Confirmas que esta nueva historia debe identificarse como HU-03.5, dejando sin uso la carpeta vacía HU-03.4-fix-guardado-proyecto? | Sí; usar HU-03.5 y dejar intacta la carpeta vacía. | 2026-11-14 |
| 2 | ¿La necesidad se limita a garantizar el guardado y la disponibilidad posterior del proyecto, o también se requiere sustituir el mensaje genérico por el detalle funcional de cada error? | Se limita al guardado y disponibilidad posterior; conservar el mensaje genérico actual. | 2026-11-14 |
